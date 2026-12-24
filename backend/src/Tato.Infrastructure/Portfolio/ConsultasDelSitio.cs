using Microsoft.EntityFrameworkCore;
using Tato.Application.Comun;
using Tato.Application.Estudios;
using Tato.Application.Portfolio;
using Tato.Domain.Portfolio;
using Tato.Infrastructure.Persistencia;

namespace Tato.Infrastructure.Portfolio;

/// <summary>
/// Lecturas del sitio público, sin sesión. Proyecta directo a los records de Application y no trackea nada.
/// <para>
/// Sin sesión no hay estudio, y el filtro por estudio (D-42) dejaría todo afuera. Por eso estas consultas lo saltean
/// a propósito, y solo a ese filtro, y filtran a mano: la página por su dirección, que es única en toda la
/// plataforma, y solo si está visible; sus publicaciones, por el espacio de la página, y solo las Publicadas
/// (RN-BLG-01, RN-BLG-12). Los tests de ConsultasDelSitioTests prueban que no se vea nada de más.
/// </para>
/// </summary>
internal sealed class ConsultasDelSitio : IConsultasDelSitio
{
    private readonly TatoDbContext _db;
    private readonly IVinculosEntreEspacios _vinculos;

    public ConsultasDelSitio(TatoDbContext db, IVinculosEntreEspacios vinculos)
    {
        _db = db;
        _vinculos = vinculos;
    }

    private IQueryable<PaginaPublica> PaginasVisibles =>
        _db.PaginasPublicas.IgnoreQueryFilters([TatoDbContext.FiltroEstudio]).AsNoTracking().Where(p => p.Visible);

    /// <summary>
    /// El número de visitas es público (D-74): se lee siempre por una publicación que ya se sabe que se ve.
    /// </summary>
    private IQueryable<ContadorVisitas> Contadores =>
        _db.ContadoresVisitas.IgnoreQueryFilters([TatoDbContext.FiltroEstudio]);

    public async Task<PaginaDelSitio?> ObtenerPaginaAsync(
        DireccionPublica direccion,
        CancellationToken cancellationToken)
    {
        var pagina = await PaginasVisibles
            .Where(p => p.Direccion == direccion)
            .Select(p => new
            {
                p.EstudioId,
                p.EsDelEstudio,
                p.Nombre,
                p.Bio,
                p.Foto,
                p.Instagram,
                p.WhatsApp,
                p.Sobre,
                p.FotoSobre,
                p.Ubicacion,
                p.Horarios,
                p.Mapa,
            })
            .FirstOrDefaultAsync(cancellationToken);

        if (pagina is null)
            return null;

        // Una página es de un estudio o de un tatuador (D-79): tiene artistas o estudios, no las dos cosas.
        var relacionadas = await EnlacesAsync(
            pagina.EsDelEstudio
                ? await _vinculos.TatuadoresDelEstudioAsync(pagina.EstudioId, cancellationToken)
                : await _vinculos.EstudiosDelTatuadorAsync(pagina.EstudioId, cancellationToken),
            cancellationToken);

        return new PaginaDelSitio(
            direccion.Valor,
            pagina.EsDelEstudio,
            pagina.Nombre,
            pagina.Bio,
            FotoConMedidas.De(pagina.Foto),
            pagina.Instagram,
            pagina.WhatsApp,
            pagina.Sobre,
            FotoConMedidas.De(pagina.FotoSobre),
            pagina.Ubicacion,
            pagina.Horarios,
            MapaDelSitio.De(pagina.Mapa),
            Estudios: pagina.EsDelEstudio ? [] : relacionadas,
            Artistas: pagina.EsDelEstudio ? relacionadas : []);
    }

