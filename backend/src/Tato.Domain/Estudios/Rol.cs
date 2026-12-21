namespace Tato.Domain.Estudios;

/// <summary>
/// Roles de una cuenta en un espacio (D-03, D-79).
/// </summary>
[Flags]
public enum Rol
{
    /// <summary>
    /// Dueño del estudio o, en el espacio de un tatuador, el propio tatuador.
    /// </summary>
    Duenio = 1,

    /// <summary>
    /// Un tatuador que se sumó a un estudio. No se combina con otro rol: no entra a la página del estudio (D-79).
    /// </summary>
    Tatuador = 2,

    Administrativo = 4
}
