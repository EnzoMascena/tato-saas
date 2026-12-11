using Microsoft.Extensions.Diagnostics.HealthChecks;
using Tato.Infrastructure.Persistencia;

namespace Tato.Api.Comun;

/// <summary>
/// El chequeo de GET /api/salud, para el monitor externo (D-44): la API está sana si llega a la base. Si no llega,
/// responde 503 sin detalles; el motivo queda en el log.
/// </summary>
internal sealed class SaludBaseDeDatos(TatoDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default) =>
        await db.Database.CanConnectAsync(cancellationToken)
            ? HealthCheckResult.Healthy()
            : HealthCheckResult.Unhealthy();
}
