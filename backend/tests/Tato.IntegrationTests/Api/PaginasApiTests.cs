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

    [Theory]
    [InlineData("Encabezado")] // Como lo manda el cliente generado: el nombre del enum.
    [InlineData("sobre")] // Como lo escribe el README.
    public async Task QuitarFoto_ConElLugarEnMayusculaOMinuscula_Responde200(string lugar)
    {
        // Arrange: un Dueño crea la página del estudio, todavía sin fotos.
        using var panel = await _api.IniciarSesionAsync();
        var creada = await panel.PostAsJsonAsync(
            "/api/paginas", new { delEstudio = true, nombre = NombreUnico("Alkimya") });
        var id = (await creada.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetGuid();
        var version = (await panel.GetFromJsonAsync<JsonElement>($"/api/paginas/{id}")).GetProperty("version").GetString();

        // Act: quitar una foto que no tiene no cambia nada, pero pasa por la misma ruta que subirla.
        var respuesta = await panel.PostAsJsonAsync($"/api/paginas/{id}/fotos/{lugar}/quitar", new { version });

        // Assert
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
    }

    private static string NombreUnico(string nombre) => $"{nombre} {Guid.NewGuid():N}";
}
