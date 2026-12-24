namespace Tato.Application.Estudios;

/// <summary>
/// Qué tatuadores están en qué estudios, para los links entre las páginas del sitio (doc 07, 7.4). Portfolio lo pregunta
/// por acá porque no usa las clases de Estudios (D-38). Sirve sin sesión, así que devuelve solo Ids de espacios: qué se
/// muestra de cada uno lo decide su página.
/// </summary>
public interface IVinculosEntreEspacios
{
    /// <summary>
    /// Los espacios propios de los tatuadores que están hoy en ese estudio.
    /// </summary>
    Task<IReadOnlyList<Guid>> TatuadoresDelEstudioAsync(Guid estudioId, CancellationToken cancellationToken);

    /// <summary>
    /// Los estudios en los que está hoy el tatuador de ese espacio.
    /// </summary>
    Task<IReadOnlyList<Guid>> EstudiosDelTatuadorAsync(Guid espacioId, CancellationToken cancellationToken);

    /// <summary>
    /// El espacio propio de cada una de esas cuentas, esté o no en algún estudio.
    /// </summary>
    Task<IReadOnlyList<Guid>> EspaciosPropiosAsync(
        IReadOnlyCollection<Guid> usuarioIds,
        CancellationToken cancellationToken);
}
