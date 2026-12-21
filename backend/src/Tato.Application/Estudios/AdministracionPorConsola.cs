using Tato.Domain.Estudios;

namespace Tato.Application.Estudios;

/// <summary>
/// Casos de uso para administrar estudios y usuarios por consola (D-76): listar, editar, cambiar la contraseña,
/// suspender y reactivar (D-69). Los usa solo el desarrollador, sin sesión: no tienen endpoints y ven todos los
/// estudios. Los datos que el dominio rechaza lanzan ArgumentException; lo que no existe y los problemas de la cuenta
/// (un email repetido, una contraseña corta) vuelven en el resultado.
/// </summary>
public sealed class AdministracionPorConsola
{
    private readonly IRegistroEstudios _registro;

    public AdministracionPorConsola(IRegistroEstudios registro)
    {
        _registro = registro;
    }

    public Task<IReadOnlyList<EstudioResumen>> ListarEstudiosAsync(CancellationToken cancellationToken = default) =>
        _registro.ListarEstudiosAsync(cancellationToken);

    /// <param name="estudioId">El estudio, o null para los de todos.</param>
    public Task<IReadOnlyList<UsuarioResumen>> ListarUsuariosAsync(
        Guid? estudioId,
        CancellationToken cancellationToken = default) =>
        _registro.ListarUsuariosAsync(estudioId, cancellationToken);

    /// <summary>
    /// Cambia los datos del estudio. Lo que viene en null queda como estaba.
    /// </summary>
    public async Task<ResultadoAlta> EditarEstudioAsync(
        Guid estudioId,
        CambiosEstudio cambios,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cambios);

        var estudio = await _registro.ObtenerEstudioAsync(estudioId, cancellationToken);

        if (estudio is null)
            return ResultadoAlta.Fallido([$"No existe un estudio con el Id {estudioId}."]);

        if (cambios.Nombre is not null)
            estudio.CambiarNombre(cambios.Nombre);

        if (cambios.Plan is not null)
            estudio.CambiarPlan(cambios.Plan);

        if (cambios.ZonaHoraria is not null)
            estudio.CambiarZonaHoraria(cambios.ZonaHoraria);

        if (cambios.MaxFotosPorPublicacion is { } maxFotos)
            estudio.ConfigurarMaxFotosPorPublicacion(maxFotos);

        await _registro.GuardarCambiosAsync(cancellationToken);
        return ResultadoAlta.Exitoso();
    }

    /// <summary>
    /// Cambia los datos del usuario. Lo que viene en null queda como estaba. Si cambia el email, cambia también con
    /// cuál inicia sesión.
    /// </summary>
    public async Task<ResultadoAlta> EditarUsuarioAsync(
        string email,
        CambiosUsuario cambios,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(cambios);

        var usuario = await _registro.ObtenerUsuarioAsync(email, cancellationToken);

        if (usuario is null)
            return NoExiste(email);

        if (cambios.Email is not null)
            usuario.CambiarEmail(cambios.Email);

        if (cambios.Nombre is not null)
            usuario.CambiarNombre(cambios.Nombre);

        Tatuador? perfilNuevo = null;

        if (cambios.Roles is { } roles)
        {
            var integrante = await _registro.ObtenerIntegranteAsync(usuario.Id, cancellationToken);
            var espacio = await _registro.ObtenerEstudioAsync(integrante.EstudioId, cancellationToken);

            if (espacio!.Tipo == TipoEspacio.Tatuador)
                return ResultadoAlta.Fallido([$"{email} es la cuenta de un tatuador: no tiene roles para cambiar (D-79)."]);

            integrante.CambiarRoles(roles);

            // Todo Tatuador tiene su perfil, como en el alta. Si deja de serlo, el perfil y su página quedan: nada se borra.
            if (roles.HasFlag(Rol.Tatuador) && !await _registro.TienePerfilTatuadorAsync(usuario.Id, cancellationToken))
                perfilNuevo = Tatuador.Crear(integrante, cambios.NombreArtistico ?? string.Empty);
        }

        return await _registro.GuardarUsuarioAsync(usuario, perfilNuevo, cerrarSesiones: false, cancellationToken);
    }

    /// <summary>
    /// Le pone una contraseña nueva, por ejemplo si se olvidó la suya (D-76). Cierra sus sesiones abiertas.
    /// La contraseña va aparte, como en el alta, para que no termine en un log.
    /// </summary>
    public async Task<ResultadoAlta> CambiarContraseniaAsync(
        string email,
        string contrasenia,
        CancellationToken cancellationToken = default)
    {
        var usuario = await _registro.ObtenerUsuarioAsync(email, cancellationToken);

        return usuario is null
            ? NoExiste(email)
            : await _registro.CambiarContraseniaAsync(usuario.Id, contrasenia, cancellationToken);
    }

    /// <summary>
    /// Lo deja sin poder iniciar sesión y cierra sus sesiones abiertas. Sus páginas siguen visibles (D-69).
    /// </summary>
    public Task<ResultadoAlta> SuspenderAsync(string email, CancellationToken cancellationToken = default) =>
        CambiarSuspensionAsync(email, suspender: true, cancellationToken);

    public Task<ResultadoAlta> ReactivarAsync(string email, CancellationToken cancellationToken = default) =>
        CambiarSuspensionAsync(email, suspender: false, cancellationToken);

    private async Task<ResultadoAlta> CambiarSuspensionAsync(
        string email,
        bool suspender,
        CancellationToken cancellationToken)
    {
        var usuario = await _registro.ObtenerUsuarioAsync(email, cancellationToken);

        if (usuario is null)
            return NoExiste(email);

        if (suspender)
            usuario.Suspender();
        else
            usuario.Reactivar();

        return await _registro.GuardarUsuarioAsync(
            usuario, perfilNuevo: null, cerrarSesiones: suspender, cancellationToken);
    }

    private static ResultadoAlta NoExiste(string email) =>
        ResultadoAlta.Fallido([$"No hay ningún usuario con el email {email}."]);
}

/// <summary>
/// Los datos de un estudio que se cambian por consola. Lo que va en null queda como estaba.
/// </summary>
public sealed record CambiosEstudio(
    string? Nombre = null,
    string? Plan = null,
    string? ZonaHoraria = null,
    int? MaxFotosPorPublicacion = null);

/// <summary>
/// Los datos de un usuario que se cambian por consola. Lo que va en null queda como estaba. NombreArtistico solo
/// se usa si pasa a tener el rol Tatuador y todavía no tiene perfil.
/// </summary>
public sealed record CambiosUsuario(
    string? Email = null,
    string? Nombre = null,
    Rol? Roles = null,
    string? NombreArtistico = null);

public sealed record EstudioResumen(
    Guid Id,
    TipoEspacio Tipo,
    string Nombre,
    string Plan,
    string ZonaHoraria,
    int MaxFotosPorPublicacion);

public sealed record UsuarioResumen(
    string Email,
    string Nombre,
    Rol Roles,
    bool Suspendido,
    Guid EstudioId,
    string Estudio,
    TipoEspacio Tipo);
