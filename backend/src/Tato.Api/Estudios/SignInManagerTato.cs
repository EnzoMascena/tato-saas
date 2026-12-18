using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Tato.Application.Estudios;
using Tato.Infrastructure.Estudios;

namespace Tato.Api.Estudios;

/// <summary>
/// El SignInManager de Identity, más la suspensión (D-69): un usuario suspendido no puede iniciar sesión.
/// </summary>
internal sealed class SignInManagerTato : SignInManager<CuentaUsuario>
{
    private readonly IRegistroEstudios _registro;

    public SignInManagerTato(
        UserManager<CuentaUsuario> userManager,
        IHttpContextAccessor contextAccessor,
        IUserClaimsPrincipalFactory<CuentaUsuario> claimsFactory,
        IOptions<IdentityOptions> optionsAccessor,
        ILogger<SignInManager<CuentaUsuario>> logger,
        IAuthenticationSchemeProvider schemes,
        IUserConfirmation<CuentaUsuario> confirmation,
        IRegistroEstudios registro)
        : base(userManager, contextAccessor, claimsFactory, optionsAccessor, logger, schemes, confirmation)
    {
        _registro = registro;
    }

    /// <summary>
    /// La suspensión se controla después de la contraseña: con una incorrecta, la respuesta es la de cualquier
    /// cuenta, así nadie averigua cuáles están suspendidas, y el bloqueo por intentos fallidos sigue andando.
    /// </summary>
    public override async Task<SignInResult> CheckPasswordSignInAsync(
        CuentaUsuario user,
        string password,
        bool lockoutOnFailure)
    {
        var resultado = await base.CheckPasswordSignInAsync(user, password, lockoutOnFailure);

        return resultado.Succeeded && await _registro.EstaSuspendidoAsync(user.Id, CancellationToken.None)
            ? SignInResult.NotAllowed
            : resultado;
    }
}
