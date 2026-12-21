using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace Tato.IntegrationTests.Api;

/// <summary>
/// Las rutas de «Mi página» por HTTP, como las llama el panel con el cliente generado. Qué hace cada acción lo prueban
/// en detalle PanelPaginasTests y PanelFotosPaginaTests.
/// </summary>
public sealed class PaginasApiTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _api;

    public PaginasApiTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task UnTatuador_EntraASuPagina_YCrearlaOtraVezResponde422()
    {
        // Arrange (D-79)
        using var panel = await _api.IniciarSesionAsync(deTatuador: true);
        var yo = await panel.GetFromJsonAsync<JsonElement>("/api/auth/yo");

        // Act
        var creada = await panel.PostAsJsonAsync("/api/paginas", new { nombre = NombreUnico("Nico") });
        var otra = await panel.PostAsJsonAsync("/api/paginas", new { nombre = NombreUnico("Otra") });
        var paginas = await panel.GetFromJsonAsync<JsonElement>("/api/paginas");

        // Assert
        Assert.True(yo.GetProperty("esTatuador").GetBoolean());
        Assert.Equal(HttpStatusCode.Created, creada.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, otra.StatusCode);
        Assert.False(Assert.Single(paginas.EnumerateArray()).GetProperty("esDelEstudio").GetBoolean());
    }

    [Theory]
    [InlineData("Encabezado")] // Como lo manda el cliente generado: el nombre del enum.
    [InlineData("sobre")] // Como lo escribe el README.
    public async Task QuitarFoto_ConElLugarEnMayusculaOMinuscula_Responde200(string lugar)
    {
        // Arrange: un Dueño crea la página del estudio, todavía sin fotos.
        using var panel = await _api.IniciarSesionAsync();
        var creada = await panel.PostAsJsonAsync(
            "/api/paginas", new { nombre = NombreUnico("Alkimya") });
        var id = (await creada.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        var version = (await panel.GetFromJsonAsync<JsonElement>($"/api/paginas/{id}")).GetProperty("version").GetString();

        // Act: quitar una foto que no tiene no cambia nada, pero pasa por la misma ruta que subirla.
        var respuesta = await panel.PostAsJsonAsync($"/api/paginas/{id}/fotos/{lugar}/quitar", new { version });

        // Assert
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
    }

    [Fact]
    public async Task Editar_ConUnLinkDeMapa_SinLugarResponde422_YConLugarElSitioLoMuestra()
    {
        // Arrange: D-73. La API de los tests usa un Google simulado (LectorDeMapasFalso).
        using var panel = await _api.IniciarSesionAsync();
        var nombre = NombreUnico("Alkimya");
        var creada = await panel.PostAsJsonAsync("/api/paginas", new { nombre });
        var id = (await creada.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        var pagina = await panel.GetFromJsonAsync<JsonElement>($"/api/paginas/{id}");
        var version = pagina.GetProperty("version").GetString();
        object Datos(string link, string? version) => new { nombre, ubicacion = "Calle 7", linkMapa = link, version };

        // Act
        var sinLugar = await panel.PutAsJsonAsync($"/api/paginas/{id}", Datos("https://maps.app.goo.gl/sin-lugar", version));
        var conLugar = await panel.PutAsJsonAsync($"/api/paginas/{id}", Datos("https://maps.app.goo.gl/AohD1tG48APhTdUM8", version));
        version = (await conLugar.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("version").GetString();
        await panel.PostAsJsonAsync($"/api/paginas/{id}/mostrar", new { version });
        using var visitante = _api.CrearCliente();
        var delSitio = await visitante.GetFromJsonAsync<JsonElement>(
            $"/api/publico/paginas/{pagina.GetProperty("direccion").GetString()}");

        // Assert
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sinLugar.StatusCode);
        Assert.Equal("RN-BLG-19", (await sinLugar.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("regla").GetString());
        Assert.Equal(HttpStatusCode.OK, conLugar.StatusCode);
        Assert.Equal(
            """{"link":"https://maps.app.goo.gl/AohD1tG48APhTdUM8","latitud":-34.951616,"longitud":-58.000106,"zoom":15}""",
            delSitio.GetProperty("mapa").GetRawText());
    }

    private static string NombreUnico(string nombre) => $"{nombre} {Guid.NewGuid():N}";
}
