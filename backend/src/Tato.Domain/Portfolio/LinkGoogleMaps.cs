using System.Globalization;
using System.Text.RegularExpressions;

namespace Tato.Domain.Portfolio;

/// <summary>
/// Los links de Google Maps (D-73, RN-BLG-19). Los cortos, los que da «Compartir» en el celular
/// (https://maps.app.goo.gl/…), no traen el lugar: hay que seguirlos hasta el largo, y eso lo hace la infraestructura.
/// Los largos (https://www.google.com/maps/…) lo traen en la dirección, de varias formas.
/// </summary>
public static partial class LinkGoogleMaps
{
    /// <summary>
    /// Si es un link de Google Maps por HTTPS, corto o largo. El sitio lo muestra en el botón «Abrir en Google Maps»,
    /// así que no puede ser de otro lado.
    /// </summary>
    public static bool EsDeGoogleMaps(Uri url)
    {
        ArgumentNullException.ThrowIfNull(url);

        return url.IsAbsoluteUri && url.Scheme == Uri.UriSchemeHttps && (EsCorto(url) || EsLargo(url));
    }

    /// <summary>
    /// Un link corto, que redirige al largo.
    /// </summary>
    public static bool EsCorto(Uri url)
    {
        ArgumentNullException.ThrowIfNull(url);

        return url.Host == "maps.app.goo.gl"
            || (url.Host == "goo.gl" && url.AbsolutePath.StartsWith("/maps/", StringComparison.Ordinal));
    }

    /// <summary>
    /// Un link largo: un dominio de Google, como google.com o google.com.ar, y la parte de Maps.
    /// </summary>
    public static bool EsLargo(Uri url)
    {
        ArgumentNullException.ThrowIfNull(url);

        var match = DominioGoogle().Match(url.Host);

        return match.Success
            && (match.Groups["maps"].Success || url.AbsolutePath.StartsWith("/maps", StringComparison.Ordinal));
    }

    /// <summary>
    /// El lugar que señala un link largo: el pin del lugar si lo tiene (!3d…!4d…), si no el punto de la búsqueda o de
    /// la vista (/search/…, /@…, ?q=…), y el zoom de la vista si lo trae. Null si no trae un punto válido.
    /// </summary>
    public static (decimal Latitud, decimal Longitud, int? Zoom)? LeerLugar(Uri url)
    {
        ArgumentNullException.ThrowIfNull(url);

        // Las comas y los espacios pueden venir escritos como %2C y %20.
        var texto = Uri.UnescapeDataString(url.ToString());
        var punto = Pin().Match(texto);

        if (!punto.Success)
            punto = Par().Match(texto);

        if (!punto.Success
            || !decimal.TryParse(punto.Groups["lat"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var latitud)
            || !decimal.TryParse(punto.Groups["lng"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var longitud)
            || latitud is < -90 or > 90
            || longitud is < -180 or > 180)
            return null;

        var vista = Vista().Match(texto);
        int? zoom = vista.Success
            && double.TryParse(vista.Groups["zoom"].Value, NumberStyles.Float, CultureInfo.InvariantCulture, out var z)
            ? Math.Clamp((int)Math.Round(z), 1, 21)
            : null;

        return (latitud, longitud, zoom);
    }

    [GeneratedRegex(@"^(?:www\.|(?<maps>maps)\.)?google\.[a-z]{2,3}(?:\.[a-z]{2})?$")]
    private static partial Regex DominioGoogle();

    [GeneratedRegex(@"!3d(?<lat>-?\d+(?:\.\d+)?)!4d(?<lng>-?\d+(?:\.\d+)?)")]
    private static partial Regex Pin();

    [GeneratedRegex(@"(?:/@|/search/|/place/|[?&](?:q|query|ll|center)=)(?<lat>-?\d{1,2}(?:\.\d+)?),[\s+]*(?<lng>-?\d{1,3}(?:\.\d+)?)")]
    private static partial Regex Par();

    [GeneratedRegex(@"/@-?\d+(?:\.\d+)?,-?\d+(?:\.\d+)?,(?<zoom>\d+(?:\.\d+)?)z")]
    private static partial Regex Vista();
}
