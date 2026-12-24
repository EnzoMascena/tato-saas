using System.Net.Http.Json;
using System.Text.Json;
using Tato.Application.Portfolio;
using Tato.Domain.Portfolio;
using Tato.Infrastructure.Estudios;
using Tato.Infrastructure.Portfolio;
using Tato.IntegrationTests.Api;
using Tato.IntegrationTests.Estudios;

namespace Tato.IntegrationTests.Portfolio;

/// <summary>
/// El crédito y los links entre las páginas, como los ve un visitante sin sesión (doc 07, 7.3 y 7.4; RN-BLG-15). Lo que no
/// se tiene que ver: la página oculta, el tatuador de otro estudio y el que se fue (D-82).
/// </summary>
public sealed class CreditosDelSitioTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _api;

    public CreditosDelSitioTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Sobre_EnlazaAlEstudioConSusTatuadores_YAlTatuadorConCadaEstudio()
    {
        // Arrange: Nico está en dos estudios; Emma, en uno; Sofi, en otro que nada tiene que ver.
        var alkimya = await EstudioAsync("Alkimya");
        var budha = await EstudioAsync("Budha");
        var otro = await EstudioAsync("Otro");
        var nico = await TatuadorAsync("Nico", alkimya, budha);
        var emma = await TatuadorAsync("Emma", alkimya);
        await TatuadorAsync("Sofi", otro);

        // Act
        var deAlkimya = await PaginaAsync(alkimya.Direccion);
        var deNico = await PaginaAsync(nico.Direccion);

        // Assert: por nombre, con el de su página.
        Assert.Equal([emma.Direccion.Valor, nico.Direccion.Valor], deAlkimya.Artistas.Select(a => a.Direccion));
        Assert.Equal(["Emma", "Nico"], deAlkimya.Artistas.Select(a => a.Nombre.Split(' ')[0]));
        Assert.Empty(deAlkimya.Estudios);
        Assert.Equal([alkimya.Direccion.Valor, budha.Direccion.Valor], deNico.Estudios.Select(e => e.Direccion));
        Assert.Empty(deNico.Artistas);
    }

    [Fact]
    public async Task ConLaPaginaOcultaOSinCrear_NoAparece()
    {
        // Arrange: Emma oculta su página, y Sofi nunca la creó. El estudio oculto es el segundo de Nico.
        var alkimya = await EstudioAsync("Alkimya");
        var oculto = await EstudioAsync("Oculto");
        var nico = await TatuadorAsync("Nico", alkimya, oculto);
        var emma = await TatuadorAsync("Emma", alkimya);
        var sofi = await Cuentas.TatuadorSumadoAsync(_api, alkimya.Id, "Sofi");
        var trabajo = await alkimya.Panel.PublicarNuevaAsync(
            new DatosPublicacion("Rosa", Tatuadores: [nico.UsuarioId, emma.UsuarioId, sofi.UsuarioId]));
        await OcultarAsync(emma);
        await OcultarAsync(oculto);

        // Act
        var deAlkimya = await PaginaAsync(alkimya.Direccion);
        var detalle = await TrabajoAsync(alkimya.Direccion, trabajo);
        var deNico = await PaginaAsync(nico.Direccion);

        // Assert
        Assert.Equal([nico.Direccion.Valor], deAlkimya.Artistas.Select(a => a.Direccion));
        Assert.Equal([nico.Direccion.Valor], detalle.Tatuadores.Select(t => t.Direccion));
        Assert.Equal([alkimya.Direccion.Valor], deNico.Estudios.Select(e => e.Direccion));

        // Y cuando Emma la vuelve a mostrar, su crédito aparece solo.
        await MostrarAsync(emma);
        Assert.Equal(2, (await TrabajoAsync(alkimya.Direccion, trabajo)).Tatuadores.Count);
    }

    [Fact]
    public async Task ElQueSeFue_SaleDeLasTarjetas_YSusTrabajosConservanElCredito()
    {
        // Arrange
        var alkimya = await EstudioAsync("Alkimya");
        var nico = await TatuadorAsync("Nico", alkimya);
        var trabajo = await alkimya.Panel.PublicarNuevaAsync(new DatosPublicacion("Rosa", Tatuadores: [nico.UsuarioId]));
        var sinCredito = await alkimya.Panel.PublicarNuevaAsync(new DatosPublicacion("Sin crédito"));

        // Act
        await Cuentas.SeVaAsync(_api, alkimya.Id, nico.UsuarioId);

        // Assert
        Assert.Empty((await PaginaAsync(alkimya.Direccion)).Artistas);
        Assert.Empty((await PaginaAsync(nico.Direccion)).Estudios);
        Assert.Equal(
            nico.Direccion.Valor, Assert.Single((await TrabajoAsync(alkimya.Direccion, trabajo)).Tatuadores).Direccion);
        Assert.Empty((await TrabajoAsync(alkimya.Direccion, sinCredito)).Tatuadores);
    }

    [Fact]
    public async Task PorHttp_ElDetalleTraeElCredito_SinElIdDeLaCuenta()
    {
        // Arrange
        var alkimya = await EstudioAsync("Alkimya");
        var nico = await TatuadorAsync("Nico", alkimya);
        var trabajo = await alkimya.Panel.PublicarNuevaAsync(new DatosPublicacion("Rosa", Tatuadores: [nico.UsuarioId]));

        // Act
        var detalle = await _api.CrearCliente().GetFromJsonAsync<JsonElement>(
            $"/api/publico/paginas/{alkimya.Direccion}/publicaciones/{trabajo}");

        // Assert
        var tatuador = Assert.Single(detalle.GetProperty("tatuadores").EnumerateArray());
        Assert.Equal(["direccion", "nombre", "foto"], tatuador.EnumerateObject().Select(p => p.Name));
        Assert.DoesNotContain(nico.UsuarioId.ToString(), detalle.GetRawText());
        Assert.DoesNotContain(nico.Id.ToString(), detalle.GetRawText());
    }

    private async Task<ConPagina> EstudioAsync(string nombre)
    {
        var estudio = await Cuentas.EstudioAsync(_api);
        return await ConPaginaAsync(estudio.Id, estudio.Duenio, nombre);
    }

    private async Task<ConPagina> TatuadorAsync(string nombre, params ConPagina[] estudios)
    {
        var tatuador = await Cuentas.TatuadorAsync(_api, $"Cuenta de {nombre}");

        foreach (var estudio in estudios)
            await Cuentas.SumarAsync(_api, estudio.Id, tatuador.UsuarioId);

        return await ConPaginaAsync(tatuador.EspacioId, tatuador.Sesion, nombre);
    }

    private async Task<ConPagina> ConPaginaAsync(Guid espacioId, UsuarioFalso usuario, string nombre)
    {
        var panel = Panel.DelEstudio(_api.BaseDeDatos, espacioId, usuario, new AlmacenamientoEnMemoria());
        var (paginaId, direccion) = await panel.CrearPaginaVisibleAsync($"{nombre} {Guid.NewGuid():N}");
        return new(espacioId, usuario.UsuarioId!.Value, panel, paginaId, direccion);
    }

    private static async Task OcultarAsync(ConPagina de) =>
        await de.Panel.OcultarPaginaAsync(de.PaginaId, (await de.Panel.ObtenerPaginaAsync(de.PaginaId)).Version);

    private static async Task MostrarAsync(ConPagina de) =>
        await de.Panel.MostrarPaginaAsync(de.PaginaId, (await de.Panel.ObtenerPaginaAsync(de.PaginaId)).Version);

    private async Task<PaginaDelSitio> PaginaAsync(DireccionPublica direccion)
    {
        await using var db = _api.BaseDeDatos.CrearContexto(estudioId: null);
        return (await new ConsultasDelSitio(db, new VinculosEntreEspacios(db))
            .ObtenerPaginaAsync(direccion, CancellationToken.None))!;
    }

    private async Task<PublicacionDelSitioDetalle> TrabajoAsync(DireccionPublica direccion, Guid id)
    {
        await using var db = _api.BaseDeDatos.CrearContexto(estudioId: null);
        return (await new ConsultasDelSitio(db, new VinculosEntreEspacios(db))
            .ObtenerPublicacionAsync(direccion, id, CancellationToken.None))!;
    }

    private sealed record ConPagina(Guid Id, Guid UsuarioId, Panel Panel, Guid PaginaId, DireccionPublica Direccion);
}
