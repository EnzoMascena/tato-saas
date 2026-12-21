namespace Tato.Domain.Estudios;

/// <summary>
/// De quién es un espacio: de un estudio o de un solo tatuador (D-78, D-79). No cambia nunca.
/// </summary>
public enum TipoEspacio
{
    Estudio = 1,

    /// <summary>
    /// El de un tatuador: tiene una sola cuenta, la suya.
    /// </summary>
    Tatuador = 2,
}
