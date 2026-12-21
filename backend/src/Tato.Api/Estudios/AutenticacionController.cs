using System.Security.Claims;
using Microsoft.AspNetCore.Antiforgery;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Tato.Application.Estudios;
using Tato.Infrastructure.Estudios;

namespace Tato.Api.Estudios;

/// <summary>
/// Inicio y cierre de sesión con cookie (D-39). No hay registro: las cuentas las da de alta
/// el desarrollador (P-19).
/// </summary>
[ApiController]
[Route("api/auth")]
public sealed class AutenticacionController : ControllerBase
{
    private readonly SignInManager<CuentaUsuario> _signInManager;

    public AutenticacionController(SignInManager<CuentaUsuario> signInManager)
    {
        _signInManager = signInManager;
    }

    /// <summary>
    /// Entrega el token antiforgery que el panel manda en el encabezado X-XSRF-TOKEN de cada pedido que modifica
    /// datos, y guarda su pareja en una cookie. El token queda atado al usuario: el panel lo pide al cargar y
    /// otra vez después de iniciar o cerrar sesión.
    /// </summary>
    [HttpGet("antiforgery")]
    [EndpointName("obtenerAntiforgery")]
    [AllowAnonymous]
    public TokenAntiforgeryRespuesta Antiforgery([FromServices] IAntiforgery antiforgery)
    {
        var tokens = antiforgery.GetAndStoreTokens(HttpContext);
        return new TokenAntiforgeryRespuesta(tokens.RequestToken!, tokens.HeaderName!);
    }

    [HttpPost("login")]
    [EndpointName("iniciarSesion")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status403Forbidden)]
    [AllowAnonymous]
    [EnableRateLimiting(AutenticacionExtensions.PoliticaLogin)]
    public async Task<IActionResult> Login(SolicitudLogin solicitud)
    {
        var resultado = await _signInManager.PasswordSignInAsync(
            solicitud.Email, solicitud.Password, isPersistent: true, lockoutOnFailure: true);

        if (resultado.Succeeded)
            return NoContent();

        // Suspendida (D-69): SignInManagerTato solo lo dice con la contraseña correcta, así que avisar no revela nada.
        if (resultado.IsNotAllowed)
            return Problem(
                statusCode: StatusCodes.Status403Forbidden,
                title: "La cuenta está suspendida.",
                detail: "Tu cuenta está suspendida. Para volver a usarla, comunicate con Tato.");

        // La misma respuesta si el email no existe, si la contraseña está mal o si la cuenta
        // está bloqueada: así nadie puede averiguar qué emails tienen cuenta.
        return Unauthorized();
    }

    [HttpPost("logout")]
    [EndpointName("cerrarSesion")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    public async Task<IActionResult> Logout()
    {
        await _signInManager.SignOutAsync();
        return NoContent();
    }

    [HttpGet("yo")]
    [EndpointName("obtenerUsuarioActual")]
    public ActionResult<UsuarioActualRespuesta> Yo()
    {
        var id = User.FindFirstValue(ClaimTypes.NameIdentifier);
        var estudioId = User.FindFirstValue(ClaimsTato.EstudioId);

        if (id is null || estudioId is null)
            return Unauthorized();

        return new UsuarioActualRespuesta(
            Guid.Parse(id),
            User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            User.FindFirstValue(ClaimsTato.Nombre) ?? string.Empty,
            Guid.Parse(estudioId),
            User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToArray(),
            User.HasClaim(c => c.Type == ClaimsTato.EsTatuador));
    }
}

/// <summary>
/// Datos para iniciar sesión.
/// </summary>
public sealed record SolicitudLogin(string Email, string Password);

/// <summary>
/// Quién es el usuario de la sesión actual, para el panel.
/// </summary>
/// <param name="EsTatuador">Si la cuenta es de un tatuador, y no de un estudio (D-79).</param>
public sealed record UsuarioActualRespuesta(Guid Id, string Email, string Nombre, Guid EstudioId, string[] Roles, bool EsTatuador);

/// <summary>
/// Token antiforgery y el encabezado en el que hay que mandarlo.
/// </summary>
public sealed record TokenAntiforgeryRespuesta(string Token, string Encabezado);
