using Tato.Domain.Comun;

namespace Tato.Domain.Portfolio;

/// <summary>
/// Una visita a una página del sitio o a una de sus publicaciones (D-77, RN-BLG-14): cuándo, desde qué país y desde
/// dónde llegó. No guarda nada de quién fue, ni la IP. Se borra a los 6 meses; el total público de cada publicación va
/// aparte, en <see cref="ContadorVisitas"/>.
/// </summary>
public sealed class Visita : IPerteneceAEstudio
{
    private Visita(
        Guid estudioId, Guid paginaId, Guid? publicacionId, DateTimeOffset fechaHora, string? pais, OrigenVisita origen)
    {
        EstudioId = estudioId;
        PaginaId = paginaId;
        PublicacionId = publicacionId;
        FechaHora = fechaHora;
        Pais = pais;
        Origen = origen;
    }

    /// <summary>
    /// Lo pone la base, en orden de llegada. Nadie nombra una visita, así que no necesita un UUID.
    /// </summary>
    public long Id { get; private set; }

    public Guid EstudioId { get; }

    public Guid PaginaId { get; }

    /// <summary>
    /// La publicación que se abrió, o null si se visitó la página.
    /// </summary>
    public Guid? PublicacionId { get; }

    public DateTimeOffset FechaHora { get; }

    /// <summary>
    /// El código de dos letras del país (AR, BO), o null si no se sabe.
    /// </summary>
    public string? Pais { get; }

    public OrigenVisita Origen { get; }

    public static Visita Crear(
        Guid estudioId, Guid paginaId, Guid? publicacionId, DateTimeOffset fechaHora, string? pais, OrigenVisita origen)
    {
        if (estudioId == Guid.Empty)
            throw new ArgumentException("El EstudioId no puede estar vacío.", nameof(estudioId));

        if (paginaId == Guid.Empty)
            throw new ArgumentException("El PaginaId no puede estar vacío.", nameof(paginaId));

        return new Visita(estudioId, paginaId, publicacionId, fechaHora, pais, origen);
    }
}
