using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tato.Application.Comun;
using Tato.Application.Portfolio;
using Tato.Domain.Portfolio;
using Tato.Infrastructure.Estudios;
using Tato.Infrastructure.Portfolio;
using Tato.IntegrationTests.Portfolio;

namespace Tato.IntegrationTests.Api;

/// <summary>
/// Las visitas del sitio (D-74, D-77, RN-BLG-14), por HTTP y contra la base: qué se cuenta, qué se guarda y qué no.
/// </summary>
public sealed class VisitasApiTests : IClassFixture<ApiFixture>
{
    private const string Celular = "Mozilla/5.0 (Linux; Android 14; SM-A546E) AppleWebKit/537.36 Chrome/131.0 Mobile Safari/537.36";

    private readonly ApiFixture _api;

    public VisitasApiTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task UnaVisitaALaPublicacion_SumaAlOjitoYQuedaRegistradaConSuPaisYSuOrigen()
    {
        // Arrange
        var (panel, direccion, id) = await PublicadaAsync();
        var version = (await panel.ObtenerAsync(id)).Version;
        using var visitante = Visitante("AR");

        // Act: sin sesión ni token antiforgery.
        var primera = await VisitarAsync(visitante, $"{direccion}/publicaciones/{id}", "https://l.instagram.com/");
        await VisitarAsync(visitante, $"{direccion}/publicaciones/{id}", null, marca: "wsp");

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, primera.StatusCode);
        await using var db = _api.BaseDeDatos.CrearContexto(panel.EstudioId);
        Assert.Equal(2, (await db.ContadoresVisitas.SingleAsync()).Cantidad);
        var visitas = await db.Visitas.OrderBy(v => v.Id).ToListAsync();
        Assert.Equal([OrigenVisita.Instagram, OrigenVisita.WhatsApp], visitas.Select(v => v.Origen));
        Assert.All(visitas, v => Assert.Equal(("AR", (Guid?)id), (v.Pais, v.PublicacionId)));