    public async Task<Pagina<PublicacionDelSitio>?> ListarPublicacionesAsync(
        DireccionPublica direccion,
        FiltroPublicacionesDelSitio filtro,
        CancellationToken cancellationToken)
    {
        var consulta = await PublicadasDeAsync(direccion, cancellationToken);

        if (consulta is null)
            return null;

        consulta = consulta.Where(p => p.Tipo == filtro.Tipo);

        var total = await consulta.CountAsync(cancellationToken);
        var conTexto = filtro.Tipo == TipoPublicacion.Blog;

        // RN-BLG-13: primero las fijadas y después de la publicada más recientemente a la más vieja. El Id desempata,
        // para que el «Ver más» no repita ni saltee publicaciones con la misma fecha.
        var filas = await consulta
            .OrderByDescending(p => p.Destacada)
            .ThenByDescending(p => p.PublicadaEn)
            .ThenBy(p => p.Id)
            .Skip(filtro.Paginacion.Saltear)
            .Take(filtro.Paginacion.TamanioPagina)
            .Select(p => new
            {
                p.Id,
                p.Titulo,
                p.PublicadaEn,
                p.Destacada,
                Visitas = Contadores.Where(c => c.PublicacionId == p.Id).Select(c => c.Cantidad).FirstOrDefault(),
                Descripcion = conTexto ? p.Descripcion : null,
                Portada = p.Fotos
                    .OrderBy(f => f.Orden)
                    .Select(f => new FotoConMedidas(f.Id, f.Ancho, f.Alto))
                    .FirstOrDefault(),
            })
            .ToListAsync(cancellationToken);

        // Una publicada tiene siempre fecha de publicación y al menos una foto (RN-BLG-04).
        var items = filas
            .Select(f => new PublicacionDelSitio(
                f.Id,
                f.Titulo,
                f.PublicadaEn!.Value,
                f.Destacada,
                f.Visitas,
                Extracto(f.Descripcion, filtro.LargoExtracto),
                f.Portada!))
            .ToList();

        return new Pagina<PublicacionDelSitio>(
            items, filtro.Paginacion.NumeroPagina, filtro.Paginacion.TamanioPagina, total);
    }

    public async Task<PublicacionDelSitioDetalle?> ObtenerPublicacionAsync(
        DireccionPublica direccion,
        Guid id,
        CancellationToken cancellationToken)
    {
        var consulta = await PublicadasDeAsync(direccion, cancellationToken);

        if (consulta is null)
            return null;

        var fila = await consulta
            .Where(p => p.Id == id)
            .Select(p => new
            {
                p.Id,
                p.Tipo,
                p.Titulo,
                p.Descripcion,
                p.PublicadaEn,
                Visitas = Contadores.Where(c => c.PublicacionId == p.Id).Select(c => c.Cantidad).FirstOrDefault(),
                Fotos = p.Fotos
                    .OrderBy(f => f.Orden)
                    .Select(f => new FotoConMedidas(f.Id, f.Ancho, f.Alto))
                    .ToList(),
                Tatuadores = p.Creditos.Select(c => c.UsuarioId).ToList(),
            })
            // Fotos y créditos son pocos: una sola consulta trae todo del mismo momento.
            .AsSingleQuery()
            .FirstOrDefaultAsync(cancellationToken);

        if (fila is null)
            return null;

        var tatuadores = await EnlacesAsync(
            await _vinculos.EspaciosPropiosAsync(fila.Tatuadores, cancellationToken), cancellationToken);

        return new PublicacionDelSitioDetalle(
            fila.Id,
            fila.Tipo,
            fila.Titulo,
            fila.Descripcion,
            fila.PublicadaEn!.Value,
            fila.Visitas,
            fila.Fotos,
            tatuadores);
    }

    public async Task<LugarVisita?> UbicarVisitaAsync(
        DireccionPublica direccion,
        Guid? publicacionId,
        CancellationToken cancellationToken)
    {
        if (publicacionId is { } id
            && (await PublicadasDeAsync(direccion, cancellationToken) is not { } publicadas
                || !await publicadas.AnyAsync(p => p.Id == id, cancellationToken)))
            return null;

        return await PaginasVisibles
            .Where(p => p.Direccion == direccion)
            .Select(p => new LugarVisita(p.EstudioId, p.Id))
            .FirstOrDefaultAsync(cancellationToken);
    }

    public async Task<UbicacionFoto?> UbicarFotoAsync(Guid fotoId, CancellationToken cancellationToken)
    {
        // De una publicación Publicada cuya página se ve (RN-BLG-12).
        var paginasVisibles = PaginasVisibles;
        var deUnaPublicacion = await _db.Publicaciones
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .Where(p => p.Estado == EstadoPublicacion.Publicada && p.Fotos.Any(f => f.Id == fotoId))
            .Where(p => paginasVisibles.Any(pagina => pagina.EstudioId == p.EstudioId))
            .Select(p => (Guid?)p.EstudioId)
            .FirstOrDefaultAsync(cancellationToken);

        if (deUnaPublicacion is { } estudioDeLaPublicacion)
            return new UbicacionFoto(estudioDeLaPublicacion, EsDePagina: false);

        // O la foto o logo, o la de «Sobre», de una página visible (R-16).
        var deUnaPagina = await PaginasVisibles
            .Where(p => p.Foto!.Id == fotoId || p.FotoSobre!.Id == fotoId)
            .Select(p => (Guid?)p.EstudioId)
            .FirstOrDefaultAsync(cancellationToken);

        return deUnaPagina is { } estudioDeLaPagina ? new UbicacionFoto(estudioDeLaPagina, EsDePagina: true) : null;
    }

