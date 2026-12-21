using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.DependencyInjection;
using Tato.Api.Estudios;
using Tato.Application.Comun;
using Tato.Application.Estudios;
using Tato.Application.Portfolio;
using Tato.Domain.Estudios;
using Tato.IntegrationTests.Portfolio;

namespace Tato.IntegrationTests.Api;

/// <summary>
/// La API entera en memoria, contra la base de los tests: para probar lo que solo se ve por HTTP, como la sesión, el
/// antiforgery, la caché y los encabezados. Lo comparten todos los tests de una clase.
/// <para>
/// Los datos se cargan con el <see cref="Panel"/>, sobre la misma base y el mismo almacenamiento en memoria.
/// </para>
/// </summary>
public sealed class ApiFixture : IAsyncLifetime
{
    private WebApplicationFactory<Program>? _fabrica;

    public BaseDeDatosFixture BaseDeDatos { get; } = new();

    internal AlmacenamientoEnMemoria Almacenamiento { get; } = new();

    public async Task InitializeAsync()
    {
        await BaseDeDatos.InitializeAsync();

        _fabrica = new WebApplicationFactory<Program>().WithWebHostBuilder(web =>
        {
            // Testing y no Development: así no carga los user-secrets, que apuntan a la base de desarrollo.
            web.UseEnvironment("Testing");
            web.UseSetting("ConnectionStrings:Tato", BaseDeDatos.CadenaConexion);

            // El proxy de los tests (ProxyTests). Los demás pedidos llegan sin IP, así que no les cambia nada.
            web.UseSetting("Proxy:RedesConocidas:0", "10.0.0.0/8");
            // Google simulado (D-73): los tests no salen a internet.
            web.ConfigureTestServices(servicios =>
            {
                servicios.AddSingleton<IAlmacenamientoArchivos>(Almacenamiento);
                servicios.AddSingleton<ILectorDeMapas>(new LectorDeMapasFalso());
            });
        });
    }

    /// <summary>
    /// El servidor en memoria, para armar pedidos a mano, por ejemplo con la IP de quien llama.
    /// </summary>
    internal TestServer Servidor => _fabrica!.Server;

    /// <summary>
    /// Los servicios de la API, para usar los casos de uso como los comandos de consola.
    /// </summary>
    internal IServiceProvider Servicios => _fabrica!.Services;

    public async Task DisposeAsync()
    {
        if (_fabrica is not null)
            await _fabrica.DisposeAsync();

        await BaseDeDatos.DisposeAsync();
    }

    /// <summary>
    /// Un cliente sin sesión, como un visitante. Por HTTPS: las cookies __Host- y el antiforgery lo exigen.
    /// </summary>
    public HttpClient CrearCliente() =>
        _fabrica!.CreateClient(new WebApplicationFactoryClientOptions { BaseAddress = new Uri("https://localhost") });

    /// <summary>
    /// Da de alta un estudio con un Dueño, como los comandos de consola, e inicia sesión por HTTP como el panel: pide
    /// el token antiforgery, inicia sesión y pide otro. Devuelve un cliente que manda la cookie y el token en cada
    /// pedido. Ojo: el login tiene un límite de 5 por minuto, y en los tests todos los pedidos llegan sin IP.
    /// </summary>
    /// <param name="deTatuador">Con la cuenta de un tatuador en lugar de la de un estudio (D-79).</param>
    public async Task<HttpClient> IniciarSesionAsync(bool deTatuador = false)
    {
        var cuenta = deTatuador ? await CrearTatuadorAsync() : await CrearDuenioAsync();
        var cliente = CrearCliente();

        var login = await IntentarLoginAsync(cliente, cuenta.Email, cuenta.Contrasenia);
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);

        // El token de antes de iniciar sesión ya no sirve.
        await PedirTokenAsync(cliente);

        return cliente;
    }

    /// <summary>
    /// Da de alta un estudio con un Dueño, como los comandos de consola. La contraseña es al azar y solo existe en
    /// esta base de tests.
    /// </summary>
    internal async Task<CuentaDePrueba> CrearDuenioAsync()
    {
        var email = $"{Guid.NewGuid():N}@tato.test";
        var contrasenia = Guid.NewGuid().ToString("N");

        using var alcance = _fabrica!.Services.CreateScope();
        var estudioId = await alcance.ServiceProvider.GetRequiredService<AltaEstudio>()
            .EjecutarAsync($"Estudio {Guid.NewGuid():N}", "starter", zonaHoraria: null);
        var alta = await alcance.ServiceProvider.GetRequiredService<AltaUsuario>()
            .EjecutarAsync(new SolicitudAltaUsuario(estudioId, email, "Dueño de prueba", Rol.Duenio), contrasenia);

        Assert.True(alta.Exito, string.Join(" ", alta.Errores));
        return new CuentaDePrueba(estudioId, email, contrasenia);
    }

    /// <summary>
    /// Da de alta un tatuador con su espacio, como el comando alta-tatuador.
    /// </summary>
    private async Task<CuentaDePrueba> CrearTatuadorAsync()
    {
        var email = $"{Guid.NewGuid():N}@tato.test";
        var contrasenia = Guid.NewGuid().ToString("N");

        using var alcance = _fabrica!.Services.CreateScope();
        var alta = await alcance.ServiceProvider.GetRequiredService<AltaTatuador>()
            .EjecutarAsync(email, "Tatuador de prueba", "starter", contrasenia);
        Assert.True(alta.Exito, string.Join(" ", alta.Errores));

        var usuarios = await alcance.ServiceProvider.GetRequiredService<AdministracionPorConsola>()
            .ListarUsuariosAsync(estudioId: null);
        return new CuentaDePrueba(usuarios.Single(u => u.Email == email).EstudioId, email, contrasenia);
    }

    /// <summary>
    /// Intenta iniciar sesión como el panel: pide el token antiforgery y manda el email y la contraseña. Cuenta para
    /// el límite de 5 por minuto.
    /// </summary>
    internal static async Task<HttpResponseMessage> IntentarLoginAsync(
        HttpClient cliente, string email, string contrasenia)
    {
        await PedirTokenAsync(cliente);
        return await cliente.PostAsJsonAsync("/api/auth/login", new { email, password = contrasenia });
    }

    private static async Task PedirTokenAsync(HttpClient cliente)
    {
        var respuesta = await cliente.GetFromJsonAsync<JsonElement>("/api/auth/antiforgery");

        cliente.DefaultRequestHeaders.Remove(AutenticacionExtensions.EncabezadoAntiforgery);
        cliente.DefaultRequestHeaders.Add(
            AutenticacionExtensions.EncabezadoAntiforgery, respuesta.GetProperty("token").GetString());
    }
}

/// <summary>
/// Un Dueño dado de alta para un test, con su estudio y su contraseña.
/// </summary>
internal sealed record CuentaDePrueba(Guid EstudioId, string Email, string Contrasenia);