        // La publicación no cambia de versión: a quien la está editando no le salta un conflicto.
        Assert.Equal(version, (await panel.ObtenerAsync(id)).Version);
        Assert.Equal(2, await VisitasEnElPanelAsync(panel, id));
    }

    [Fact]
    public async Task UnaVisitaALaPagina_QuedaRegistradaYNoSumaANingunaPublicacion()
    {
        var (panel, direccion, _) = await PublicadaAsync();
        using var visitante = Visitante(pais: null);

        var respuesta = await VisitarAsync(visitante, $"{direccion}", null);

        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        await using var db = _api.BaseDeDatos.CrearContexto(panel.EstudioId);
        var visita = await db.Visitas.SingleAsync();
        Assert.Equal((null, null, OrigenVisita.Directo), (visita.PublicacionId, visita.Pais, visita.Origen));
        Assert.Empty(await db.ContadoresVisitas.ToListAsync());
    }

    [Fact]
    public async Task ElNumero_SeVeEnElSitio_YUnaVisitaNoVaciaLaCache()
    {
        // Arrange
        var (_, direccion, id) = await PublicadaAsync();
        using var visitante = Visitante("AR");
        await VisitarAsync(visitante, $"{direccion}/publicaciones/{id}", null);

        // Act: se lee, queda en la caché, y llega otra visita.
        var grilla = await visitante.GetFromJsonAsync<JsonElement>($"/api/publico/paginas/{direccion}/publicaciones");
        var antes = await DetalleAsync(visitante, direccion, id);
        await VisitarAsync(visitante, $"{direccion}/publicaciones/{id}", null);
        var despues = await DetalleAsync(visitante, direccion, id);

        // Assert
        Assert.Equal(1, grilla.GetProperty("items")[0].GetProperty("visitas").GetInt32());
        Assert.Equal((1, 1), (antes, despues));
    }

    [Fact]
    public async Task LoQueNoSeVe_Responde404YNoCuenta()
    {
        // Arrange: una publicación oculta, y una visible pedida desde la página de otro estudio.
        var (panel, direccion, oculta) = await PublicadaAsync();
        await panel.OcultarAsync(oculta, (await panel.ObtenerAsync(oculta)).Version);
        var (otroPanel, _, deOtro) = await PublicadaAsync();
        using var visitante = Visitante("AR");

        // Act & Assert
        foreach (var ruta in new[] { $"{direccion}/publicaciones/{oculta}", $"{direccion}/publicaciones/{deOtro}", "no-existe" })
            Assert.Equal(HttpStatusCode.NotFound, (await VisitarAsync(visitante, ruta, null)).StatusCode);

        foreach (var estudio in new[] { panel.EstudioId, otroPanel.EstudioId })
        {
            await using var db = _api.BaseDeDatos.CrearContexto(estudio);
            Assert.False(await db.Visitas.AnyAsync());
            Assert.False(await db.ContadoresVisitas.AnyAsync());
        }
    }

    [Fact]
    public async Task UnRobot_RecibeLoMismoPeroNoCuenta()
    {
        var (panel, direccion, id) = await PublicadaAsync();
        using var robot = Visitante("US", "Mozilla/5.0 (compatible; Googlebot/2.1; +http://www.google.com/bot.html)");

        var respuesta = await VisitarAsync(robot, $"{direccion}/publicaciones/{id}", null);

        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        await using var db = _api.BaseDeDatos.CrearContexto(panel.EstudioId);
        Assert.False(await db.Visitas.AnyAsync());
    }

    [Fact]
    public async Task VariasALaVez_CuentanTodas()
    {
        // Arrange: también la primera, que es la que crea el contador.
        var (panel, direccion, id) = await PublicadaAsync();
        using var visitante = Visitante("AR");

        // Act
        await Task.WhenAll(Enumerable.Range(0, 20)
            .Select(_ => VisitarAsync(visitante, $"{direccion}/publicaciones/{id}", null)));

        // Assert
        await using var db = _api.BaseDeDatos.CrearContexto(panel.EstudioId);
        Assert.Equal(20, (await db.ContadoresVisitas.SingleAsync()).Cantidad);
        Assert.Equal(20, await db.Visitas.CountAsync());
    }

    [Fact]
    public async Task BorrarLasViejas_NoBajaElContador_YEliminarLaPublicacionSeLlevaTodo()
    {
        // Arrange: una visita de hace más de 6 meses y otra de hoy.
        var (panel, direccion, id) = await PublicadaAsync();
        var hoy = DateTimeOffset.UtcNow;
        await using var db = _api.BaseDeDatos.CrearContexto(panel.EstudioId);
        var paginaId = (await db.PaginasPublicas.SingleAsync()).Id;
        var visitas = new RepositorioVisitas(db);

        foreach (var fecha in new[] { hoy.AddMonths(-7), hoy })
            await visitas.RegistrarAsync(
                Visita.Crear(panel.EstudioId, paginaId, id, fecha, "AR", OrigenVisita.Directo), CancellationToken.None);

        // Act
        await visitas.BorrarAnterioresAsync(hoy.AddMonths(-6), CancellationToken.None);

        // Assert
        Assert.Equal(1, await db.Visitas.CountAsync());
        Assert.Equal(2, await VisitasEnElPanelAsync(panel, id));

        await panel.EliminarAsync(id, (await panel.ObtenerAsync(id)).Version);
        Assert.False(await db.Visitas.AnyAsync());
        Assert.False(await db.ContadoresVisitas.AnyAsync());
    }

    [Fact]
    public async Task AlArrancar_LaApiBorraSolaLasViejas()
    {
        // Arrange
        var (panel, _, _) = await PublicadaAsync();
        await using var db = _api.BaseDeDatos.CrearContexto(panel.EstudioId);
        var paginaId = (await db.PaginasPublicas.SingleAsync()).Id;
        await new RepositorioVisitas(db).RegistrarAsync(
            Visita.Crear(panel.EstudioId, paginaId, null, DateTimeOffset.UtcNow.AddMonths(-7), null, OrigenVisita.Directo),
            CancellationToken.None);
        using var borrado = ActivatorUtilities.CreateInstance<BorrarVisitasViejas>(_api.Servicios);

        // Act
        await borrado.StartAsync(CancellationToken.None);

        for (var i = 0; i < 50 && await db.Visitas.AnyAsync(); i++)
            await Task.Delay(100);

        // Assert
        Assert.False(await db.Visitas.AnyAsync());
        await borrado.StopAsync(CancellationToken.None);
    }

    private async Task<(Panel Panel, DireccionPublica Direccion, Guid Id)> PublicadaAsync()
    {
        var panel = await Panel.CrearAsync(_api.BaseDeDatos, UsuarioFalso.Duenio(), almacenamiento: _api.Almacenamiento);
        var (_, direccion) = await panel.CrearPaginaVisibleAsync($"Alkimya {Guid.NewGuid():N}");
        return (panel, direccion, await panel.PublicarNuevaAsync(new DatosPublicacion("Espiral")));
    }

    private HttpClient Visitante(string? pais, string userAgent = Celular)
    {
        var cliente = _api.CrearCliente();
        cliente.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", userAgent);

        // Lo que agrega Cloudflare.
        if (pais is not null)
            cliente.DefaultRequestHeaders.Add("CF-IPCountry", pais);

        return cliente;
    }

    private static Task<HttpResponseMessage> VisitarAsync(
        HttpClient cliente, string ruta, string? referente, string? marca = null) =>
        cliente.PostAsJsonAsync($"/api/publico/paginas/{ruta}/visitas", new { referente, marca });

    private static async Task<int> DetalleAsync(HttpClient cliente, DireccionPublica direccion, Guid id) =>
        (await cliente.GetFromJsonAsync<JsonElement>($"/api/publico/paginas/{direccion}/publicaciones/{id}"))
            .GetProperty("visitas").GetInt32();

    private async Task<int> VisitasEnElPanelAsync(Panel panel, Guid id)
    {
        await using var db = _api.BaseDeDatos.CrearContexto(panel.EstudioId);
        var lista = await new ConsultasPublicaciones(db, new ReferenciasDelEstudio(db, new EstudioFalso(null))).ListarAsync(
            new FiltroPublicaciones(Estado: null, new Paginacion(1, 20)), CancellationToken.None);
        return lista.Items.Single(p => p.Id == id).Visitas;
    }
}
