using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Tato.Domain.Portfolio;
using Tato.IntegrationTests.Portfolio;

namespace Tato.IntegrationTests.Api;

/// <summary>
/// «Mis publicaciones» por HTTP: los parámetros de la página llegan a la consulta, y no se pueden pedir dos páginas a
/// la vez (RN-BLG-12). Y eliminar una publicación (D-65).
/// </summary>
public sealed class PublicacionesApiTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _api;

    public PublicacionesApiTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Listar_ConLaPaginaDeUnArtistaYLaDelEstudio_Responde400()
    {
        // Arrange
        using var cliente = await _api.IniciarSesionAsync();

        // Act
        var respuesta = await cliente.GetAsync($"/api/publicaciones?tatuadorId={Guid.NewGuid()}&delEstudio=true");

        // Assert
        Assert.Equal(HttpStatusCode.BadRequest, respuesta.StatusCode);
        var problema = await respuesta.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal(
            "Elegí una sola página: la de un artista o la del estudio.",
            problema.GetProperty("detail").GetString());
    }

    [Fact]
    public async Task Eliminar_Responde204YDespuesLaPublicacionNoExiste()
    {
        // Arrange: un Dueño con sesión, y una publicación de su estudio.
        using var cliente = await _api.IniciarSesionAsync();
        var yo = await cliente.GetFromJsonAsync<JsonElement>("/api/auth/yo");
        var duenio = Panel.DelEstudio(
            _api.BaseDeDatos, yo.GetProperty("estudioId").GetGuid(), UsuarioFalso.Duenio(), _api.Almacenamiento);
        var id = await duenio.PublicarNuevaAsync(new DatosPublicacion("Rosa"));
        var detalle = await cliente.GetFromJsonAsync<JsonElement>($"/api/publicaciones/{id}");

        // Act
        var respuesta = await cliente.PostAsJsonAsync(
            $"/api/publicaciones/{id}/eliminar", new { version = detalle.GetProperty("version").GetString() });

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, respuesta.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync($"/api/publicaciones/{id}")).StatusCode);
    }
}
