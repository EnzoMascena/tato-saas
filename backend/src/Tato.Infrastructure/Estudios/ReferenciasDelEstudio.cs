using Microsoft.EntityFrameworkCore;
using Tato.Application.Estudios;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Persistencia;

namespace Tato.Infrastructure.Estudios;

/// <summary>
/// Implementación de <see cref="IReferenciasDelEstudio"/>. El filtro por estudio del DbContext (D-42) hace que
/// un Id de otro estudio no se encuentre.
/// </summary>
internal sealed class ReferenciasDelEstudio : IReferenciasDelEstudio
{
    private readonly TatoDbContext _db;
    private readonly IEstudioActual _estudioActual;

    public ReferenciasDelEstudio(TatoDbContext db, IEstudioActual estudioActual)
    {
        _db = db;
        _estudioActual = estudioActual;
    }

    public Task<bool> EstiloDisponibleAsync(Guid estiloId, CancellationToken cancellationToken) =>
        _db.Estilos.AnyAsync(e => e.Id == estiloId && e.Activo, cancellationToken);

    public Task<bool> ZonaCuerpoDisponibleAsync(Guid zonaCuerpoId, CancellationToken cancellationToken) =>
        _db.ZonasCuerpo.AnyAsync(z => z.Id == zonaCuerpoId && z.Activo, cancellationToken);

    public async Task<bool> SonTatuadoresDelEstudioAsync(
        IReadOnlyCollection<Guid> usuarioIds,
        CancellationToken cancellationToken) =>
        await _db.Integrantes.CountAsync(
            i => usuarioIds.Contains(i.UsuarioId) && i.Roles == Rol.Tatuador && i.SeFueEn == null, cancellationToken)
        == usuarioIds.Distinct().Count();

    public async Task<IReadOnlyDictionary<Guid, string>> NombresAsync(
        IReadOnlyCollection<Guid> usuarioIds,
        CancellationToken cancellationToken) =>
        await _db.Usuarios
            .Where(u => usuarioIds.Contains(u.Id))
            .ToDictionaryAsync(u => u.Id, u => u.Nombre, cancellationToken);

    public async Task<int> MaxFotosPorPublicacionAsync(CancellationToken cancellationToken)
    {
        // Estudios no tiene filtro por estudio (cada fila es un estudio): se filtra con el de la sesión.
        var estudioId = _estudioActual.EstudioId
            ?? throw new InvalidOperationException("No hay un estudio en la sesión.");

        return await _db.Estudios
            .Where(e => e.Id == estudioId)
            .Select(e => e.MaxFotosPorPublicacion)
            .SingleAsync(cancellationToken);
    }
}
