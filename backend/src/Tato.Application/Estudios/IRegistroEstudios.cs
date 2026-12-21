using Tato.Domain.Estudios;

namespace Tato.Application.Estudios;

/// <summary>
/// Puerto para dar de alta y administrar estudios y usuarios por consola (P-19, D-76). Lo implementa Infrastructure
/// con EF Core e Identity: la cuenta y la contraseña son detalles de infraestructura que los casos de uso no conocen
/// (D-37). Sin sesión no hay estudio: lo que lee usuarios saltea el filtro por estudio, así que no se usa en un pedido.
/// </summary>
public interface IRegistroEstudios
{
    /// <summary>
    /// Guarda el estudio junto con sus catálogos iniciales (R-11): todo o nada.
    /// </summary>
    Task AgregarEstudioAsync(
        Estudio estudio,
        IReadOnlyCollection<Estilo> estilos,
        IReadOnlyCollection<ZonaCuerpo> zonasCuerpo,
        CancellationToken cancellationToken);

    /// <summary>
    /// Guarda el usuario, en qué estudio está, su perfil de tatuador (si tiene) y su cuenta con la contraseña: todo o
    /// nada.
    /// </summary>
    Task<ResultadoAlta> AgregarUsuarioAsync(
        Usuario usuario,
        Integrante integrante,
        Tatuador? perfilTatuador,
        string contrasenia,
        CancellationToken cancellationToken);

    /// <summary>
    /// Guarda la cuenta de un tatuador junto con su espacio nuevo y sus catálogos: todo o nada.
    /// </summary>
    Task<ResultadoAlta> AgregarTatuadorAsync(
        Estudio espacio,
        IReadOnlyCollection<Estilo> estilos,
        IReadOnlyCollection<ZonaCuerpo> zonasCuerpo,
        Usuario usuario,
        Integrante integrante,
        string contrasenia,
        CancellationToken cancellationToken);

    /// <summary>
    /// Si el usuario está suspendido (D-69). Se consulta al iniciar sesión, cuando todavía no hay estudio en la sesión.
    /// </summary>
    Task<bool> EstaSuspendidoAsync(Guid usuarioId, CancellationToken cancellationToken);

    Task<IReadOnlyList<EstudioResumen>> ListarEstudiosAsync(CancellationToken cancellationToken);

    /// <param name="estudioId">El estudio, o null para los de todos.</param>
    Task<IReadOnlyList<UsuarioResumen>> ListarUsuariosAsync(Guid? estudioId, CancellationToken cancellationToken);

    /// <summary>
    /// El estudio, para cambiarlo y guardarlo con <see cref="GuardarCambiosAsync"/>.
    /// </summary>
    Task<Estudio?> ObtenerEstudioAsync(Guid estudioId, CancellationToken cancellationToken);

    /// <summary>
    /// El usuario, para cambiarlo y guardarlo con <see cref="GuardarUsuarioAsync"/>.
    /// </summary>
    Task<Usuario?> ObtenerUsuarioAsync(string email, CancellationToken cancellationToken);

    /// <summary>
    /// En qué estudio está el usuario y con qué roles, para cambiarlos y guardarlos con
    /// <see cref="GuardarUsuarioAsync"/>. Por ahora, cada usuario está en uno solo (D-78).
    /// </summary>
    Task<Integrante> ObtenerIntegranteAsync(Guid usuarioId, CancellationToken cancellationToken);

    Task<bool> TienePerfilTatuadorAsync(Guid usuarioId, CancellationToken cancellationToken);

    Task GuardarCambiosAsync(CancellationToken cancellationToken);

    /// <summary>
    /// Guarda el usuario, su perfil de tatuador nuevo (si tiene) y su cuenta, que sigue a su email: todo o nada.
    /// </summary>
    /// <param name="cerrarSesiones">Si corta sus sesiones abiertas, por ejemplo al suspenderlo.</param>
    Task<ResultadoAlta> GuardarUsuarioAsync(
        Usuario usuario,
        Tatuador? perfilNuevo,
        bool cerrarSesiones,
        CancellationToken cancellationToken);

    /// <summary>
    /// Le pone una contraseña nueva a la cuenta y cierra sus sesiones abiertas: todo o nada.
    /// </summary>
    Task<ResultadoAlta> CambiarContraseniaAsync(Guid usuarioId, string contrasenia, CancellationToken cancellationToken);
}
