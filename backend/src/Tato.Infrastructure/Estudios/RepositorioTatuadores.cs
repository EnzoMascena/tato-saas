using Microsoft.EntityFrameworkCore;
using Tato.Application.Estudios;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Persistencia;

namespace Tato.Infrastructure.Estudios;

/// <summary>
/// Implementación de <see cref="IRepositorioTatuadores"/> con EF Core. El filtro por estudio (D-42) limita los
/// integrantes y las invitaciones al estudio de la sesión.
/// </summary>
internal sealed class RepositorioTatuadores : IRepositorioTatuadores
{
    private readonly TatoDbContext _db;

    public RepositorioTatuadores(TatoDbContext db)
    {
        _db = db;
    }

    public Task<Estudio?> ObtenerEstudioAsync(Guid estudioId, CancellationToken cancellationToken) =>
        _db.Estudios.SingleOrDefaultAsync(e => e.Id == estudioId, cancellationToken);

    public async Task AgregarAsync(Invitacion invitacion, CancellationToken cancellationToken)
    {
        _db.Invitaciones.Add(invitacion);
        await _db.SaveChangesAsync(cancellationToken);
    }

    public Task<Integrante?> ObtenerTatuadorAsync(Guid usuarioId, CancellationToken cancellationToken) =>
        _db.Integrantes.SingleOrDefaultAsync(
            i => i.UsuarioId == usuarioId && i.Roles == Rol.Tatuador && i.SeFueEn == null, cancellationToken);

    public Task GuardarCambiosAsync(CancellationToken cancellationToken) => _db.SaveChangesAsync(cancellationToken);
}
