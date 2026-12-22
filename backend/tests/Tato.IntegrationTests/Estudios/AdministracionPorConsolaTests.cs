using System.Net;
using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tato.Application.Estudios;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Estudios;
using Tato.Infrastructure.Persistencia;
using Tato.IntegrationTests.Api;

namespace Tato.IntegrationTests.Estudios;

/// <summary>
/// Los casos de uso de los comandos de consola (D-76) contra la base, y el login por HTTP después de cambiar el email
/// o la contraseña. Cada llamada usa un alcance nuevo, como cada corrida de un comando. Ojo con el límite de 5 logins
/// por minuto: esta clase hace 4.
/// </summary>
public sealed class AdministracionPorConsolaTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _api;

    public AdministracionPorConsolaTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task EditarEstudio_CambiaLoQueVieneYDejaIgualLoQueVieneEnNull()
    {
        // Arrange
        var cuenta = await _api.CrearDuenioAsync();

        // Act
        var resultado = await AdminAsync(a => a.EditarEstudioAsync(
            cuenta.EstudioId, new CambiosEstudio(Nombre: "Alkimya", ZonaHoraria: "America/La_Paz", MaxFotosPorPublicacion: 5)));

        // Assert
        Assert.True(resultado.Exito);
        var estudio = (await AdminAsync(a => a.ListarEstudiosAsync())).Single(e => e.Id == cuenta.EstudioId);
        Assert.Equal(new EstudioResumen(cuenta.EstudioId, TipoEspacio.Estudio, "Alkimya", "starter", "America/La_Paz", 5), estudio);
    }

    [Fact]
    public async Task EditarEstudio_ConZonaQueNoExiste_LanzaArgumentExceptionYNoGuardaNada()
    {
        // Arrange
        var cuenta = await _api.CrearDuenioAsync();

        // Act & Assert
        await Assert.ThrowsAsync<ArgumentException>(() => AdminAsync(a => a.EditarEstudioAsync(
            cuenta.EstudioId, new CambiosEstudio(Nombre: "Otro nombre", ZonaHoraria: "Argentina"))));

        var estudio = (await AdminAsync(a => a.ListarEstudiosAsync())).Single(e => e.Id == cuenta.EstudioId);
        Assert.NotEqual("Otro nombre", estudio.Nombre);
    }

    [Fact]
    public async Task EditarEstudio_QueNoExiste_Falla()
    {
        var resultado = await AdminAsync(a => a.EditarEstudioAsync(Guid.NewGuid(), new CambiosEstudio(Nombre: "X")));

        Assert.False(resultado.Exito);
    }

    [Fact]
    public async Task ListarUsuarios_DeUnEstudio_NoTraeLosDeOtro()
    {
        // Arrange
        var uno = await _api.CrearDuenioAsync();
        var otro = await _api.CrearDuenioAsync();

        // Act
        var delPrimero = await AdminAsync(a => a.ListarUsuariosAsync(uno.EstudioId));
        var todos = await AdminAsync(a => a.ListarUsuariosAsync(estudioId: null));

        // Assert
        var usuario = Assert.Single(delPrimero);
        Assert.Equal(uno.Email, usuario.Email);
        Assert.False(usuario.Suspendido);
        Assert.Contains(todos, u => u.Email == otro.Email);
    }

    [Fact]
    public async Task EditarUsuario_ConOtroEmail_EntraConElNuevoYNoConElViejo()
    {
        // Arrange
        var cuenta = await _api.CrearDuenioAsync();
        var nuevo = $"{Guid.NewGuid():N}@tato.test";

        // Act
        var resultado = await AdminAsync(a => a.EditarUsuarioAsync(
            cuenta.Email, new CambiosUsuario(Email: nuevo, Nombre: "Enzo")));

        // Assert
        Assert.True(resultado.Exito, string.Join(" ", resultado.Errores));
        using var cliente = _api.CrearCliente();
        var conElViejo = await ApiFixture.IntentarLoginAsync(cliente, cuenta.Email, cuenta.Contrasenia);
        var conElNuevo = await ApiFixture.IntentarLoginAsync(cliente, nuevo, cuenta.Contrasenia);
        Assert.Equal(HttpStatusCode.Unauthorized, conElViejo.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, conElNuevo.StatusCode);
        Assert.Equal("Enzo", (await AdminAsync(a => a.ListarUsuariosAsync(cuenta.EstudioId))).Single().Nombre);
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task EditarUsuario_ConEmailDeOtroOInvalido_FallaYNoCambiaNada(bool deOtro)
    {
        // Arrange
        var cuenta = await _api.CrearDuenioAsync();
        var email = deOtro ? (await _api.CrearDuenioAsync()).Email : "no-es-un-email";

        // Act
        var resultado = await AdminAsync(a => a.EditarUsuarioAsync(
            cuenta.Email, new CambiosUsuario(Email: email, Nombre: "No se guarda")));

        // Assert
        Assert.False(resultado.Exito);
        var usuario = (await AdminAsync(a => a.ListarUsuariosAsync(cuenta.EstudioId))).Single();
        Assert.Equal(cuenta.Email, usuario.Email);
        Assert.Equal("Dueño de prueba", usuario.Nombre);
    }

    [Fact]
    public async Task EditarUsuario_ConOtrosRoles_LaSesionTomaElEstudioYLosRolesNuevos()
    {
        // Arrange
        var cuenta = await _api.CrearDuenioAsync();

        // Act
        await AdminAsync(a => a.EditarUsuarioAsync(cuenta.Email, new CambiosUsuario(Roles: Rol.Administrativo)));

        // Assert
        var sesion = await SesionAsync(cuenta.Email);

        Assert.Equal(cuenta.EstudioId.ToString(), sesion.FindFirst(ClaimsTato.EstudioId)?.Value);
        Assert.True(sesion.IsInRole(nameof(Rol.Administrativo)));
        Assert.False(sesion.IsInRole(nameof(Rol.Duenio)));
    }

    [Fact]
    public async Task AltaUsuario_ConContraseniaCorta_NoDejaNiElUsuarioNiSuLugarEnElEstudio()
    {
        // Arrange
        var estudioId = (await _api.CrearDuenioAsync()).EstudioId;
        var email = $"{Guid.NewGuid():N}@tato.test";
        using var alcance = _api.Servicios.CreateScope();

        // Act
        var resultado = await alcance.ServiceProvider.GetRequiredService<AltaUsuario>()
            .EjecutarAsync(new SolicitudAltaUsuario(estudioId, email, "No se guarda", Rol.Duenio), "corta");

        // Assert: en el estudio sigue solo el Dueño del arranque.
        Assert.False(resultado.Exito);
        await using var db = _api.BaseDeDatos.CrearContexto(estudioId);
        Assert.Single(await db.Integrantes.ToListAsync());
        Assert.False(await db.Usuarios.IgnoreQueryFilters().AnyAsync(u => u.Email == email));
    }

    [Fact]
    public async Task AltaTatuador_CreaLaCuentaConSuEspacioYSusCatalogos()
    {
        // Act
        var (email, resultado) = await AltaTatuadorAsync(Guid.NewGuid().ToString("N"));

        // Assert
        Assert.True(resultado.Exito, string.Join(" ", resultado.Errores));
        var tatuador = (await AdminAsync(a => a.ListarUsuariosAsync(estudioId: null))).Single(u => u.Email == email);
        Assert.Equal((TipoEspacio.Tatuador, Rol.Duenio, "Nico"), (tatuador.Tipo, tatuador.Roles, tatuador.Estudio));
        await using var db = _api.BaseDeDatos.CrearContexto(tatuador.EstudioId);
        Assert.Equal(CatalogosIniciales.Estilos.Count, await db.Estilos.CountAsync());
        Assert.Equal(CatalogosIniciales.ZonasCuerpo.Count, await db.ZonasCuerpo.CountAsync());
    }

    [Fact]
    public async Task AltaTatuador_ConContraseniaCorta_NoDejaNiLaCuentaNiElEspacio()
    {
        // Arrange
        var antes = (await AdminAsync(a => a.ListarEstudiosAsync())).Count;

        // Act
        var (email, resultado) = await AltaTatuadorAsync("corta");

        // Assert
        Assert.False(resultado.Exito);
        Assert.Equal(antes, (await AdminAsync(a => a.ListarEstudiosAsync())).Count);
        Assert.DoesNotContain(await AdminAsync(a => a.ListarUsuariosAsync(estudioId: null)), u => u.Email == email);
    }

    [Fact]
    public async Task ElEspacioDeUnTatuador_NoAdmiteOtraCuentaNiOtrosRoles()
    {
        // Arrange (D-79)
        var (email, _) = await AltaTatuadorAsync(Guid.NewGuid().ToString("N"));
        var espacioId = (await AdminAsync(a => a.ListarUsuariosAsync(estudioId: null))).Single(u => u.Email == email).EstudioId;
        using var alcance = _api.Servicios.CreateScope();

        // Act
        var otraCuenta = await alcance.ServiceProvider.GetRequiredService<AltaUsuario>().EjecutarAsync(
            new SolicitudAltaUsuario(espacioId, $"{Guid.NewGuid():N}@tato.test", "Otra", Rol.Administrativo),
            Guid.NewGuid().ToString("N"));
        var otrosRoles = await AdminAsync(a => a.EditarUsuarioAsync(email, new CambiosUsuario(Roles: Rol.Administrativo)));

        // Assert
        Assert.False(otraCuenta.Exito);
        Assert.False(otrosRoles.Exito);
        Assert.Equal(Rol.Duenio, Assert.Single(await AdminAsync(a => a.ListarUsuariosAsync(espacioId))).Roles);
    }

    [Fact]
    public async Task UnTatuadorQueEstaEnUnEstudio_IniciaSesionEnSuEspacio_YSeAdministraIgual()
    {
        // Arrange: un tatuador que además se sumó a un estudio (D-78).
        var (email, _) = await AltaTatuadorAsync(Guid.NewGuid().ToString("N"));
        var espacioId = (await AdminAsync(a => a.ListarUsuariosAsync(estudioId: null))).Single(u => u.Email == email).EstudioId;
        var estudio = await _api.CrearDuenioAsync();
        await SumarComoTatuadorAsync(email, estudio.EstudioId);

        // Act
        var sesion = await SesionAsync(email);
        var otrosRoles = await AdminAsync(a => a.EditarUsuarioAsync(email, new CambiosUsuario(Roles: Rol.Administrativo)));

        // Assert: entra a su espacio, nunca al del estudio, y sigue siendo la cuenta de un tatuador (D-79).
        Assert.Equal(espacioId.ToString(), sesion.FindFirst(ClaimsTato.EstudioId)?.Value);
        Assert.True(sesion.IsInRole(nameof(Rol.Duenio)));
        Assert.False(sesion.IsInRole(nameof(Rol.Tatuador)));
        Assert.True(sesion.HasClaim(c => c.Type == ClaimsTato.EsTatuador));
        Assert.False(otrosRoles.Exito);
        Assert.Equal(
            Rol.Tatuador,
            (await AdminAsync(a => a.ListarUsuariosAsync(estudio.EstudioId))).Single(u => u.Email == email).Roles);
    }

    [Fact]
    public async Task LaCuentaDeUnEstudio_NoPuedeSerDeUnTatuador()
    {
        // Arrange (D-79)
        var cuenta = await _api.CrearDuenioAsync();
        using var alcance = _api.Servicios.CreateScope();

        // Act
        var alta = await alcance.ServiceProvider.GetRequiredService<AltaUsuario>().EjecutarAsync(
            new SolicitudAltaUsuario(cuenta.EstudioId, $"{Guid.NewGuid():N}@tato.test", "Nico", Rol.Tatuador),
            Guid.NewGuid().ToString("N"));
        var edicion = await AdminAsync(a => a.EditarUsuarioAsync(cuenta.Email, new CambiosUsuario(Roles: Rol.Tatuador)));

        // Assert
        Assert.False(alta.Exito);
        Assert.False(edicion.Exito);
        Assert.Equal(Rol.Duenio, Assert.Single(await AdminAsync(a => a.ListarUsuariosAsync(cuenta.EstudioId))).Roles);
    }

    [Fact]
    public async Task EditarUsuario_QueNoExiste_Falla()
    {
        var resultado = await AdminAsync(a => a.EditarUsuarioAsync("nadie@tato.test", new CambiosUsuario(Nombre: "X")));

        Assert.False(resultado.Exito);
    }

    [Fact]
    public async Task CambiarContrasenia_EntraConLaNuevaYNoConLaVieja()
    {
        // Arrange
        var cuenta = await _api.CrearDuenioAsync();
        var nueva = Guid.NewGuid().ToString("N");

        // Act
        var resultado = await AdminAsync(a => a.CambiarContraseniaAsync(cuenta.Email, nueva));

        // Assert
        Assert.True(resultado.Exito, string.Join(" ", resultado.Errores));
        using var cliente = _api.CrearCliente();
        var conLaVieja = await ApiFixture.IntentarLoginAsync(cliente, cuenta.Email, cuenta.Contrasenia);
        var conLaNueva = await ApiFixture.IntentarLoginAsync(cliente, cuenta.Email, nueva);
        Assert.Equal(HttpStatusCode.Unauthorized, conLaVieja.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, conLaNueva.StatusCode);
    }

    [Fact]
    public async Task CambiarContrasenia_Corta_FallaYQuedaLaVieja()
    {
        // Arrange
        var cuenta = await _api.CrearDuenioAsync();

        // Act
        var resultado = await AdminAsync(a => a.CambiarContraseniaAsync(cuenta.Email, "corta"));

        // Assert: sin login por HTTP, para no gastar el límite de 5 por minuto.
        Assert.False(resultado.Exito);
        using var alcance = _api.Servicios.CreateScope();
        var usuarios = alcance.ServiceProvider.GetRequiredService<UserManager<CuentaUsuario>>();
        var cuentaIdentity = await usuarios.FindByEmailAsync(cuenta.Email);
        Assert.True(await usuarios.CheckPasswordAsync(cuentaIdentity!, cuenta.Contrasenia));
    }

    [Fact]
    public async Task SuspenderYReactivar_GuardanElEstado_YSuspenderCierraLasSesiones()
    {
        // Arrange
        var cuenta = await _api.CrearDuenioAsync();
        var sello = await SelloDeSeguridadAsync(cuenta.Email);

        // Act
        var suspension = await AdminAsync(a => a.SuspenderAsync(cuenta.Email));
        var suspendido = (await AdminAsync(a => a.ListarUsuariosAsync(cuenta.EstudioId))).Single().Suspendido;
        var selloAlSuspender = await SelloDeSeguridadAsync(cuenta.Email);
        var reactivacion = await AdminAsync(a => a.ReactivarAsync(cuenta.Email));

        // Assert: con otro sello, Identity rechaza las cookies que ya estaban dadas (D-69).
        Assert.True(suspension.Exito);
        Assert.True(suspendido);
        Assert.NotEqual(sello, selloAlSuspender);
        Assert.True(reactivacion.Exito);
        Assert.False((await AdminAsync(a => a.ListarUsuariosAsync(cuenta.EstudioId))).Single().Suspendido);
    }

    [Fact]
    public async Task Suspender_QueNoExiste_Falla()
    {
        var resultado = await AdminAsync(a => a.SuspenderAsync("nadie@tato.test"));

        Assert.False(resultado.Exito);
    }

    /// <summary>
    /// Corre un caso de uso en un alcance nuevo, como una corrida del comando.
    /// </summary>
    private async Task<T> AdminAsync<T>(Func<AdministracionPorConsola, Task<T>> accion)
    {
        using var alcance = _api.Servicios.CreateScope();
        return await accion(alcance.ServiceProvider.GetRequiredService<AdministracionPorConsola>());
    }

    private async Task<(string Email, ResultadoAlta Resultado)> AltaTatuadorAsync(string contrasenia)
    {
        var email = $"{Guid.NewGuid():N}@tato.test";
        using var alcance = _api.Servicios.CreateScope();
        var resultado = await alcance.ServiceProvider.GetRequiredService<AltaTatuador>()
            .EjecutarAsync(email, "Nico", "piloto", contrasenia);
        return (email, resultado);
    }

    /// <summary>
    /// Los claims que van en la cookie, sin login por HTTP para no gastar el límite de 5 por minuto.
    /// </summary>
    private async Task<ClaimsPrincipal> SesionAsync(string email)
    {
        using var alcance = _api.Servicios.CreateScope();
        var cuenta = await alcance.ServiceProvider.GetRequiredService<UserManager<CuentaUsuario>>().FindByEmailAsync(email);
        return await alcance.ServiceProvider.GetRequiredService<IUserClaimsPrincipalFactory<CuentaUsuario>>()
            .CreateAsync(cuenta!);
    }

    /// <summary>
    /// Suma la cuenta a un estudio como tatuador, directo en la base: sin sesión, como por consola.
    /// </summary>
    private async Task SumarComoTatuadorAsync(string email, Guid estudioId)
    {
        using var alcance = _api.Servicios.CreateScope();
        var cuenta = await alcance.ServiceProvider.GetRequiredService<UserManager<CuentaUsuario>>().FindByEmailAsync(email);
        var contexto = alcance.ServiceProvider.GetRequiredService<TatoDbContext>();
        contexto.Integrantes.Add(Integrante.Crear(estudioId, cuenta!.Id, Rol.Tatuador, DateTimeOffset.UtcNow));
        await contexto.SaveChangesAsync();
    }

    private async Task<string?> SelloDeSeguridadAsync(string email)
    {
        using var alcance = _api.Servicios.CreateScope();
        var usuarios = alcance.ServiceProvider.GetRequiredService<UserManager<CuentaUsuario>>();
        return await usuarios.GetSecurityStampAsync((await usuarios.FindByEmailAsync(email))!);
    }
}
