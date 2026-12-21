using Tato.Domain.Portfolio;

namespace Tato.Application.Portfolio;

/// <summary>
/// El lugar de una página en Google Maps, como lo usa el sitio (D-73): el punto y el zoom para el mapa chico, y el
/// link para el botón «Abrir en Google Maps».
/// </summary>
public sealed record MapaDelSitio(string Link, decimal Latitud, decimal Longitud, int Zoom)
{
    public static MapaDelSitio? De(UbicacionEnMapa? mapa) =>
        mapa is null ? null : new(mapa.Link, mapa.Latitud, mapa.Longitud, mapa.Zoom);
}
