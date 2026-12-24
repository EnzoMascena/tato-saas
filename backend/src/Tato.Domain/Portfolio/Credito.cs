using Tato.Domain.Comun;

namespace Tato.Domain.Portfolio;

/// <summary>
/// Un tatuador que hizo un trabajo publicado en la página de un estudio (RN-BLG-15). Solo se cambia a través de su
/// <see cref="Publicacion"/>. Se mantiene aunque el tatuador deje el estudio (D-78).
/// </summary>
public sealed class Credito : IPerteneceAEstudio
{
    private Credito(Guid publicacionId, Guid usuarioId, Guid estudioId)
    {
        PublicacionId = publicacionId;
        UsuarioId = usuarioId;
        EstudioId = estudioId;
    }

    public Guid PublicacionId { get; }

    /// <summary>
    /// La cuenta del tatuador. Es del módulo Estudios: acá va solo su Id.
    /// </summary>
    public Guid UsuarioId { get; }

    /// <summary>
    /// El estudio que publicó el trabajo (D-42), no el espacio del tatuador. Se copia de la publicación.
    /// </summary>
    public Guid EstudioId { get; }

    internal static Credito Crear(Publicacion publicacion, Guid usuarioId) =>
        new(publicacion.Id, usuarioId, publicacion.EstudioId);
}
