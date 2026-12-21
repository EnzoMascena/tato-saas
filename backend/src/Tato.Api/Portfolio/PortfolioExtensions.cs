using System.Threading.RateLimiting;
using Microsoft.AspNetCore.OutputCaching;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.Extensions.Options;
using Tato.Application.Portfolio;
using Tato.Infrastructure.Portfolio;

namespace Tato.Api.Portfolio;

/// <summary>
/// Registra los casos de uso del módulo Portfolio (doc 06, 3.2) y la configuración del sitio público.
/// </summary>
public static class PortfolioExtensions
{
    public static IServiceCollection AddPortfolio(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddScoped<CrearPublicacion>();
        services.AddScoped<EditarPublicacion>();
        services.AddScoped<AccionesPublicacion>();
        services.AddScoped<EliminarPublicacion>();
        services.AddScoped<SubirFoto>();
        services.AddScoped<LeerFoto>();
        services.AddScoped<AccionesFotos>();
        services.AddScoped<CrearPagina>();
        services.AddScoped<AccionesPagina>();
        services.AddScoped<MisPaginas>();
        services.AddScoped<SubirFotoPagina>();
        services.AddScoped<LeerFotoDelSitio>();
        services.AddScoped<LeerFotoVistaPrevia>();
        services.AddScoped<RegistrarVisita>();

        // Con una configuración imposible, la API no levanta (D-34).
        services.AddOptions<OpcionesSitio>()
            .Bind(configuration.GetSection(OpcionesSitio.Seccion))
            .Validate(
                o => o.SegundosCacheDatos > 0 && o.SegundosCacheFotos > 0,
                "Los tiempos de caché del sitio tienen que ser mayores a 0.")
            .Validate(o => o.LargoExtracto > 0, "El largo del extracto tiene que ser mayor a 0.")
            .ValidateOnStart();

        // Caché de salida en memoria para el sitio (D-57). Vence con el mismo tiempo que el navegador, pero cualquier
        // cambio desde el panel la vacía antes (InvalidarCacheSitio).
        services.AddOutputCache();
        services.AddOptions<OutputCacheOptions>()
            .Configure<IOptions<OpcionesSitio>>((cache, sitio) => cache.AddPolicy(
                SitioController.PoliticaCache,
                politica => politica
                    .Expire(TimeSpan.FromSeconds(sitio.Value.SegundosCacheDatos))
                    .Tag(SitioController.EtiquetaCache)));

        // El número de visitas es público: el límite frena a quien quiera inflarlo con un script (RN-BLG-14).
        services.AddOptions<RateLimiterOptions>()
            .Configure<IOptions<OpcionesVisitas>>((limites, visitas) => limites.AddPolicy(
                SitioController.PoliticaVisitas,
                contexto => RateLimitPartition.GetFixedWindowLimiter(
                    contexto.Connection.RemoteIpAddress?.ToString() ?? "desconocida",
                    _ => new FixedWindowRateLimiterOptions
                    {
                        PermitLimit = visitas.Value.MaximoPorMinuto,
                        Window = TimeSpan.FromMinutes(1),
                    })));

        return services;
    }
}
