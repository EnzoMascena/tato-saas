using Tato.Domain.Comun;

namespace Tato.Domain.Estudios;

/// <summary>
/// Un usuario que es parte de un espacio, con los roles que tiene ahí (D-03, D-78).
/// </summary>
public sealed class Integrante : IPerteneceAEstudio
{
    /// <summary>
    /// Todos los roles que existen. Sirve para rechazar valores que no corresponden a ninguno.
    /// </summary>
    private const Rol RolesValidos = Rol.Duenio | Rol.Tatuador | Rol.Administrativo;

    private Integrante(Guid estudioId, Guid usuarioId, Rol roles, DateTimeOffset seSumoEn)
    {
        EstudioId = estudioId;
        UsuarioId = usuarioId;
        Roles = roles;
        SeSumoEn = seSumoEn;
    }

    public Guid EstudioId { get; }

    public Guid UsuarioId { get; }

    public Rol Roles { get; private set; }

    /// <summary>
    /// Cuándo se sumó al espacio, o cuándo volvió.
    /// </summary>
    public DateTimeOffset SeSumoEn { get; private set; }

    /// <summary>
    /// Cuándo se fue del estudio, o lo sacó un Dueño. No se borra: el crédito de sus trabajos se mantiene (D-78).
    /// </summary>
    public DateTimeOffset? SeFueEn { get; private set; }

    public static Integrante Crear(Guid estudioId, Guid usuarioId, Rol roles, DateTimeOffset ahora)
    {
        if (estudioId == Guid.Empty)
            throw new ArgumentException("El EstudioId no puede estar vacío.", nameof(estudioId));

        if (usuarioId == Guid.Empty)
            throw new ArgumentException("El UsuarioId no puede estar vacío.", nameof(usuarioId));

        ValidarRoles(roles);

        return new Integrante(estudioId, usuarioId, roles, FechaUtc.Validar(ahora, nameof(ahora)));
    }

    public void CambiarRoles(Rol nuevosRoles)
    {
        ValidarRoles(nuevosRoles);
        Roles = nuevosRoles;
    }

    /// <summary>
    /// Se va del estudio, o lo saca un Dueño (RN-BLG-16). Si ya se había ido, queda la primera fecha.
    /// </summary>
    public void Irse(DateTimeOffset ahora)
    {
        FechaUtc.Validar(ahora, nameof(ahora));

        // Solo se va el que se sumó a un estudio: el Dueño de un espacio no se va del suyo.
        if (Roles != Rol.Tatuador)
            throw new InvalidOperationException("Solo un tatuador se va de un estudio.");

        SeFueEn ??= ahora;
    }

    /// <summary>
    /// Vuelve a un estudio del que se había ido, con una invitación nueva (RN-BLG-16).
    /// </summary>
    public void Volver(DateTimeOffset ahora)
    {
        FechaUtc.Validar(ahora, nameof(ahora));

        if (SeFueEn is null)
            throw new ReglaDeNegocioException("RN-BLG-16", "Ya sos parte de este estudio.");

        SeSumoEn = ahora;
        SeFueEn = null;
    }

    /// <summary>
    /// Valida que los roles cumplan con las reglas de negocio (D-03, D-79).
    /// </summary>
    private static void ValidarRoles(Rol roles)
    {
        if (roles == 0)
            throw new ArgumentException("El usuario debe tener al menos un rol.", nameof(roles));

        // Si quedan bits prendidos fuera de los roles válidos, es un valor como (Rol)8.
        if ((roles & ~RolesValidos) != 0)
            throw new ArgumentException("El usuario tiene un rol desconocido.", nameof(roles));

        // Una cuenta es de un estudio o de un tatuador, nunca de los dos.
        if (roles.HasFlag(Rol.Tatuador) && roles != Rol.Tatuador)
            throw new ArgumentException("El rol Tatuador no se combina con otro.", nameof(roles));
    }
}
