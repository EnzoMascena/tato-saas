namespace Tato.Application.Portfolio;

/// <summary>
/// Una página tal como la ve un visitante del sitio (doc 07, 7): el encabezado, el «Sobre» y las páginas
/// relacionadas. Sin Ids internos ni datos que el sitio no muestra (RN-BLG-02).
/// </summary>
/// <param name="Mapa">El lugar en Google Maps, si se cargó (D-73).</param>
/// <param name="Estudio">En la página de un tatuador, la de su estudio (doc 07, 7.4). Todavía no se llena (D-78).</param>
/// <param name="Artistas">En la página de un estudio, las de sus tatuadores. Todavía no se llena (D-78).</param>
public sealed record PaginaDelSitio(
    string Direccion,
    bool EsDelEstudio,
    string Nombre,
    string? Bio,
    FotoConMedidas? Foto,
    string? Instagram,
    string? WhatsApp,
    string? Sobre,
    FotoConMedidas? FotoSobre,
    string? Ubicacion,
    string? Horarios,
    MapaDelSitio? Mapa,
    EnlacePagina? Estudio,
    IReadOnlyList<EnlacePagina> Artistas);
