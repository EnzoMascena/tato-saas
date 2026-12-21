namespace Tato.Infrastructure.Portfolio;

/// <summary>
/// Configuración de la lectura de links de Google Maps (D-73), en la sección «Mapas» de appsettings.
/// </summary>
public sealed class OpcionesMapas
{
    public const string Seccion = "Mapas";

    /// <summary>
    /// Cuánto se espera a Google al seguir un link corto. Es mientras la persona guarda su página: si Google tarda
    /// más, se le avisa que no se pudo leer el lugar.
    /// </summary>
    public int SegundosEspera { get; set; } = 5;
}
