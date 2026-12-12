using Microsoft.AspNetCore.Mvc;
using Tato.Application.Portfolio;

namespace Tato.Api.Portfolio;

/// <summary>
/// Cambios de estado de una publicación, y eliminarla. Cada uno recibe la versión que tenía el panel; los cambios de
/// estado devuelven la nueva.
/// </summary>
[ApiController]
[Route("api/publicaciones/{id:guid}")]
public sealed class AccionesPublicacionController : ControllerBase
{
    private readonly AccionesPublicacion _acciones;

    public AccionesPublicacionController(AccionesPublicacion acciones)
    {
        _acciones = acciones;
    }

    [HttpPost("consentimiento")]
    [EndpointName("confirmarConsentimiento")]
    public async Task<PublicacionVersionRespuesta> ConfirmarConsentimiento(
        Guid id,
        SolicitudVersion solicitud,
        CancellationToken cancellationToken) =>
        new(await _acciones.ConfirmarConsentimientoAsync(id, solicitud.Version, cancellationToken));

    [HttpPost("publicar")]
    [EndpointName("publicarPublicacion")]
    public async Task<PublicacionVersionRespuesta> Publicar(
        Guid id,
        SolicitudVersion solicitud,
        CancellationToken cancellationToken) =>
        new(await _acciones.PublicarAsync(id, solicitud.Version, cancellationToken));

    [HttpPost("ocultar")]
    [EndpointName("ocultarPublicacion")]
    public async Task<PublicacionVersionRespuesta> Ocultar(
        Guid id,
        SolicitudVersion solicitud,
        CancellationToken cancellationToken) =>
        new(await _acciones.OcultarAsync(id, solicitud.Version, cancellationToken));

    /// <summary>
    /// La borra con sus fotos y sus archivos, y no se puede deshacer (D-65). Es un POST, como quitar una foto, porque
    /// lleva la versión en el cuerpo.
    /// </summary>
    [HttpPost("eliminar")]
    [EndpointName("eliminarPublicacion")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Eliminar(
        Guid id,
        SolicitudVersion solicitud,
        [FromServices] EliminarPublicacion eliminar,
        CancellationToken cancellationToken)
    {
        await eliminar.EjecutarAsync(id, solicitud.Version, cancellationToken);
        return NoContent();
    }
}

/// <summary>
/// La versión que tenía el panel al abrir la publicación.
/// </summary>
public sealed record SolicitudVersion(string Version);
