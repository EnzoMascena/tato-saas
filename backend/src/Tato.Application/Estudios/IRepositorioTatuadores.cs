using Tato.Domain.Estudios;

namespace Tato.Application.Estudios;

/// <summary>
/// Acceso de escritura a las invitaciones y a los tatuadores del estudio de la sesión (D-78). Para leer sin cambiar
/// nada está <see cref="IConsultasTatuadores"/>.
/// </summary>
public interface IRepositorioTatuadores
{
    Task<Estudio?> ObtenerEstudioAsync(Guid estudioId, CancellationToken cancellationToken);

    Task AgregarAsync(Invitacion invitacion, CancellationToken cancellationToken);

    /// <summary>
    /// El tatuador que está hoy en el estudio de la sesión, listo para cambiar, o null si no está.
    /// </summary>
    Task<Integrante?> ObtenerTatuadorAsync(Guid usuarioId, CancellationToken cancellationToken);

    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}
