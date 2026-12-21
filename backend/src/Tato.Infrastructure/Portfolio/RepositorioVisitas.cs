using Microsoft.EntityFrameworkCore;
using Tato.Application.Portfolio;
using Tato.Domain.Portfolio;
using Tato.Infrastructure.Persistencia;

namespace Tato.Infrastructure.Portfolio;

/// <summary>
/// Las visitas contra SQL Server (D-77).
/// </summary>
internal sealed class RepositorioVisitas : IRepositorioVisitas
{
    private readonly TatoDbContext _db;

    public RepositorioVisitas(TatoDbContext db)
    {
        _db = db;
    }

    /// <summary>
    /// En SQL y no con SaveChanges: el contador lo suma la base, así dos visitas a la vez no se pisan. UPDLOCK y
    /// SERIALIZABLE hacen que la segunda espere si las dos son la primera de esa publicación. El estudio es el de la
    /// página que se visitó, y no el de la sesión: un visitante no tiene, y si la tiene puede ser de otro estudio (D-42).
    /// </summary>
    public Task RegistrarAsync(Visita visita, CancellationToken cancellationToken) =>
        _db.Database.ExecuteSqlAsync(
            $"""
            SET XACT_ABORT ON;
            BEGIN TRANSACTION;

            INSERT INTO Visitas (EstudioId, PaginaId, PublicacionId, FechaHora, Pais, Origen)
            VALUES ({visita.EstudioId}, {visita.PaginaId}, {visita.PublicacionId}, {visita.FechaHora}, {visita.Pais}, {(int)visita.Origen});

            IF {visita.PublicacionId} IS NOT NULL
            BEGIN
                UPDATE ContadoresVisitas WITH (UPDLOCK, SERIALIZABLE)
                SET Cantidad = Cantidad + 1
                WHERE PublicacionId = {visita.PublicacionId};

                IF @@ROWCOUNT = 0
                    INSERT INTO ContadoresVisitas (PublicacionId, EstudioId, Cantidad)
                    VALUES ({visita.PublicacionId}, {visita.EstudioId}, 1);
            END;

            COMMIT;
            """,
            cancellationToken);

    /// <summary>
    /// El borrado es de toda la plataforma y corre sin sesión: saltea a propósito el filtro por estudio, y solo ese.
    /// </summary>
    public Task<int> BorrarAnterioresAsync(DateTimeOffset limite, CancellationToken cancellationToken) =>
        _db.Visitas
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .Where(v => v.FechaHora < limite)
            .ExecuteDeleteAsync(cancellationToken);
}
