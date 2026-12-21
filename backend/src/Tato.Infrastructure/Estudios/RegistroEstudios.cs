using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Tato.Application.Estudios;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Persistencia;

namespace Tato.Infrastructure.Estudios;

/// <summary>
/// Implementación de <see cref="IRegistroEstudios"/> con EF Core e Identity.
/// </summary>
internal sealed class RegistroEstudios : IRegistroEstudios
{
    private readonly TatoDbContext _contexto;
    private readonly UserManager<CuentaUsuario> _userManager;

    public RegistroEstudios(TatoDbContext contexto, UserManager<CuentaUsuario> userManager)
    {
        _contexto = contexto;
        _userManager = userManager;
    }

    public async Task AgregarEstudioAsync(
        Estudio estudio,
        IReadOnlyCollection<Estilo> estilos,
        IReadOnlyCollection<ZonaCuerpo> zonasCuerpo,
        CancellationToken cancellationToken)
    {
        // Un solo SaveChanges, que EF hace en una transacción: no puede quedar un estudio sin sus catálogos.
        Agregar(estudio, estilos, zonasCuerpo);

        await _contexto.SaveChangesAsync(cancellationToken);
    }

    public async Task<ResultadoAlta> AgregarUsuarioAsync(
        Usuario usuario,
        Integrante integrante,
        Tatuador? perfilTatuador,
        string contrasenia,
        CancellationToken cancellationToken)
    {
        // Se agregan sin guardar. CreateAsync valida la contraseña y la cuenta, y solo si está todo bien
        // guarda en un único SaveChanges el usuario, su lugar en el estudio, su perfil y la cuenta: una sola transacción.
        _contexto.Usuarios.Add(usuario);
        _contexto.Integrantes.Add(integrante);

        if (perfilTatuador is not null)
            _contexto.Tatuadores.Add(perfilTatuador);

        var resultado = await _userManager.CreateAsync(CuentaUsuario.Crear(usuario), contrasenia);

        if (resultado.Succeeded)
            return ResultadoAlta.Exitoso();

        // No se guardó nada. Se descartan los cambios pendientes para que un SaveChanges posterior no los guarde.
        _contexto.ChangeTracker.Clear();
        return ResultadoAlta.Fallido(resultado.Errors.Select(e => e.Description));
    }

    public Task<ResultadoAlta> AgregarTatuadorAsync(
        Estudio espacio,
        IReadOnlyCollection<Estilo> estilos,
        IReadOnlyCollection<ZonaCuerpo> zonasCuerpo,
        Usuario usuario,
        Integrante integrante,
        string contrasenia,
        CancellationToken cancellationToken)
    {
        // Sin guardar: el espacio entra en el mismo SaveChanges que la cuenta. Si la cuenta no sirve, no queda ninguno.
        Agregar(espacio, estilos, zonasCuerpo);

        return AgregarUsuarioAsync(usuario, integrante, perfilTatuador: null, contrasenia, cancellationToken);
    }

    public Task<bool> EstaSuspendidoAsync(Guid usuarioId, CancellationToken cancellationToken) =>
        // Al iniciar sesión todavía no hay estudio en la sesión: saltea a propósito el filtro por estudio, y solo ese.
        _contexto.Usuarios
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .AnyAsync(u => u.Id == usuarioId && u.Suspendido, cancellationToken);

    public async Task<IReadOnlyList<EstudioResumen>> ListarEstudiosAsync(CancellationToken cancellationToken) =>
        await _contexto.Estudios
            .AsNoTracking()
            .OrderBy(e => e.Nombre)
            .Select(e => new EstudioResumen(e.Id, e.Tipo, e.Nombre, e.Plan, e.ZonaHoraria, e.MaxFotosPorPublicacion))
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<UsuarioResumen>> ListarUsuariosAsync(
        Guid? estudioId,
        CancellationToken cancellationToken) =>
        // Por consola no hay sesión: el desarrollador ve los usuarios de todos los estudios, a propósito (D-76).
        await (
            from u in _contexto.Usuarios.AsNoTracking().IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            join i in _contexto.Integrantes.IgnoreQueryFilters([TatoDbContext.FiltroEstudio]) on u.Id equals i.UsuarioId
            join e in _contexto.Estudios on i.EstudioId equals e.Id
            where estudioId == null || e.Id == estudioId
            orderby e.Nombre, u.Email
            select new UsuarioResumen(u.Email, u.Nombre, i.Roles, u.Suspendido, e.Id, e.Nombre, e.Tipo))
            .ToListAsync(cancellationToken);

