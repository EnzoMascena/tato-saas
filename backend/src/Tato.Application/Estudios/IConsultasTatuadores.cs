namespace Tato.Application.Estudios;

/// <summary>
/// Lecturas de los tatuadores de un estudio (D-78).
/// </summary>
public interface IConsultasTatuadores
{
    /// <summary>
    /// Los tatuadores que están hoy en el estudio de la sesión, por nombre. No trae a los que se fueron.
    /// </summary>
    Task<IReadOnlyList<TatuadorDelEstudio>> ListarAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Los estudios en los que está hoy ese tatuador, por nombre. No trae los que dejó.
    /// </summary>
    Task<IReadOnlyList<EstudioDelTatuador>> ListarEstudiosAsync(Guid usuarioId, CancellationToken cancellationToken);
}

/// <summary>
/// Un tatuador que se sumó al estudio, con el nombre de su cuenta.
/// </summary>
public sealed record TatuadorDelEstudio(Guid UsuarioId, string Nombre, DateTimeOffset SeSumoEn);

/// <summary>
/// Un estudio al que se sumó el tatuador.
/// </summary>
public sealed record EstudioDelTatuador(Guid EstudioId, string Nombre, DateTimeOffset SeSumoEn);
