using System.ComponentModel.DataAnnotations;
using System.Globalization;
using System.Xml.Linq;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Tato.Application.Comun;
using Tato.Application.Portfolio;
using Tato.Domain.Portfolio;

namespace Tato.Api.Portfolio;

/// <summary>
/// Lo que lee el sitio público (doc 07, 7): sin sesión y de solo lectura. Solo sale lo visible y lo Publicado, y lo
/// demás responde 404, igual que lo que no existe.
/// <para>
/// Las páginas y las publicaciones se guardan en la caché de salida del servidor, que se vacía entera con cualquier
/// cambio desde el panel (<see cref="InvalidarCacheSitio"/>, D-57).
/// </para>
/// </summary>
[ApiController]
[AllowAnonymous]
[Route("api/publico")]
public sealed class SitioController : ControllerBase
{
    /// <summary>
    /// La política de la caché de salida de estos endpoints. Se arma en PortfolioExtensions.
    /// </summary>
    public const string PoliticaCache = "Sitio";

    /// <summary>
    /// La etiqueta con la que se guarda en la caché todo lo del sitio, para vaciarlo de una vez.
    /// </summary>
    public const string EtiquetaCache = "sitio";

    /// <summary>
    /// La política del límite de visitas por IP. Se arma en PortfolioExtensions.
    /// </summary>
    public const string PoliticaVisitas = "visitas";

    /// <summary>
    /// Donde Cloudflare dice el país de la IP. Sin Cloudflare no viene, y el país queda sin saber.
    /// </summary>
    private const string EncabezadoPais = "CF-IPCountry";

    private const string TipoWebp = "image/webp";

    private readonly OpcionesSitio _opciones;

    public SitioController(IOptions<OpcionesSitio> opciones)
    {
        _opciones = opciones.Value;
    }

