using System.Text;
using System.Text.Encodings.Web;
using System.Text.Unicode;

namespace Tato.Api.Portfolio;

/// <summary>
/// Lo que muestra la tarjeta de un link en WhatsApp, Instagram o Facebook (doc 07, 7.5).
/// </summary>
/// <param name="Url">La dirección de la página o de la publicación, absoluta.</param>
/// <param name="Imagen">La foto, absoluta. Sin foto, la tarjeta sale sin imagen.</param>
/// <param name="EsPublicacion">Una publicación es un artículo; una página, un sitio.</param>
public sealed record VistaPrevia(string Titulo, string Descripcion, string Url, string? Imagen, bool EsPublicacion);

/// <summary>
/// El HTML mínimo de una vista previa: los metadatos Open Graph y un link a la página, por si llega una persona.
/// Todo texto se escapa: el nombre, la bio y los textos los escribe cada estudio.
/// </summary>
internal static class HtmlVistaPrevia
{
    public static string Armar(VistaPrevia vista)
    {
        var html = new StringBuilder();
        html.Append("<!doctype html><html lang=\"es\"><head><meta charset=\"utf-8\">");
        html.Append($"<title>{Escapar(vista.Titulo)}</title>");
        Meta(html, "name", "description", vista.Descripcion);
        html.Append($"<link rel=\"canonical\" href=\"{Escapar(vista.Url)}\">");
        Meta(html, "property", "og:type", vista.EsPublicacion ? "article" : "website");
        Meta(html, "property", "og:locale", "es_AR");
        Meta(html, "property", "og:title", vista.Titulo);
        Meta(html, "property", "og:description", vista.Descripcion);
        Meta(html, "property", "og:url", vista.Url);

        if (vista.Imagen is not null)
        {
            Meta(html, "property", "og:image", vista.Imagen);
            Meta(html, "name", "twitter:card", "summary_large_image");
        }

        html.Append($"</head><body><a href=\"{Escapar(vista.Url)}\">{Escapar(vista.Titulo)}</a></body></html>");
        return html.ToString();
    }

    private static void Meta(StringBuilder html, string atributo, string nombre, string contenido) =>
        html.Append($"<meta {atributo}=\"{nombre}\" content=\"{Escapar(contenido)}\">");

    /// <summary>
    /// Escapa lo que puede romper el HTML (&lt;, &gt;, &amp; y las comillas, así que sirve dentro de un atributo) y deja
    /// las tildes y la ñ como están.
    /// </summary>
    private static readonly HtmlEncoder Codificador = HtmlEncoder.Create(UnicodeRanges.All);

    private static string Escapar(string texto) => Codificador.Encode(texto);
}
