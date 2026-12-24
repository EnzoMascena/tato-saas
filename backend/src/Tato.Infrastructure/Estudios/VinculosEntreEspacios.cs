using Microsoft.EntityFrameworkCore;
using Tato.Application.Estudios;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Persistencia;

namespace Tato.Infrastructure.Estudios;

/// <summary>
/// Implementación de <see cref="IVinculosEntreEspacios"/> con EF Core. En el sitio no hay sesión, y un vínculo cruza dos
/// espacios: se saltea el filtro por estudio (D-42) a propósito, y solo salen Ids. CreditosDelSitioTests prueba que no se
/// vea nada de más.
/// </summary>
internal sealed class VinculosEntreEspacios : IVinculosEntreEspacios
{
    private readonly TatoDbContext _db;

    public VinculosEntreEspacios(TatoDbContext db)
    {
        _db = db;
    }

    private IQueryable<Integrante> Integrantes =>
        _db.Integrantes.IgnoreQueryFilters([TatoDbContext.FiltroEstudio]).AsNoTracking();

    /// <summary>
    /// Los que se sumaron a un estudio y siguen en él.
    /// </summary>
    private IQueryable<Integrante> Sumados => Integrantes.Where(i => i.Roles == Rol.Tatuador && i.SeFueEn == null);

    /// <summary>
    /// Cada cuenta en su propio espacio, el único donde no es Tatuador (D-81).
    /// </summary>
    private IQueryable<Integrante> EnLoSuyo => Integrantes.Where(i => i.Roles != Rol.Tatuador);

    public async Task<IReadOnlyList<Guid>> TatuadoresDelEstudioAsync(
        Guid estudioId,
        CancellationToken cancellationToken) =>
        await (
            from sumado in Sumados
            join suyo in EnLoSuyo on sumado.UsuarioId equals suyo.UsuarioId
            where sumado.EstudioId == estudioId
            select suyo.EstudioId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> EstudiosDelTatuadorAsync(
        Guid espacioId,
        CancellationToken cancellationToken) =>
        await (
            from suyo in EnLoSuyo
            join sumado in Sumados on suyo.UsuarioId equals sumado.UsuarioId
            where suyo.EstudioId == espacioId
            select sumado.EstudioId)
            .ToListAsync(cancellationToken);

    public async Task<IReadOnlyList<Guid>> EspaciosPropiosAsync(
        IReadOnlyCollection<Guid> usuarioIds,
        CancellationToken cancellationToken) =>
        await EnLoSuyo
            .Where(i => usuarioIds.Contains(i.UsuarioId))
            .Select(i => i.EstudioId)
            .ToListAsync(cancellationToken);
}
