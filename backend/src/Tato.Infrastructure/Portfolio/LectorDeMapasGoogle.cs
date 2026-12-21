using Tato.Application.Portfolio;
using Tato.Domain.Portfolio;

namespace Tato.Infrastructure.Portfolio;

/// <summary>
/// Sigue los links cortos de Google Maps hasta el largo y lee el lugar (D-73). El HttpClient no sigue las
/// redirecciones solo: se siguen de a una, y cada salto tiene que ser otro link de Google Maps. Así nadie puede usar
/// un link para que la API le pida algo a otro sitio.
/// </summary>
internal sealed class LectorDeMapasGoogle : ILectorDeMapas
{
    /// <summary>
    /// Un link de «Compartir» da un salto; más de tres ya no es un link normal.
    /// </summary>
    private const int MaxSaltos = 3;

    private readonly HttpClient _http;

    public LectorDeMapasGoogle(HttpClient http)
    {
        _http = http;
    }

    public async Task<UbicacionEnMapa?> LeerAsync(string link, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(link);

        if (!Uri.TryCreate(link.Trim(), UriKind.Absolute, out var url) || !LinkGoogleMaps.EsDeGoogleMaps(url))
            return null;

        var largo = await SeguirAsync(url, cancellationToken);
        var lugar = largo is null ? null : LinkGoogleMaps.LeerLugar(largo);

        // Se guarda el link que pegó la persona: el corto abre la app de Google Maps en el celular.
        return lugar is var (latitud, longitud, zoom) ? UbicacionEnMapa.Crear(link, latitud, longitud, zoom) : null;
    }

    /// <summary>
    /// El link largo al que lleva el corto, o el mismo si ya es largo. Null si no lleva a Google Maps o Google no
    /// respondió a tiempo.
    /// </summary>
    private async Task<Uri?> SeguirAsync(Uri url, CancellationToken cancellationToken)
    {
        for (var saltos = 0; LinkGoogleMaps.EsCorto(url); saltos++)
        {
            if (saltos == MaxSaltos)
                return null;

            Uri? destino;

            try
            {
                using var respuesta = await _http.GetAsync(url, HttpCompletionOption.ResponseHeadersRead, cancellationToken);
                destino = respuesta.Headers.Location;
            }
            catch (Exception ex) when (ex is HttpRequestException
                || (ex is TaskCanceledException && !cancellationToken.IsCancellationRequested))
            {
                // Sin conexión o Google tardó más que OpcionesMapas.SegundosEspera.
                return null;
            }

            if (destino is null)
                return null;

            url = destino.IsAbsoluteUri ? destino : new Uri(url, destino);

            if (!LinkGoogleMaps.EsDeGoogleMaps(url))
                return null;
        }

        return url;
    }
}
