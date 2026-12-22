using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tato.Application.Comun;
using Tato.Application.Estudios;
using Tato.Domain.Comun;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Estudios;
using Tato.IntegrationTests.Api;
using Tato.IntegrationTests.Portfolio;

namespace Tato.IntegrationTests.Estudios;

/// <summary>
/// «Tatuadores del estudio», del lado del Dueño (D-78, RN-BLG-16): invitar, ver quiénes están y sacar a uno. Los casos
/// de uso corren con una sesión falsa, como en el panel; el último test pasa por HTTP. Esta clase hace 2 logins.
/// </summary>
public sealed class TatuadoresDelEstudioTests : IClassFixture<ApiFixture>
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);

    private readonly ApiFixture _api;
    private readonly RelojFijo _reloj = new(Ahora);

    public TatuadoresDelEstudioTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Invitar_DevuelveElCodigoUnaSolaVez_YEnLaBaseQuedaSoloSuHuella()
    {
        // Arrange
        var alkimya = await EstudioAsync();

        // Act
        var generada = await ComoAsync(alkimya.Id, alkimya.Duenio, t => t.InvitarAsync());

        // Assert: el código viaja en el link; en la base queda solo su SHA-256 (D-81).
        Assert.Equal(43, generada.Codigo.Length);
        Assert.Equal(Ahora.AddDays(7), generada.VenceEn);

        await using var db = _api.BaseDeDatos.CrearContexto(alkimya.Id);
        var guardada = await db.Invitaciones.SingleAsync();
        Assert.Equal(Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(generada.Codigo))), guardada.HuellaCodigo);
        Assert.Equal(alkimya.Duenio.UsuarioId, guardada.CreadaPor);
    }

    [Fact]
    public async Task SoloUnDuenioDeUnEstudio_GestionaSusTatuadores()
    {
        // Arrange
        var alkimya = await EstudioAsync();
        var nico = await TatuadorAsync("Nico");
        var administrativo = UsuarioFalso.Administrativo();

        // Act
        var invitarSiendoAdministrativo = await Assert.ThrowsAsync<AccesoDenegadoException>(
            () => ComoAsync(alkimya.Id, administrativo, t => t.InvitarAsync()));
        var listarSiendoAdministrativo = await Assert.ThrowsAsync<AccesoDenegadoException>(
            () => ComoAsync(alkimya.Id, administrativo, t => t.ListarAsync()));
        var sacarSiendoAdministrativo = await Assert.ThrowsAsync<AccesoDenegadoException>(
            () => ComoAsync(alkimya.Id, administrativo, async t => { await t.SacarAsync(nico.UsuarioId); return 0; }));
        // El tatuador es el Dueño de su espacio, pero su espacio no invita a nadie (D-79).
        var invitarEnSuEspacio = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => ComoAsync(nico.EspacioId, nico.Sesion, t => t.InvitarAsync()));

        // Assert
        Assert.NotNull(invitarSiendoAdministrativo);
        Assert.NotNull(listarSiendoAdministrativo);
        Assert.NotNull(sacarSiendoAdministrativo);
        Assert.Equal("RN-BLG-16", invitarEnSuEspacio.Regla);
    }

    [Fact]
    public async Task Listar_TraeLosTatuadoresQueEstan_YNoLosQueSeFueronNiLosDeOtroEstudio()
    {
        // Arrange
        var alkimya = await EstudioAsync();
        var otro = await EstudioAsync();
        var nico = await TatuadorAsync("Nico");
        var emma = await TatuadorAsync("Emma");
        var sofi = await TatuadorAsync("Sofi");
        await SumarAsync(alkimya.Id, nico.UsuarioId);
        await SumarAsync(alkimya.Id, emma.UsuarioId);
        await SumarAsync(otro.Id, sofi.UsuarioId);
        await ComoAsync(alkimya.Id, alkimya.Duenio, async t => { await t.SacarAsync(emma.UsuarioId); return 0; });

        // Act
        var lista = await ComoAsync(alkimya.Id, alkimya.Duenio, t => t.ListarAsync());

        // Assert: ni el Dueño, ni Emma, que se fue, ni Sofi, que es de otro estudio.
        var tatuador = Assert.Single(lista);
        Assert.Equal(nico.UsuarioId, tatuador.UsuarioId);
        Assert.Equal("Nico", tatuador.Nombre);
        Assert.Equal(Ahora, tatuador.SeSumoEn);
    }

    [Fact]
    public async Task Sacar_NoLoBorra_QuedaCuandoSeFue()
    {
        // Arrange: el crédito de sus trabajos se mantiene porque sigue en la base (D-78).
        var alkimya = await EstudioAsync();
        var nico = await TatuadorAsync("Nico");
        await SumarAsync(alkimya.Id, nico.UsuarioId);
        _reloj.Avanzar(TimeSpan.FromDays(3));

        // Act
        await ComoAsync(alkimya.Id, alkimya.Duenio, async t => { await t.SacarAsync(nico.UsuarioId); return 0; });

        // Assert
        await using var db = _api.BaseDeDatos.CrearContexto(alkimya.Id);
        var integrante = await db.Integrantes.SingleAsync(i => i.UsuarioId == nico.UsuarioId);
        Assert.Equal(Ahora.AddDays(3), integrante.SeFueEn);
    }

    [Fact]
    public async Task Sacar_AUnoDeOtroEstudio_OAlDuenio_NoLoEncuentra()
    {
        // Arrange
        var alkimya = await EstudioAsync();
        var otro = await EstudioAsync();
        var sofi = await TatuadorAsync("Sofi");
        await SumarAsync(otro.Id, sofi.UsuarioId);

        // Act
        await Assert.ThrowsAsync<NoEncontradoException>(
            () => ComoAsync(alkimya.Id, alkimya.Duenio, async t => { await t.SacarAsync(sofi.UsuarioId); return 0; }));
        await Assert.ThrowsAsync<NoEncontradoException>(
            () => ComoAsync(alkimya.Id, alkimya.Duenio, async t => { await t.SacarAsync(alkimya.Duenio.UsuarioId!.Value); return 0; }));

        // Assert: Sofi sigue en su estudio.
        var deOtro = await ComoAsync(otro.Id, otro.Duenio, t => t.ListarAsync());
        Assert.Equal(sofi.UsuarioId, Assert.Single(deOtro).UsuarioId);
    }

    [Fact]
    public async Task PorHttp_ElDuenioInvitaYVeLaLista_YLaCuentaDeUnTatuadorNoInvita()
    {
        // Arrange
        var duenio = await _api.IniciarSesionAsync();
        var tatuador = await _api.IniciarSesionAsync(deTatuador: true);

        // Act
        var invitar = await duenio.PostAsync("/api/tatuadores/invitaciones", content: null);
        var lista = await duenio.GetFromJsonAsync<JsonElement>("/api/tatuadores");
        var sacarANadie = await duenio.PostAsync($"/api/tatuadores/{Guid.NewGuid()}/sacar", content: null);
        var invitarSiendoTatuador = await tatuador.PostAsync("/api/tatuadores/invitaciones", content: null);

        // Assert
        Assert.Equal(HttpStatusCode.OK, invitar.StatusCode);
        Assert.Equal(43, (await invitar.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("codigo").GetString()!.Length);
        Assert.Empty(lista.EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, sacarANadie.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invitarSiendoTatuador.StatusCode);
        Assert.Equal(
            "RN-BLG-16",
            (await invitarSiendoTatuador.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("regla").GetString());
    }

    /// <summary>
    /// Corre el caso de uso con un contexto nuevo, como cada pedido, con la sesión de ese usuario en ese espacio.
    /// </summary>
    private async Task<T> ComoAsync<T>(Guid estudioId, UsuarioFalso usuario, Func<TatuadoresDelEstudio, Task<T>> accion)
    {
        await using var db = _api.BaseDeDatos.CrearContexto(estudioId);
        var tatuadores = new TatuadoresDelEstudio(
            new RepositorioTatuadores(db), new ConsultasTatuadores(db), new EstudioFalso(estudioId), usuario, _reloj);
        return await accion(tatuadores);
    }

    /// <summary>
    /// Un estudio con su Dueño, dado de alta como por consola.
    /// </summary>
    private async Task<(Guid Id, UsuarioFalso Duenio)> EstudioAsync()
    {
        var cuenta = await _api.CrearDuenioAsync();
        return (cuenta.EstudioId, UsuarioFalso.Duenio() with { UsuarioId = await UsuarioIdAsync(cuenta.Email) });
    }

    /// <summary>
    /// La cuenta de un tatuador con su espacio, como alta-tatuador, y su sesión, que es la de su espacio (D-79).
    /// </summary>
    private async Task<(Guid UsuarioId, Guid EspacioId, UsuarioFalso Sesion)> TatuadorAsync(string nombre)
    {
        var email = $"{Guid.NewGuid():N}@tato.test";
        using var alcance = _api.Servicios.CreateScope();
        var alta = await alcance.ServiceProvider.GetRequiredService<AltaTatuador>()
            .EjecutarAsync(email, nombre, "starter", Guid.NewGuid().ToString("N"));
        Assert.True(alta.Exito, string.Join(" ", alta.Errores));

        var usuarioId = await UsuarioIdAsync(email);
        var espacioId = (await alcance.ServiceProvider.GetRequiredService<AdministracionPorConsola>()
            .ListarUsuariosAsync(estudioId: null)).Single(u => u.Email == email).EstudioId;
        return (usuarioId, espacioId, UsuarioFalso.Tatuador() with { UsuarioId = usuarioId });
    }

    /// <summary>
    /// Lo suma al estudio directo en la base, sin invitación, y en la hora del reloj del test.
    /// </summary>
    private async Task SumarAsync(Guid estudioId, Guid usuarioId)
    {
        await using var db = _api.BaseDeDatos.CrearContexto(estudioId: null);
        db.Integrantes.Add(Integrante.Crear(estudioId, usuarioId, Rol.Tatuador, _reloj.GetUtcNow()));
        await db.SaveChangesAsync();
    }

    private async Task<Guid> UsuarioIdAsync(string email)
    {
        using var alcance = _api.Servicios.CreateScope();
        return (await alcance.ServiceProvider.GetRequiredService<UserManager<CuentaUsuario>>().FindByEmailAsync(email))!.Id;
    }
}