    public Task<Estudio?> ObtenerEstudioAsync(Guid estudioId, CancellationToken cancellationToken) =>
        _contexto.Estudios.SingleOrDefaultAsync(e => e.Id == estudioId, cancellationToken);

    public Task<Usuario?> ObtenerUsuarioAsync(string email, CancellationToken cancellationToken) =>
        // Por consola no hay sesión ni estudio con qué filtrar: se busca en todos, a propósito (D-76).
        _contexto.Usuarios
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .SingleOrDefaultAsync(u => u.Email == email.Trim(), cancellationToken);

    public Task<Integrante> ObtenerIntegranteAsync(Guid usuarioId, CancellationToken cancellationToken) =>
        _contexto.Integrantes
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .SingleAsync(i => i.UsuarioId == usuarioId, cancellationToken);

    public Task<bool> TienePerfilTatuadorAsync(Guid usuarioId, CancellationToken cancellationToken) =>
        _contexto.Tatuadores
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .AnyAsync(t => t.UsuarioId == usuarioId, cancellationToken);

    public Task GuardarCambiosAsync(CancellationToken cancellationToken) =>
        _contexto.SaveChangesAsync(cancellationToken);

    public async Task<ResultadoAlta> GuardarUsuarioAsync(
        Usuario usuario,
        Tatuador? perfilNuevo,
        bool cerrarSesiones,
        CancellationToken cancellationToken)
    {
        if (perfilNuevo is not null)
            _contexto.Tatuadores.Add(perfilNuevo);

        // La cuenta sigue al usuario: el email es también el nombre con el que inicia sesión.
        var cuenta = await BuscarCuentaAsync(usuario.Id);
        cuenta.Email = usuario.Email;
        cuenta.UserName = usuario.Email;

        // Los dos validan la cuenta (por ejemplo, que el email no sea de otra) y guardan en un único SaveChanges la
        // cuenta, el usuario y su perfil. UpdateSecurityStampAsync, además, invalida sus cookies: Identity cierra cada
        // sesión abierta la próxima vez que la valida, en hasta 30 minutos.
        var resultado = cerrarSesiones
            ? await _userManager.UpdateSecurityStampAsync(cuenta)
            : await _userManager.UpdateAsync(cuenta);

        if (resultado.Succeeded)
            return ResultadoAlta.Exitoso();

        _contexto.ChangeTracker.Clear();
        return ResultadoAlta.Fallido(resultado.Errors.Select(e => e.Description));
    }

    public async Task<ResultadoAlta> CambiarContraseniaAsync(
        Guid usuarioId,
        string contrasenia,
        CancellationToken cancellationToken)
    {
        var cuenta = await BuscarCuentaAsync(usuarioId);

        // Sin tokens de recuperación (no hay «Olvidé mi contraseña»), Identity cambia la contraseña sacando la vieja y
        // poniendo la nueva. Van en una transacción para que una que no sirve, por ejemplo corta, no deje la cuenta sin
        // ninguna. Sacarla también invalida sus cookies, como al suspender.
        await using var transaccion = await _contexto.Database.BeginTransactionAsync(cancellationToken);

        var resultado = await _userManager.RemovePasswordAsync(cuenta);

        if (resultado.Succeeded)
            resultado = await _userManager.AddPasswordAsync(cuenta, contrasenia);

        if (!resultado.Succeeded)
        {
            // La transacción sin confirmar se descarta al salir.
            _contexto.ChangeTracker.Clear();
            return ResultadoAlta.Fallido(resultado.Errors.Select(e => e.Description));
        }

        await transaccion.CommitAsync(cancellationToken);
        return ResultadoAlta.Exitoso();
    }

    private void Agregar(
        Estudio estudio,
        IReadOnlyCollection<Estilo> estilos,
        IReadOnlyCollection<ZonaCuerpo> zonasCuerpo)
    {
        _contexto.Estudios.Add(estudio);
        _contexto.Estilos.AddRange(estilos);
        _contexto.ZonasCuerpo.AddRange(zonasCuerpo);
    }

    private async Task<CuentaUsuario> BuscarCuentaAsync(Guid usuarioId) =>
        await _userManager.FindByIdAsync(usuarioId.ToString())
        ?? throw new InvalidOperationException($"El usuario {usuarioId} no tiene cuenta.");
}
