using System.Net;
using NetVips;
using Tato.Application.Portfolio;
using Tato.Domain.Portfolio;
using Tato.IntegrationTests.Portfolio;

namespace Tato.IntegrationTests.Api;

/// <summary>
/// Las vistas previas por HTTP (doc 07, 7.5): el HTML con Open Graph que leen WhatsApp, Instagram y Facebook, y la
/// foto en JPEG (D-67, D-68). Sin sesión, y solo de lo que se ve en el sitio.
/// </summary>
public sealed class VistaPreviaApiTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _api;

    public VistaPreviaApiTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Pagina_TraeSuNombreSuBioYSuFotoConDireccionesAbsolutas()
    {
        // Arrange: una página visible, con bio y foto o logo.
        var duenio = await PanelAsync();
        var (id, direccion) = await duenio.CrearPaginaVisibleAsync(delEstudio: true, NombreUnico("Alkimya"));
        var pagina = await duenio.ObtenerPaginaAsync(id);
        var version = await duenio.EditarPaginaAsync(
            id, new DatosPagina(pagina.Nombre, Bio: "Blackwork en La Plata"), pagina.Version);
        var foto = (await duenio.SubirFotoPaginaAsync(id, LugarFotoPagina.Encabezado, version)).Foto.Id;
        using var cliente = _api.CrearCliente();

        // Act
        var respuesta = await cliente.GetAsync($"/api/publico/vista-previa/{direccion}");
        var html = await respuesta.Content.ReadAsStringAsync();

        // Assert
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("text/html", respuesta.Content.Headers.ContentType?.MediaType);
        Assert.Contains($"<meta property=\"og:title\" content=\"{pagina.Nombre}\">", html, StringComparison.Ordinal);
        Assert.Contains("<meta property=\"og:description\" content=\"Blackwork en La Plata\">", html, StringComparison.Ordinal);
        Assert.Contains($"<meta property=\"og:url\" content=\"https://localhost/{direccion}\">", html, StringComparison.Ordinal);
        Assert.Contains(
            $"<meta property=\"og:image\" content=\"https://localhost/api/publico/fotos/{foto}/vista-previa.jpg\">",
            html,
            StringComparison.Ordinal);
        Assert.Contains("<meta property=\"og:type\" content=\"website\">", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Publicacion_TraeSuTituloElComienzoDelTextoYLaPortada()
    {
        // Arrange
        var duenio = await PanelAsync();
        var (_, direccion) = await duenio.CrearPaginaVisibleAsync(delEstudio: true, NombreUnico("Alkimya"));
        var nombre = (await duenio.MisPaginasAsync()).Single().Nombre;
        var id = await duenio.PublicarNuevaAsync(
            new DatosPublicacion("Espiral", Descripcion: $"Dos sesiones.\n\n{new string('x', 300)}"), fotos: 2);
        var portada = (await duenio.ObtenerAsync(id)).Fotos[0].Id;
        using var cliente = _api.CrearCliente();

        // Act
        var html = await cliente.GetStringAsync($"/api/publico/vista-previa/{direccion}/publicaciones/{id}");

        // Assert: el texto, en una línea y recortado; la foto, la portada.
        Assert.Contains($"<meta property=\"og:title\" content=\"Espiral · {nombre}\">", html, StringComparison.Ordinal);
        Assert.Contains("<meta property=\"og:description\" content=\"Dos sesiones.…\">", html, StringComparison.Ordinal);
        Assert.Contains($"/api/publico/fotos/{portada}/vista-previa.jpg", html, StringComparison.Ordinal);
        Assert.Contains("<meta property=\"og:type\" content=\"article\">", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task LosTextos_SalenSinLasMarcasDeNegritaYCursiva()
    {
        // Arrange: D-72, la vista previa no tiene formato.
        var duenio = await PanelAsync();
        var (id, direccion) = await duenio.CrearPaginaVisibleAsync(delEstudio: true, NombreUnico("Alkimya"));
        var pagina = await duenio.ObtenerPaginaAsync(id);
        await duenio.EditarPaginaAsync(id, new DatosPagina(pagina.Nombre, Bio: "*Blackwork* en _La Plata_"), pagina.Version);
        var publicacion = await duenio.PublicarNuevaAsync(
            new DatosPublicacion("Espiral", Descripcion: "*Dos sesiones*, con @juan_perez_tattoo"));
        using var cliente = _api.CrearCliente();

        // Act
        var dePagina = await cliente.GetStringAsync($"/api/publico/vista-previa/{direccion}");
        var dePublicacion = await cliente.GetStringAsync($"/api/publico/vista-previa/{direccion}/publicaciones/{publicacion}");

        // Assert
        Assert.Contains("<meta property=\"og:description\" content=\"Blackwork en La Plata\">", dePagina, StringComparison.Ordinal);
        Assert.Contains(
            "<meta property=\"og:description\" content=\"Dos sesiones, con @juan_perez_tattoo\">",
            dePublicacion,
            StringComparison.Ordinal);
    }

    [Fact]
    public async Task LosTextos_SeEscapan()
    {
        // Arrange: el nombre y la bio los escribe cada estudio.
        var duenio = await PanelAsync();
        var (id, direccion) = await duenio.CrearPaginaVisibleAsync(delEstudio: true, NombreUnico("Alkimya"));
        var pagina = await duenio.ObtenerPaginaAsync(id);
        await duenio.EditarPaginaAsync(
            id, new DatosPagina(pagina.Nombre, Bio: "\"><script>alert(1)</script>"), pagina.Version);
        using var cliente = _api.CrearCliente();

        // Act
        var html = await cliente.GetStringAsync($"/api/publico/vista-previa/{direccion}");

        // Assert
        Assert.DoesNotContain("<script>", html, StringComparison.Ordinal);
        Assert.Contains("content=\"&quot;&gt;&lt;script&gt;alert(1)&lt;/script&gt;\"", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task SinFoto_LaTarjetaSaleSinImagen()
    {
        // Arrange
        var duenio = await PanelAsync();
        var (_, direccion) = await duenio.CrearPaginaVisibleAsync(delEstudio: true, NombreUnico("Alkimya"));
        using var cliente = _api.CrearCliente();

        // Act
        var html = await cliente.GetStringAsync($"/api/publico/vista-previa/{direccion}");

        // Assert
        Assert.DoesNotContain("og:image", html, StringComparison.Ordinal);
    }

    [Fact]
    public async Task UnaPaginaOcultaOUnaPublicacionQueNoSeVe_Responden404()
    {
        // Arrange: una página oculta, y en una visible, una publicación oculta y la de otra página.
        var duenio = await PanelAsync();
        var (oculta, direccionOculta) = await duenio.CrearPaginaVisibleAsync(delEstudio: true, NombreUnico("Alkimya"));
        await duenio.OcultarPaginaAsync(oculta, (await duenio.ObtenerPaginaAsync(oculta)).Version);

        var otro = await PanelAsync();
        var (_, direccion) = await otro.CrearPaginaVisibleAsync(delEstudio: true, NombreUnico("Ink"));
        var publicacionOculta = await otro.PublicarNuevaAsync(new DatosPublicacion("Oculta"));
        await otro.OcultarAsync(publicacionOculta, (await otro.ObtenerAsync(publicacionOculta)).Version);
        var deOtraPagina = await duenio.PublicarNuevaAsync(new DatosPublicacion("De otro estudio"));
        using var cliente = _api.CrearCliente();

        // Act & Assert (RN-BLG-01, RN-BLG-12)
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync($"/api/publico/vista-previa/{direccionOculta}")).StatusCode);
        Assert.Equal(
            HttpStatusCode.NotFound,
            (await cliente.GetAsync($"/api/publico/vista-previa/{direccion}/publicaciones/{publicacionOculta}")).StatusCode);
        Assert.Equal(
            HttpStatusCode.NotFound,
            (await cliente.GetAsync($"/api/publico/vista-previa/{direccion}/publicaciones/{deOtraPagina}")).StatusCode);
    }

    [Fact]
    public async Task ConOtroDominio_LasDireccionesSonDeEseDominioAunqueEsteEnLaCache()
    {
        // Arrange: la misma página, pedida por localhost y por el túnel. El servidor de los tests atiende por HTTPS.
        var duenio = await PanelAsync();
        var (_, direccion) = await duenio.CrearPaginaVisibleAsync(delEstudio: true, NombreUnico("Alkimya"));
        using var cliente = _api.CrearCliente();
        var ruta = $"/api/publico/vista-previa/{direccion}";

        // Act
        var local = await cliente.GetStringAsync(ruta);
        using var pedido = new HttpRequestMessage(HttpMethod.Get, ruta);
        pedido.Headers.Host = "prueba.trycloudflare.com";
        var tunel = await (await cliente.SendAsync(pedido)).Content.ReadAsStringAsync();

        // Assert: la caché guarda una respuesta por dominio.
        Assert.Contains($"content=\"https://localhost/{direccion}\"", local, StringComparison.Ordinal);
        Assert.Contains($"content=\"https://prueba.trycloudflare.com/{direccion}\"", tunel, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Foto_DeUnaPublicada_RespondeJpegConCacheDeUnaHora()
    {
        // Arrange: el panel de los tests guarda bytes de mentira; acá va un WebP de verdad, para convertirlo.
        var duenio = await PanelAsync();
        await duenio.CrearPaginaVisibleAsync(delEstudio: true, NombreUnico("Alkimya"));
        var id = await duenio.PublicarNuevaAsync(new DatosPublicacion("Espiral"));
        var foto = (await duenio.ObtenerAsync(id)).Fotos[0].Id;
        var galeria = duenio.Almacenamiento.DeLaFoto(foto).Single(clave => clave.Contains("galeria", StringComparison.OrdinalIgnoreCase));
        using (var gris = Image.Black(60, 80) + 128)
            _api.Almacenamiento.Archivos[galeria] = gris.WebpsaveBuffer();
        using var cliente = _api.CrearCliente();

        // Act
        var respuesta = await cliente.GetAsync($"/api/publico/fotos/{foto}/vista-previa.jpg");

        // Assert (D-68)
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
        Assert.Equal("image/jpeg", respuesta.Content.Headers.ContentType?.MediaType);
        Assert.Equal("public, max-age=3600", respuesta.Headers.CacheControl?.ToString());
        Assert.Equal([0xFF, 0xD8, 0xFF], (await respuesta.Content.ReadAsByteArrayAsync())[..3]);
    }

    [Fact]
    public async Task Foto_DeUnaOculta_Responde404()
    {
        // Arrange
        var duenio = await PanelAsync();
        await duenio.CrearPaginaVisibleAsync(delEstudio: true, NombreUnico("Alkimya"));
        var id = await duenio.PublicarNuevaAsync(new DatosPublicacion("Oculta"));
        await duenio.OcultarAsync(id, (await duenio.ObtenerAsync(id)).Version);
        var foto = (await duenio.ObtenerAsync(id)).Fotos[0].Id;
        using var cliente = _api.CrearCliente();

        // Act & Assert
        Assert.Equal(HttpStatusCode.NotFound, (await cliente.GetAsync($"/api/publico/fotos/{foto}/vista-previa.jpg")).StatusCode);
    }

    private Task<Panel> PanelAsync() =>
        Panel.CrearAsync(_api.BaseDeDatos, UsuarioFalso.Duenio(), almacenamiento: _api.Almacenamiento);

    private static string NombreUnico(string nombre) => $"{nombre} {Guid.NewGuid():N}";
}
