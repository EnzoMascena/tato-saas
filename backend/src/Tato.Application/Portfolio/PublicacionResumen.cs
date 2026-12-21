using Tato.Domain.Portfolio;

namespace Tato.Application.Portfolio;

/// <summary>
/// Una fila de «Mis publicaciones»: lo justo para la lista, sin descripción ni fotos.
/// </summary>
/// <param name="Tipo">Trabajo o Blog (D-50).</param>
/// <param name="PortadaFotoId">La primera foto, para mostrar la miniatura. Null si todavía no tiene fotos.</param>
/// <param name="Visitas">Cuántas veces se vio en el sitio (D-74).</param>
/// <param name="TatuadorId">El artista de la página donde va, o null si va en la del estudio (RN-BLG-12).</param>
public sealed record PublicacionResumen(
    Guid Id,
    string Titulo,
    TipoPublicacion Tipo,
    EstadoPublicacion Estado,
    bool Destacada,
    DateOnly? FechaTrabajo,
    DateTimeOffset ActualizadaEn,
    Guid? PortadaFotoId,
    int CantidadFotos,
    int Visitas,
    Guid? TatuadorId);
