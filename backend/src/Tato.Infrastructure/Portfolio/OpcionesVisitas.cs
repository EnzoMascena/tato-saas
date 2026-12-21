namespace Tato.Infrastructure.Portfolio;

/// <summary>
/// Configuración de las visitas (D-77), en la sección «Visitas» de appsettings.
/// </summary>
public sealed class OpcionesVisitas
{
    public const string Seccion = "Visitas";

    /// <summary>
    /// Cuánto se guarda cada visita. El contador de la publicación no baja cuando se borran.
    /// </summary>
    public int MesesGuardadas { get; set; } = 6;

    /// <summary>
    /// Cuántas acepta por minuto cada IP. Es alto porque muchos celulares de una misma compañía salen con la misma.
    /// </summary>
    public int MaximoPorMinuto { get; set; } = 60;
}
