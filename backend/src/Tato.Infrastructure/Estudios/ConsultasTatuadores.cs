using Microsoft.EntityFrameworkCore;
using Tato.Application.Estudios;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Persistencia;

namespace Tato.Infrastructure.Estudios;

/// <summary>
/// Implementación de <see cref="IConsultasTatuadores"/> con EF Core. Con el filtro por estudio (D-42), los integrantes
/// son los del estudio de la sesión, y los usuarios, solo los que están o estuvieron en él.
/// </summary>
internal sealed class ConsultasTatuadores : IConsultasTatuadores
{
    private readonly TatoDbContext _db;

    public ConsultasTatuadores(TatoDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<TatuadorDelEstudio>> ListarAsync(CancellationToken cancellationToken) =>
        await (
            from i in _db.Integrantes.AsNoTracking()
            join u in _db.Usuarios.AsNoTracking() on i.UsuarioId equals u.Id
            where i.Roles == Rol.Tatuador && i.SeFueEn == null
            orderby u.Nombre
            select new TatuadorDelEstudio(u.Id, u.Nombre, i.SeSumoEn))
            .ToListAsync(cancellationToken);
}
