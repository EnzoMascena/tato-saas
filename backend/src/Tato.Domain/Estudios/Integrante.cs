using Tato.Domain.Comun;

namespace Tato.Domain.Estudios;

/// <summary>
/// Un usuario que es parte de un estudio, con los roles que tiene ahí (D-03, D-78).
/// </summary>
public sealed class Integrante : IPerteneceAEstudio
{
    /// <summary>
    /// Todos los roles que existen. Sirve para rechazar valores que no corresponden a ninguno.
    /// </summary>
    private const Rol RolesValidos = Rol.Duenio | Rol.Tatuador | Rol.Administrativo;

    private Integrante(Guid estudioId, Guid usuarioId, Rol roles)
    {
        EstudioId = estudioId;
        UsuarioId = usuarioId;
        Roles = roles;
    }

    public Guid EstudioId { get; }

    public Guid UsuarioId { get; }

    public Rol Roles { get; private set; }

    public static Integrante Crear(Guid estudioId, Guid usuarioId, Rol roles)
    {
        if (estudioId == Guid.Empty)
            throw new ArgumentException("El EstudioId no puede estar vacío.", nameof(estudioId));

        if (usuarioId == Guid.Empty)
            throw new ArgumentException("El UsuarioId no puede estar vacío.", nameof(usuarioId));

        ValidarRoles(roles);

        return new Integrante(estudioId, usuarioId, roles);
    }

    public void CambiarRoles(Rol nuevosRoles)
    {
        ValidarRoles(nuevosRoles);
        Roles = nuevosRoles;
    }

    /// <summary>
    /// Valida que los roles cumplan con las reglas de negocio (D-03).
    /// </summary>
    private static void ValidarRoles(Rol roles)
    {
        if (roles == 0)
            throw new ArgumentException("El usuario debe tener al menos un rol.", nameof(roles));

        // Si quedan bits prendidos fuera de los roles válidos, es un valor como (Rol)8.
        if ((roles & ~RolesValidos) != 0)
            throw new ArgumentException("El usuario tiene un rol desconocido.", nameof(roles));

        bool esDuenio = roles.HasFlag(Rol.Duenio);
        bool esTatuador = roles.HasFlag(Rol.Tatuador);
        bool esAdministrativo = roles.HasFlag(Rol.Administrativo);

        // Si no es Dueño, no puede ser Tatuador y Administrativo juntos.
        if (!esDuenio && esTatuador && esAdministrativo)
            throw new ArgumentException(
                "Un usuario que no es Dueño no puede ser Tatuador y Administrativo a la vez.", nameof(roles));
    }
}
