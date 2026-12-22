using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Tato.Application.Estudios;
using Tato.Domain.Comun;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Persistencia;

namespace Tato.Infrastructure.Estudios;

/// <summary>
/// Implementación de <see cref="IRepositorioEstudiosDelTatuador"/> con EF Core. La sesión es la del espacio del
/// tatuador, así que lo de un estudio se abre con un contexto propio, limitado a ese estudio (D-81).
/// </summary>
internal sealed class RepositorioEstudiosDelTatuador : IRepositorioEstudiosDelTatuador
{
    private readonly TatoDbContext _db;
    private readonly DbContextOptions<TatoDbContext> _opciones;

    public RepositorioEstudiosDelTatuador(TatoDbContext db, DbContextOptions<TatoDbContext> opciones)
    {
        _db = db;
        _opciones = opciones;
    }

    public Task<Invitacion?> LeerInvitacionAsync(string huellaCodigo, CancellationToken cancellationToken) =>
        // La invitación es de un estudio, y quien la abre está en su propio espacio: se busca en todos, a propósito,
        // solo por la huella del código, que nadie puede adivinar. Es solo para leer (D-81).
        _db.Invitaciones
            .IgnoreQueryFilters([TatoDbContext.FiltroEstudio])
            .AsNoTracking()
            .SingleOrDefaultAsync(i => i.HuellaCodigo == huellaCodigo, cancellationToken);

    public Task<Estudio?> ObtenerEstudioAsync(Guid estudioId, CancellationToken cancellationToken) =>
        _db.Estudios.AsNoTracking().SingleOrDefaultAsync(e => e.Id == estudioId, cancellationToken);

    public IEstudioAjeno EnElEstudio(Guid estudioId) => new EstudioAjeno(_opciones, estudioId);
}

/// <summary>
/// Un estudio que no es el de la sesión (D-81). Tiene su propio contexto, con ese estudio en lugar del de la sesión:
/// el filtro solo deja ver lo de ese estudio, y SaveChanges no deja guardar nada de otro (D-42).
/// </summary>
internal sealed class EstudioAjeno : IEstudioAjeno
{
    /// <summary>
    /// Errores de SQL Server por un valor repetido en un índice único (2601) o en una clave (2627).
    /// </summary>
    private const int IndiceUnicoRepetido = 2601;
    private const int ClaveRepetida = 2627;

    private readonly TatoDbContext _db;

    public EstudioAjeno(DbContextOptions<TatoDbContext> opciones, Guid estudioId)
    {
        _db = new TatoDbContext(opciones, new EstudioFijo(estudioId));
    }

    public Task<Invitacion?> ObtenerInvitacionAsync(string huellaCodigo, CancellationToken cancellationToken) =>
        _db.Invitaciones.SingleOrDefaultAsync(i => i.HuellaCodigo == huellaCodigo, cancellationToken);

    public Task<Integrante?> ObtenerIntegranteAsync(Guid usuarioId, CancellationToken cancellationToken) =>
        _db.Integrantes.SingleOrDefaultAsync(i => i.UsuarioId == usuarioId, cancellationToken);

    public void Agregar(Integrante integrante) => _db.Integrantes.Add(integrante);

    public async Task GuardarCambiosAsync(CancellationToken cancellationToken)
    {
        try
        {
            await _db.SaveChangesAsync(cancellationToken);
        }
        catch (DbUpdateException excepcion) when (OtroLaUsoAntes(excepcion))
        {
            // Dos pedidos con el mismo link a la vez: el segundo encuentra la invitación ya usada, o al tatuador ya
            // sumado por el primero (RN-BLG-16).
            throw new ReglaDeNegocioException(
                "RN-BLG-16", "Esta invitación ya se usó. Pedile al estudio otro link.");
        }
    }

    public ValueTask DisposeAsync() => _db.DisposeAsync();

    private static bool OtroLaUsoAntes(DbUpdateException excepcion) =>
        excepcion is DbUpdateConcurrencyException
        || excepcion.InnerException is SqlException
        {
            Number: IndiceUnicoRepetido or ClaveRepetida,
        };

    /// <summary>
    /// El estudio abierto, en lugar del de la sesión.
    /// </summary>
    private sealed record EstudioFijo(Guid? EstudioId) : IEstudioActual;
}
