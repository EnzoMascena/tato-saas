using System.Security.Claims;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using Tato.Application.Estudios;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Persistencia;

namespace Tato.Infrastructure.Estudios;

/// <summary>
/// Arma los claims de la cookie al iniciar sesión: los de Identity (Id, email y security stamp)
/// más el espacio, el nombre, los roles y si es de un tatuador, que salen del dominio.
/// </summary>
public sealed class FabricaClaimsCuenta : UserClaimsPrincipalFactory<CuentaUsuario>
{
    private readonly TatoDbContext _contexto;

    public FabricaClaimsCuenta(
        UserManager<CuentaUsuario> userManager,
        IOptions<IdentityOptions> opciones,
        TatoDbContext contexto)
        : base(userManager, opciones)
    {
        _contexto = contexto;
    }

    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(CuentaUsuario cuenta)
    {
        var identidad = await base.GenerateClaimsAsync(cuenta);

        // Al iniciar sesión todavía no hay estudio en la sesión: estas consultas saltean a propósito
        // el filtro por estudio, y solo ese.
        var usuario = await _contexto.Usuarios
            .AsNoTracking()
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .SingleAsync(u => u.Id == cuenta.Id);

        // El estudio y los roles salen de su propio espacio, el único donde no es Tatuador: ese rol es el del que se
        // sumó a un estudio, y con él nunca se entra al estudio (D-79).
        var integrante = await _contexto.Integrantes
            .AsNoTracking()
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .SingleAsync(i => i.UsuarioId == cuenta.Id && i.Roles != Rol.Tatuador);

        identidad.AddClaim(new Claim(ClaimsTato.EstudioId, integrante.EstudioId.ToString()));
        identidad.AddClaim(new Claim(ClaimsTato.Nombre, usuario.Nombre));

        // Rol es [Flags]: un claim por cada rol que tenga en ese estudio.
        foreach (var rol in Enum.GetValues<Rol>().Where(r => integrante.Roles.HasFlag(r)))
            identidad.AddClaim(new Claim(Options.ClaimsIdentity.RoleClaimType, rol.ToString()));

        if (await _contexto.Estudios.AnyAsync(e => e.Id == integrante.EstudioId && e.Tipo == TipoEspacio.Tatuador))
            identidad.AddClaim(new Claim(ClaimsTato.EsTatuador, bool.TrueString));

        return identidad;
    }
}
