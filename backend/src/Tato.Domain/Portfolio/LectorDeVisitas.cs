using System.Text.RegularExpressions;

namespace Tato.Domain.Portfolio;

/// <summary>
/// Lee de un pedido lo que se guarda de una visita (D-77): si es un robot, desde dónde llegó y de qué país.
/// </summary>
public static partial class LectorDeVisitas
{
    /// <summary>
    /// Los robots que lo dicen, como los de los buscadores y los que arman vistas previas, no cuentan (RN-BLG-14). Sin
    /// User-Agent, tampoco: todos los navegadores lo mandan.
    /// </summary>
    public static bool EsRobot(string? userAgent) => string.IsNullOrWhiteSpace(userAgent) || Robot().IsMatch(userAgent);

    /// <summary>
    /// Desde dónde llegó. Primero la marca del link (?de=ig, ?de=wsp), después el navegador de la app de Instagram, que
    /// se identifica, y por último el sitio anterior.
    /// </summary>
    /// <param name="referente">El sitio desde el que se abrió el link (document.referrer), si el navegador lo dice.</param>
    /// <param name="hostPropio">El del sitio: llegar desde él, o desde el panel, no es llegar desde otra web.</param>
    public static OrigenVisita LeerOrigen(string? userAgent, string? referente, string? marca, string hostPropio)
    {
        switch (marca?.Trim().ToLowerInvariant())
        {
            case "ig" or "instagram":
                return OrigenVisita.Instagram;
            case "wsp" or "whatsapp":
                return OrigenVisita.WhatsApp;
        }

        if (userAgent?.Contains("Instagram", StringComparison.OrdinalIgnoreCase) is true)
            return OrigenVisita.Instagram;

        if (!Uri.TryCreate(referente, UriKind.Absolute, out var anterior) || EsDe(anterior.Host, hostPropio))
            return OrigenVisita.Directo;

        // Android avisa con la app en lugar de un sitio: android-app://com.instagram.android/
        var host = anterior.Host.ToLowerInvariant();

        if (EsDe(host, "instagram.com") || host == "com.instagram.android")
            return OrigenVisita.Instagram;

        if (EsDe(host, "whatsapp.com") || host is "wa.me" or "com.whatsapp" or "com.whatsapp.w4b")
            return OrigenVisita.WhatsApp;

        if (Google().IsMatch(host) || host == "com.google.android.googlequicksearchbox")
            return OrigenVisita.Google;

        return anterior.Scheme == Uri.UriSchemeHttp || anterior.Scheme == Uri.UriSchemeHttps || anterior.Scheme == "android-app"
            ? OrigenVisita.OtraWeb
            : OrigenVisita.Directo;
    }

    /// <summary>
    /// El código de dos letras del país, o null si no se sabe. Cloudflare manda XX si no lo sabe y T1 si es Tor.
    /// </summary>
    public static string? LeerPais(string? codigo)
    {
        var limpio = codigo?.Trim().ToUpperInvariant();

        return limpio is { Length: 2 } && limpio != "XX" && limpio.All(char.IsAsciiLetterUpper) ? limpio : null;
    }

    private static bool EsDe(string host, string dominio) =>
        host.Equals(dominio, StringComparison.OrdinalIgnoreCase)
        || host.EndsWith($".{dominio}", StringComparison.OrdinalIgnoreCase);

    // Cubot es una marca de celulares: su User-Agent termina en «bot» y es una persona.
    [GeneratedRegex(
        @"(?<!cu)bot\b|crawl|spider|slurp|headless|lighthouse|externalhit|googleother|inspectiontool|^whatsapp/",
        RegexOptions.IgnoreCase)]
    private static partial Regex Robot();

    [GeneratedRegex(@"(?:^|\.)google\.[a-z]{2,3}(?:\.[a-z]{2})?$")]
    private static partial Regex Google();
}