    /// <summary>
    /// Una página visible por su dirección: el encabezado, el «Sobre» y las páginas relacionadas.
    /// </summary>
    [HttpGet("paginas/{direccion}")]
    [EndpointName("obtenerPaginaDelSitio")]
    [OutputCache(PolicyName = PoliticaCache)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<PaginaDelSitio>> ObtenerPagina(
        string direccion,
        [FromServices] IConsultasDelSitio consultas,
        CancellationToken cancellationToken)
    {
        if (DireccionValida(direccion) is not { } valida)
            return NotFound();

        var pagina = await consultas.ObtenerPaginaAsync(valida, cancellationToken);

        return pagina is null ? NotFound() : ConCache(pagina);
    }

    /// <summary>
    /// Las publicaciones de la página, de un tipo, para la grilla de Trabajos o la lista del Blog y su «Ver más».
    /// Primero las fijadas y después de la más nueva a la más vieja (RN-BLG-13).
    /// </summary>
    [HttpGet("paginas/{direccion}/publicaciones")]
    [EndpointName("listarPublicacionesDelSitio")]
    [OutputCache(PolicyName = PoliticaCache)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<Pagina<PublicacionDelSitio>>> ListarPublicaciones(
        string direccion,
        [FromServices] IConsultasDelSitio consultas,
        [FromQuery] TipoPublicacion tipo = TipoPublicacion.Trabajo,
        [FromQuery] int pagina = 1,
        [FromQuery] int tamanio = Paginacion.TamanioPorDefecto,
        CancellationToken cancellationToken = default)
    {
        if (DireccionValida(direccion) is not { } valida)
            return NotFound();

        var filtro = new FiltroPublicacionesDelSitio(tipo, new Paginacion(pagina, tamanio), _opciones.LargoExtracto);
        var lista = await consultas.ListarPublicacionesAsync(valida, filtro, cancellationToken);

        return lista is null ? NotFound() : ConCache(lista);
    }

    /// <summary>
    /// El detalle de una publicación de la página. 404 si es de otra página o no se ve.
    /// </summary>
    [HttpGet("paginas/{direccion}/publicaciones/{id:guid}")]
    [EndpointName("obtenerPublicacionDelSitio")]
    [OutputCache(PolicyName = PoliticaCache)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<ActionResult<PublicacionDelSitioDetalle>> ObtenerPublicacion(
        string direccion,
        Guid id,
        [FromServices] IConsultasDelSitio consultas,
        CancellationToken cancellationToken)
    {
        if (DireccionValida(direccion) is not { } valida)
            return NotFound();

        var publicacion = await consultas.ObtenerPublicacionAsync(valida, id, cancellationToken);

        return publicacion is null ? NotFound() : ConCache(publicacion);
    }

    /// <summary>
    /// Anota una visita a la página (D-77). El sitio la manda una vez por navegador cada 24 horas.
    /// </summary>
    [HttpPost("paginas/{direccion}/visitas")]
    [EndpointName("registrarVisitaDePagina")]
    [IgnoreAntiforgeryToken] // No usa la sesión: no hay nada que falsificar en nombre de otro.
    [ConservaCacheSitio]
    [EnableRateLimiting(PoliticaVisitas)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<IActionResult> RegistrarVisitaDePagina(
        string direccion,
        SolicitudVisita solicitud,
        [FromServices] RegistrarVisita registrar,
        CancellationToken cancellationToken) =>
        RegistrarAsync(direccion, publicacionId: null, solicitud, registrar, cancellationToken);

    /// <summary>
    /// Anota una visita a una publicación, y le suma uno al número del ojito (D-74, RN-BLG-14).
    /// </summary>
    [HttpPost("paginas/{direccion}/publicaciones/{id:guid}/visitas")]
    [EndpointName("registrarVisitaDePublicacion")]
    [IgnoreAntiforgeryToken]
    [ConservaCacheSitio]
    [EnableRateLimiting(PoliticaVisitas)]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public Task<IActionResult> RegistrarVisitaDePublicacion(
        string direccion,
        Guid id,
        SolicitudVisita solicitud,
        [FromServices] RegistrarVisita registrar,
        CancellationToken cancellationToken) =>
        RegistrarAsync(direccion, id, solicitud, registrar, cancellationToken);

    /// <summary>
    /// Una versión de una foto: miniatura, galeria o detalle. Lleva «.webp» en la ruta porque Cloudflare cachea por
    /// extensión. No pasa por la caché de salida: los archivos ya los guardan Cloudflare y el navegador.
    /// </summary>
    [HttpGet("fotos/{fotoId:guid}/{tamanio}.webp")]
    [EndpointName("leerFotoDelSitio")]
    [ProducesResponseType(typeof(Stream), StatusCodes.Status200OK, TipoWebp)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound, "application/problem+json")]
    public async Task<IActionResult> LeerFoto(
        Guid fotoId,
        TamanioFoto tamanio,
        [FromServices] LeerFotoDelSitio leerFoto,
        CancellationToken cancellationToken)
    {
        if (!Enum.IsDefined(tamanio))
            return NotFound();

        var contenido = await leerFoto.EjecutarAsync(fotoId, tamanio, cancellationToken);

        if (contenido is null)
            return NotFound();

        // La foto no cambia nunca, pero se puede ocultar: el caché la guarda solo un rato (D-57).
        Response.Headers.CacheControl = $"public, max-age={_opciones.SegundosCacheFotos}";

        return File(contenido, TipoWebp);
    }

    /// <summary>
    /// La vista previa de una página: el HTML que leen WhatsApp, Instagram y Facebook, que no ejecutan JavaScript
    /// (doc 07, 7.5). Caddy les manda acá las rutas del sitio cuando las pide uno de esos robots (D-67); el front no la
    /// usa, así que no va al OpenAPI. Las pestañas Blog y «Sobre» comparten la de la página.
    /// </summary>
    [HttpGet("vista-previa/{direccion}")]
    [EndpointName("vistaPreviaDePagina")]
    [ApiExplorerSettings(IgnoreApi = true)]
    [OutputCache(PolicyName = PoliticaCache)]
    public async Task<IActionResult> VistaPreviaDePagina(
        string direccion,
        [FromServices] IConsultasDelSitio consultas,
        CancellationToken cancellationToken)
    {
        if (DireccionValida(direccion) is not { } valida)
            return NotFound();

        var pagina = await consultas.ObtenerPaginaAsync(valida, cancellationToken);

        if (pagina is null)
            return NotFound();

        return Html(new VistaPrevia(
            pagina.Nombre,
            SinMarcas(pagina.Bio) ?? $"Los trabajos de {pagina.Nombre}.",
            $"{Base}/{pagina.Direccion}",
            UrlFoto(pagina.Foto),
            EsPublicacion: false));
    }

    /// <summary>
    /// La vista previa de una publicación: su título con el nombre de la página, el comienzo del texto y la portada.
    /// </summary>
    [HttpGet("vista-previa/{direccion}/publicaciones/{id:guid}")]
    [EndpointName("vistaPreviaDePublicacion")]
    [ApiExplorerSettings(IgnoreApi = true)]
    [OutputCache(PolicyName = PoliticaCache)]
    public async Task<IActionResult> VistaPreviaDePublicacion(
        string direccion,
        Guid id,
        [FromServices] IConsultasDelSitio consultas,
        CancellationToken cancellationToken)
    {
        if (DireccionValida(direccion) is not { } valida)
            return NotFound();

        var pagina = await consultas.ObtenerPaginaAsync(valida, cancellationToken);
        var publicacion = pagina is null
            ? null
            : await consultas.ObtenerPublicacionAsync(valida, id, cancellationToken);

        if (pagina is null || publicacion is null)
            return NotFound();

        return Html(new VistaPrevia(
            $"{publicacion.Titulo} · {pagina.Nombre}",
            Recortar(SinMarcas(publicacion.Descripcion)) ?? SinMarcas(pagina.Bio) ?? $"Un trabajo de {pagina.Nombre}.",
            $"{Base}/{pagina.Direccion}/publicaciones/{publicacion.Id}",
            UrlFoto(publicacion.Fotos.FirstOrDefault()),
            EsPublicacion: true));
    }

    /// <summary>
    /// La foto de una vista previa, en JPEG (D-68). Lleva «.jpg» en la ruta porque Cloudflare cachea por extensión.
    /// </summary>
    [HttpGet("fotos/{fotoId:guid}/vista-previa.jpg")]
    [EndpointName("leerFotoVistaPrevia")]
    [ApiExplorerSettings(IgnoreApi = true)]
    public async Task<IActionResult> LeerFotoVistaPrevia(
        Guid fotoId,
        [FromServices] LeerFotoVistaPrevia leerFoto,
        CancellationToken cancellationToken)
    {
        var jpeg = await leerFoto.EjecutarAsync(fotoId, cancellationToken);

        if (jpeg is null)
            return NotFound();

        Response.Headers.CacheControl = $"public, max-age={_opciones.SegundosCacheFotos}";

        return File(jpeg, "image/jpeg");
    }

    /// <summary>
    /// El sitemap, para que los buscadores encuentren todas las páginas y publicaciones que se ven. Caddy lo sirve en
    /// /sitemap.xml, y robots.txt lo anuncia (doc 07, 7.5). El front no lo usa, así que no va al OpenAPI.
    /// </summary>
    [HttpGet("sitemap.xml")]
    [EndpointName("sitemap")]
    [ApiExplorerSettings(IgnoreApi = true)]
    [OutputCache(PolicyName = PoliticaCache)]
    public async Task<IActionResult> Sitemap(
        [FromServices] IConsultasDelSitio consultas,
        CancellationToken cancellationToken)
    {
        var entradas = await consultas.ListarParaSitemapAsync(cancellationToken);

        XNamespace ns = "http://www.sitemaps.org/schemas/sitemap/0.9";
        var urlset = new XElement(
            ns + "urlset",
            entradas.Select(e => new XElement(
                ns + "url",
                new XElement(ns + "loc", $"{Base}/{e.Ruta}"),
                new XElement(ns + "lastmod", e.ActualizadaEn.UtcDateTime.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture)))));

        return Content(
            $"<?xml version=\"1.0\" encoding=\"UTF-8\"?>\n{ConCache(urlset)}", "application/xml; charset=utf-8");
    }

    /// <summary>
    /// El dominio con el que llegó el pedido: así las direcciones de la tarjeta andan igual por localhost, por el túnel
    /// y con el dominio real. AllowedHosts limita qué dominios se aceptan, y la caché guarda una respuesta por dominio.
    /// </summary>
    private string Base => $"{Request.Scheme}://{Request.Host.ToUriComponent()}";

    private string? UrlFoto(FotoConMedidas? foto) =>
        foto is null ? null : $"{Base}/api/publico/fotos/{foto.Id}/vista-previa.jpg";

    private async Task<IActionResult> RegistrarAsync(
        string direccion,
        Guid? publicacionId,
        SolicitudVisita solicitud,
        RegistrarVisita registrar,
        CancellationToken cancellationToken)
    {
        var datos = new DatosVisita(
            Request.Headers.UserAgent, solicitud.Referente, solicitud.Marca, Request.Headers[EncabezadoPais], Request.Host.Host);

        return DireccionValida(direccion) is { } valida
            && await registrar.EjecutarAsync(valida, publicacionId, datos, cancellationToken)
                ? NoContent()
                : NotFound();
    }

    private ContentResult Html(VistaPrevia vista) =>
        Content(HtmlVistaPrevia.Armar(ConCache(vista)), "text/html; charset=utf-8");

    /// <summary>
    /// La vista previa no tiene formato: muestra el texto sin las marcas de la negrita y la cursiva (D-72).
    /// </summary>
    private static string? SinMarcas(string? texto) => texto is null ? null : FormatoTexto.SinMarcas(texto);

    /// <summary>
    /// El comienzo del texto, en una sola línea y cortado en una palabra, como el extracto del Blog.
    /// </summary>
    private string? Recortar(string? texto)
    {
        if (string.IsNullOrWhiteSpace(texto))
            return null;

        var linea = string.Join(' ', texto.Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));

        if (linea.Length <= _opciones.LargoExtracto)
            return linea;

        var corte = linea.LastIndexOf(' ', _opciones.LargoExtracto);
        return $"{linea[..(corte > 0 ? corte : _opciones.LargoExtracto)]}…";
    }

    /// <summary>
    /// Una dirección mal formada o reservada no es ninguna página: 404, igual que una que no existe.
    /// </summary>
    private static DireccionPublica? DireccionValida(string direccion)
    {
        try
        {
            return DireccionPublica.Crear(direccion);
        }
        catch (ArgumentException)
        {
            return null;
        }
    }

    /// <summary>
    /// Lo deja guardar al navegador un rato (D-57). Cloudflare no cachea JSON por defecto.
    /// </summary>
    private T ConCache<T>(T valor)
    {
        Response.Headers.CacheControl = $"public, max-age={_opciones.SegundosCacheDatos}";
        return valor;
    }
}

/// <summary>
/// Lo que el navegador sabe de cómo se llegó al sitio, para anotar una visita (D-77).
/// </summary>
/// <param name="Referente">El sitio desde el que se abrió el link (document.referrer), o null.</param>
/// <param name="Marca">La marca del link, por ejemplo «wsp» en ?de=wsp, o null.</param>
public sealed record SolicitudVisita(
    [MaxLength(2048)] string? Referente,
    [MaxLength(50)] string? Marca);
