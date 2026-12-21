using Tato.Domain.Portfolio;

namespace Tato.Application.Portfolio;

/// <summary>
/// El detalle de una publicación (doc 07, 7.3): las fotos en orden, el título, el texto, la fecha y las visitas (D-74).
/// </summary>
public sealed record PublicacionDelSitioDetalle(
    Guid Id,
    TipoPublicacion Tipo,
    string Titulo,
    string? Descripcion,
    DateTimeOffset PublicadaEn,
    int Visitas,
    IReadOnlyList<FotoConMedidas> Fotos);
