using Microsoft.AspNetCore.Mvc;
using Tato.Application.Estudios;

namespace Tato.Api.Estudios;

/// <summary>
/// «Tatuadores del estudio» en el panel, para un Dueño (doc 07, 8; D-78). Exige sesión, y todo es del estudio de la
/// sesión (D-42).
/// </summary>
[ApiController]
[Route("api/tatuadores")]
public sealed class TatuadoresController : ControllerBase
{
    /// <summary>
    /// Los tatuadores que están hoy en el estudio. 403 si no es un Dueño.
    /// </summary>
    [HttpGet]
    [EndpointName("listarTatuadores")]
    public Task<IReadOnlyList<TatuadorDelEstudio>> Listar(
        [FromServices] TatuadoresDelEstudio tatuadores,
        CancellationToken cancellationToken) =>
        tatuadores.ListarAsync(cancellationToken);

    /// <summary>
    /// Genera el link de invitación (RN-BLG-16). El código vuelve esta única vez (D-81). 422 si la cuenta es de un
    /// tatuador, que no invita a nadie (D-79).
    /// </summary>
    [HttpPost("invitaciones")]
    [EndpointName("invitarTatuador")]
    public Task<InvitacionGenerada> Invitar(
        [FromServices] TatuadoresDelEstudio tatuadores,
        CancellationToken cancellationToken) =>
        tatuadores.InvitarAsync(cancellationToken);

    /// <summary>
    /// Lo saca del estudio (RN-BLG-16). No se borra: queda cuándo se fue (D-78). 404 si no está en el estudio.
    /// </summary>
    [HttpPost("{usuarioId:guid}/sacar")]
    [EndpointName("sacarTatuador")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Sacar(
        Guid usuarioId,
        [FromServices] TatuadoresDelEstudio tatuadores,
        CancellationToken cancellationToken)
    {
        await tatuadores.SacarAsync(usuarioId, cancellationToken);
        return NoContent();
    }
}
