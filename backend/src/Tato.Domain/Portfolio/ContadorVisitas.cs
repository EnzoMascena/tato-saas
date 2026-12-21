using Tato.Domain.Comun;

namespace Tato.Domain.Portfolio;

/// <summary>
/// Cuántas veces se vio una publicación desde que existe: el número del ojito (RN-BLG-14). No baja cuando se borran las
/// visitas viejas (D-77).
/// <para>
/// Va aparte de la publicación a propósito: si fuera una de sus columnas, cada visita le cambiaría la versión, y a quien
/// la está editando en el panel le saltaría que alguien la cambió. Lo suma la base, sin leerlo antes.
/// </para>
/// </summary>
public sealed class ContadorVisitas : IPerteneceAEstudio
{
    private ContadorVisitas(Guid publicacionId, Guid estudioId, int cantidad)
    {
        PublicacionId = publicacionId;
        EstudioId = estudioId;
        Cantidad = cantidad;
    }

    public Guid PublicacionId { get; }

    public Guid EstudioId { get; }

    public int Cantidad { get; }
}
