using Tato.Domain.Estudios;

namespace Tato.Application.Estudios;

/// <summary>
/// Lo que la cuenta de un tatuador lee y guarda de los estudios a los que se suma (D-81). Su sesión es la de su propio
/// espacio (D-79): lo de un estudio se toca con <see cref="EnElEstudio"/>, de a un estudio por vez.
/// </summary>
public interface IRepositorioEstudiosDelTatuador
{
    /// <summary>
    /// La invitación con esa huella, de cualquier estudio, solo para leer, o null si no existe.
    /// </summary>
    Task<Invitacion?> LeerInvitacionAsync(string huellaCodigo, CancellationToken cancellationToken);

    Task<Estudio?> ObtenerEstudioAsync(Guid estudioId, CancellationToken cancellationToken);

    /// <summary>
    /// Abre lo de ese estudio, con un contexto que solo lee y guarda en él: nunca en otro (D-42, D-81).
    /// </summary>
    IEstudioAjeno EnElEstudio(Guid estudioId);
}

/// <summary>
/// Un estudio que no es el de la sesión, abierto para sumarse a él o irse (D-81). Todo lo que lee y guarda es de ese
/// estudio.
/// </summary>
public interface IEstudioAjeno : IAsyncDisposable
{
    Task<Invitacion?> ObtenerInvitacionAsync(string huellaCodigo, CancellationToken cancellationToken);

    /// <summary>
    /// El usuario en el estudio, esté hoy o se haya ido, o null si nunca estuvo.
    /// </summary>
    Task<Integrante?> ObtenerIntegranteAsync(Guid usuarioId, CancellationToken cancellationToken);

    void Agregar(Integrante integrante);

    /// <summary>
    /// Guarda en una transacción. Si otro pedido usó la misma invitación antes, lanza la regla RN-BLG-16.
    /// </summary>
    Task GuardarCambiosAsync(CancellationToken cancellationToken);
}
