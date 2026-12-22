using Microsoft.AspNetCore.Mvc;
using Tato.Application.Estudios;

namespace Tato.Api.Estudios;

/// <summary>
/// Los estudios de un tatuador, desde su cuenta (D-78, RN-BLG-16): la invitación y «Estudios» del panel. Exige sesión.
/// El código de la invitación va en el cuerpo y no en la ruta, para que no quede en ningún registro de direcciones.
/// </summary>
[ApiController]
public sealed class EstudiosDelTatuadorController : ControllerBase
{
    /// <summary>
    /// De qué estudio es la invitación y hasta cuándo sirve, sin usarla. 404 si no existe; 422 si ya se usó, si venció o
    /// si la cuenta es de un estudio (D-79).
    /// </summary>
    [HttpPost("api/invitaciones/ver")]
    [EndpointName("verInvitacion")]
    public Task<InvitacionParaAceptar> Ver(
        SolicitudInvitacion solicitud,
        [FromServices] EstudiosDelTatuador estudios,
        CancellationToken cancellationToken) =>
        estudios.VerInvitacionAsync(solicitud.Codigo, cancellationToken);

    /// <summary>
    /// Se suma al estudio como tatuador. 422 si no se puede, con el motivo (RN-BLG-16).
    /// </summary>
    [HttpPost("api/invitaciones/aceptar")]
    [EndpointName("aceptarInvitacion")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Aceptar(
        SolicitudInvitacion solicitud,
        [FromServices] EstudiosDelTatuador estudios,
        CancellationToken cancellationToken)
    {
        await estudios.AceptarAsync(solicitud.Codigo, cancellationToken);
        return NoContent();
    }

    /// <summary>
    /// Los estudios en los que está hoy el tatuador de la sesión. 403 si la cuenta es de un estudio.
    /// </summary>
    [HttpGet("api/estudios")]
    [EndpointName("listarMisEstudios")]
    public Task<IReadOnlyList<EstudioDelTatuador>> Listar(
        [FromServices] EstudiosDelTatuador estudios,
        CancellationToken cancellationToken) =>
        estudios.ListarAsync(cancellationToken);

    /// <summary>
    /// Se va del estudio. No se borra: queda cuándo se fue (D-78). 404 si no está en ese estudio.
    /// </summary>
    [HttpPost("api/estudios/{estudioId:guid}/irme")]
    [EndpointName("irmeDelEstudio")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Irme(
        Guid estudioId,
        [FromServices] EstudiosDelTatuador estudios,
        CancellationToken cancellationToken)
    {
        await estudios.IrseAsync(estudioId, cancellationToken);
        return NoContent();
    }
}

/// <summary>
/// El código del link de invitación.
/// </summary>
public sealed record SolicitudInvitacion(string Codigo);
