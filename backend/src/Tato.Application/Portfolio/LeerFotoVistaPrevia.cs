namespace Tato.Application.Portfolio;

/// <summary>
/// Caso de uso: la foto de una vista previa, en JPEG (D-68). WhatsApp no muestra WebP, así que se convierte la versión
/// de galería en el momento: solo la piden los robots de las vistas previas, y después la guardan el navegador y
/// Cloudflare. Sale solo lo que se puede mostrar en el sitio, igual que en <see cref="LeerFotoDelSitio"/>.
/// </summary>
public sealed class LeerFotoVistaPrevia
{
    private readonly LeerFotoDelSitio _leerFoto;
    private readonly IProcesadorFotos _procesador;

    public LeerFotoVistaPrevia(LeerFotoDelSitio leerFoto, IProcesadorFotos procesador)
    {
        _leerFoto = leerFoto;
        _procesador = procesador;
    }

    /// <summary>
    /// El JPEG, o null si la foto no existe o no se puede mostrar.
    /// </summary>
    public async Task<byte[]?> EjecutarAsync(Guid fotoId, CancellationToken cancellationToken = default)
    {
        await using var galeria = await _leerFoto.EjecutarAsync(fotoId, TamanioFoto.Galeria, cancellationToken);

        return galeria is null ? null : await _procesador.AJpegAsync(galeria, cancellationToken);
    }
}
