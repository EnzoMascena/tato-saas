using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Tato.Application.Portfolio;

namespace Tato.Infrastructure.Portfolio;

/// <summary>
/// Borra las visitas de más de 6 meses al arrancar la API y una vez por día (D-77). Con varias instancias corre en cada
/// una, y no pasa nada: la segunda no encuentra qué borrar.
/// </summary>
internal sealed partial class BorrarVisitasViejas : BackgroundService
{
    private readonly IServiceScopeFactory _alcances;
    private readonly TimeProvider _reloj;
    private readonly OpcionesVisitas _opciones;
    private readonly ILogger<BorrarVisitasViejas> _registro;

    public BorrarVisitasViejas(
        IServiceScopeFactory alcances,
        TimeProvider reloj,
        IOptions<OpcionesVisitas> opciones,
        ILogger<BorrarVisitasViejas> registro)
    {
        _alcances = alcances;
        _reloj = reloj;
        _opciones = opciones.Value;
        _registro = registro;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var diario = new PeriodicTimer(TimeSpan.FromDays(1), _reloj);

        do
        {
            try
            {
                await using var alcance = _alcances.CreateAsyncScope();
                var borradas = await alcance.ServiceProvider.GetRequiredService<IRepositorioVisitas>()
                    .BorrarAnterioresAsync(_reloj.GetUtcNow().AddMonths(-_opciones.MesesGuardadas), stoppingToken);

                if (borradas > 0)
                    AnotarBorradas(borradas);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                // Una excepción acá apagaría la API entera. Si la base no responde, se reintenta al día siguiente.
                AnotarFalla(ex);
            }
        }
        while (await diario.WaitForNextTickAsync(stoppingToken));
    }

    [LoggerMessage(Level = LogLevel.Information, Message = "Se borraron {Cantidad} visitas viejas.")]
    private partial void AnotarBorradas(int cantidad);

    [LoggerMessage(Level = LogLevel.Error, Message = "No se pudieron borrar las visitas viejas.")]
    private partial void AnotarFalla(Exception ex);
}
