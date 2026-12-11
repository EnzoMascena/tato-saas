using System.Text.Json.Serialization;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Tato.Api.Comun;
using Tato.Api.Estudios;
using Tato.Api.Portfolio;
using Tato.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

// Los comandos de consola (P-19) no levantan el servidor y usan la consola para pedir los datos:
// se apagan los logs para que no se mezclen con las preguntas.
var esComando = ComandosEstudios.EsComando(args);

if (esComando)
    builder.Logging.ClearProviders();

builder.Services.AddOpenApi(opciones => opciones.AddDocumentTransformer<DocumentarAntiforgery>());

builder.Services.AddControllers(opciones =>
    {
        // Todo POST, PUT, PATCH y DELETE de los controladores exige el token antiforgery (doc 06, 7.1).
        opciones.Filters.Add<ValidarAntiforgery>();

        // Y, si sale bien, vacía la caché del sitio público (D-57).
        opciones.Filters.Add<InvalidarCacheSitio>();
    })
    // Los enums viajan como texto ("Borrador"), no como número: el front no depende del orden del enum.
    .AddJsonOptions(opciones => opciones.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

// El documento de OpenAPI lee estas opciones y no las de AddJsonOptions: sin esto, los enums salen como números.
builder.Services.ConfigureHttpJsonOptions(opciones =>
{
    opciones.SerializerOptions.Converters.Add(new JsonStringEnumConverter());

    // Sin esto, los números salen como «integer o string» y el cliente que genera Orval los tipa como number | string.
    opciones.SerializerOptions.NumberHandling = JsonNumberHandling.Strict;
});

// Errores con formato ProblemDetails (RFC 9457): las excepciones las traduce ManejadorErrores.
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<ManejadorErrores>();

builder.Services.AddInfrastructure(builder.Configuration);
builder.Services.AddAutenticacion();
builder.Services.AddEstudios();
builder.Services.AddPortfolio(builder.Configuration);

// Detrás de Caddy, la IP y el esquema reales llegan en X-Forwarded-For y X-Forwarded-Proto. Solo se les cree a los
// proxies de Proxy:RedesConocidas: si no, cualquiera elegiría su IP y esquivaría el límite de intentos del login.
builder.Services.Configure<ForwardedHeadersOptions>(opciones =>
{
    opciones.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;

    foreach (var red in builder.Configuration.GetSection("Proxy:RedesConocidas").Get<string[]>() ?? [])
        opciones.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(red));
});

builder.Services.AddHealthChecks().AddCheck<SaludBaseDeDatos>("base");

// Las claves que cifran la cookie de sesión, en una carpeta que sobrevive a los despliegues (D-62). En un contenedor,
// sin esto se pierden en cada despliegue y se cierran todas las sesiones. En desarrollo alcanza con el perfil del usuario.
var carpetaClaves = builder.Configuration["DataProtection:CarpetaClaves"];

if (!string.IsNullOrWhiteSpace(carpetaClaves))
    builder.Services.AddDataProtection().PersistKeysToFileSystem(new DirectoryInfo(carpetaClaves));
else if (builder.Environment.IsProduction())
    throw new InvalidOperationException(
        "Falta 'DataProtection:CarpetaClaves'. En producción va en la variable DataProtection__CarpetaClaves.");

var app = builder.Build();

if (esComando)
{
    Environment.ExitCode = await ComandosEstudios.EjecutarAsync(app.Services, args);
    return;
}

// Antes que todo: lo que sigue (HTTPS, antiforgery y el límite del login) tiene que ver la IP y el esquema reales.
app.UseForwardedHeaders();

// Atrapa los errores de todo lo que viene después en el pipeline.
app.UseExceptionHandler();

// Las respuestas de error sin cuerpo (401, 403, 404) también salen como ProblemDetails.
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    // Por la política por defecto todo pide sesión: el documento de OpenAPI se abre explícitamente.
    app.MapOpenApi().AllowAnonymous();
    app.UseSwaggerUI(opciones => opciones.SwaggerEndpoint("/openapi/v1.json", "Tato API"));
}

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.UseRateLimiter();

// Después de la autorización: solo guarda lo que pasó todos los controles, y solo los endpoints con [OutputCache].
app.UseOutputCache();

app.MapControllers();

// Público a propósito: lo consulta el monitor externo, sin sesión. Solo dice Healthy o Unhealthy.
app.MapHealthChecks("/api/salud").AllowAnonymous();

app.Run();