    public async Task<IReadOnlyList<EntradaSitemap>> ListarParaSitemapAsync(CancellationToken cancellationToken)
    {
        // El sitemap es la lista pública de lo que se ve, así que junta a todos los estudios: como el resto de esta
        // clase, saltea solo el filtro por estudio y deja afuera lo oculto (ConsultasDelSitioTests).
        var paginas = await PaginasVisibles
            .OrderBy(p => p.Direccion)
            .Select(p => new { p.EstudioId, p.Direccion, p.ActualizadaEn })
            .ToListAsync(cancellationToken);

        var paginasVisibles = PaginasVisibles;
        var publicaciones = await _db.Publicaciones
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .AsNoTracking()
            .Where(p => p.Estado == EstadoPublicacion.Publicada)
            .Where(p => paginasVisibles.Any(pagina => pagina.EstudioId == p.EstudioId))
            .Select(p => new { p.Id, p.EstudioId, p.ActualizadaEn })
            .ToListAsync(cancellationToken);

        // Cada publicación va en la página de su espacio (RN-BLG-12). Las visibles son pocas: el cruce se hace acá.
        var direcciones = paginas.ToDictionary(p => p.EstudioId, p => p.Direccion.Valor);

        return
        [
            .. paginas.Select(p => new EntradaSitemap(p.Direccion.Valor, p.ActualizadaEn)),
            // Si la página se ocultó entre las dos consultas, sus publicaciones quedan afuera.
            .. publicaciones
                .Where(p => direcciones.ContainsKey(p.EstudioId))
                .Select(p => new EntradaSitemap($"{direcciones[p.EstudioId]}/publicaciones/{p.Id}", p.ActualizadaEn))
                .OrderBy(e => e.Ruta, StringComparer.Ordinal),
        ];
    }

    /// <summary>
    /// El comienzo del texto, cortado en el último espacio antes del largo pedido y con «…» si sigue. Va sin las marcas
    /// de la negrita y la cursiva (D-72): el corte podría dejar una abierta, y se verían los asteriscos.
    /// </summary>
    internal static string? Extracto(string? texto, int largo)
    {
        if (texto is null)
            return null;

        texto = FormatoTexto.SinMarcas(texto);

        if (texto.Length <= largo)
            return texto;

        var corte = texto.LastIndexOf(' ', largo);

        // Sin espacios cerca (una palabra larguísima o un link), se corta en el largo justo.
        if (corte < largo / 2)
            corte = largo;

        return texto[..corte].TrimEnd() + "…";
    }

    /// <summary>
    /// Los links a las páginas de esos espacios, por nombre. La que está oculta o sin crear no sale: el nombre público de
    /// un tatuador es el de su página, no el de su cuenta (D-82).
    /// </summary>
    private async Task<IReadOnlyList<EnlacePagina>> EnlacesAsync(
        IReadOnlyList<Guid> espacios,
        CancellationToken cancellationToken)
    {
        if (espacios.Count == 0)
            return [];

        var paginas = await PaginasVisibles
            .Where(p => espacios.Contains(p.EstudioId))
            .OrderBy(p => p.Nombre)
            .Select(p => new { p.Direccion, p.Nombre, p.Foto })
            .ToListAsync(cancellationToken);

        return [.. paginas.Select(p => new EnlacePagina(p.Direccion.Valor, p.Nombre, FotoConMedidas.De(p.Foto)))];
    }

    /// <summary>
    /// Las publicaciones Publicadas de la página con esa dirección, o null si la página no existe o no se ve. Son las del
    /// espacio de la página, que tiene una sola (RN-BLG-12, D-79).
    /// </summary>
    private async Task<IQueryable<Publicacion>?> PublicadasDeAsync(
        DireccionPublica direccion,
        CancellationToken cancellationToken)
    {
        var estudioId = await PaginasVisibles
            .Where(p => p.Direccion == direccion)
            .Select(p => (Guid?)p.EstudioId)
            .FirstOrDefaultAsync(cancellationToken);

        if (estudioId is null)
            return null;

        return _db.Publicaciones
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .AsNoTracking()
            .Where(p => p.EstudioId == estudioId && p.Estado == EstadoPublicacion.Publicada);
    }
}
