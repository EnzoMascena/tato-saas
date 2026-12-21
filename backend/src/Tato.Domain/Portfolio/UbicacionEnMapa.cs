namespace Tato.Domain.Portfolio;

/// <summary>
/// El lugar de una página en Google Maps (D-73): el link que pegó la persona y el punto que señala, que la API saca
/// del link al guardarlo. El sitio muestra un mapa chico de ese punto, con el botón para abrir el link. Qué tan exacto
/// es lo decide cada uno con el link: un local o una ciudad, y el zoom acompaña.
/// </summary>
public sealed record UbicacionEnMapa
{
    public const int MaxLink = 500;

    /// <summary>
    /// El zoom si el link no trae uno, como el de un punto marcado a mano: se ven las calles de alrededor.
    /// </summary>
    public const int ZoomPorDefecto = 15;

    private UbicacionEnMapa(string link, decimal latitud, decimal longitud, int zoom)
    {
        Link = link;
        Latitud = latitud;
        Longitud = longitud;
        Zoom = zoom;
    }

    public string Link { get; }

    public decimal Latitud { get; }

    public decimal Longitud { get; }

    public int Zoom { get; }

    /// <summary>
    /// El lugar de un link de Google Maps (<see cref="LinkGoogleMaps.EsDeGoogleMaps"/>). Sin zoom, usa el de por
    /// defecto. Los datos que no sirven lanzan ArgumentException.
    /// </summary>
    public static UbicacionEnMapa Crear(string link, decimal latitud, decimal longitud, int? zoom)
    {
        ArgumentNullException.ThrowIfNull(link);

        var limpio = link.Trim();

        if (limpio.Length > MaxLink)
            throw new ArgumentException($"El link del mapa no puede pasar de {MaxLink} caracteres.", nameof(link));

        if (!Uri.TryCreate(limpio, UriKind.Absolute, out var url) || !LinkGoogleMaps.EsDeGoogleMaps(url))
            throw new ArgumentException("El link del mapa tiene que ser de Google Maps.", nameof(link));

        if (latitud is < -90 or > 90)
            throw new ArgumentOutOfRangeException(nameof(latitud), latitud, "La latitud va de -90 a 90.");

        if (longitud is < -180 or > 180)
            throw new ArgumentOutOfRangeException(nameof(longitud), longitud, "La longitud va de -180 a 180.");

        var zoomFinal = zoom ?? ZoomPorDefecto;

        if (zoomFinal is < 1 or > 21)
            throw new ArgumentOutOfRangeException(nameof(zoom), zoom, "El zoom va de 1 a 21.");

        return new UbicacionEnMapa(limpio, latitud, longitud, zoomFinal);
    }
}
