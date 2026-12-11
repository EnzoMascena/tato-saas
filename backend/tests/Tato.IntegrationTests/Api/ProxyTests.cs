using System.Net;
using Microsoft.AspNetCore.Http;

namespace Tato.IntegrationTests.Api;

/// <summary>
/// La IP real detrás del proxy (doc 06, 7.3): el límite de 5 logins por minuto se cuenta por visitante, y
/// X-Forwarded-For solo se cree si el pedido viene de una red conocida (en los tests, 10.0.0.0/8).
/// </summary>
public sealed class ProxyTests : IClassFixture<ApiFixture>
{
    private const int LimiteLogin = 5;

    private readonly ApiFixture _api;

    public ProxyTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Login_DesdeUnProxyConocido_CuentaLosIntentosPorLaIpReal()
    {
        for (var i = 0; i < LimiteLogin; i++)
            Assert.NotEqual(StatusCodes.Status429TooManyRequests, await LoginAsync("10.0.0.2", "203.0.113.1"));

        Assert.Equal(StatusCodes.Status429TooManyRequests, await LoginAsync("10.0.0.2", "203.0.113.1"));

        // Otro visitante, por el mismo proxy, tiene sus propios intentos.
        Assert.NotEqual(StatusCodes.Status429TooManyRequests, await LoginAsync("10.0.0.2", "203.0.113.2"));
    }

    [Fact]
    public async Task Login_DesdeUnProxyDesconocido_IgnoraElEncabezado()
    {
        // Cada pedido dice venir de otra IP, pero llega de una red desconocida: cuentan todos juntos.
        for (var i = 0; i < LimiteLogin; i++)
            Assert.NotEqual(
                StatusCodes.Status429TooManyRequests, await LoginAsync("198.51.100.7", $"203.0.113.{10 + i}"));

        Assert.Equal(StatusCodes.Status429TooManyRequests, await LoginAsync("198.51.100.7", "203.0.113.99"));
    }

    /// <summary>
    /// Un intento de login que llega desde <paramref name="ipProxy"/> y dice venir de <paramref name="ipVisitante"/>.
    /// Sin token antiforgery responde 400, pero el límite de intentos se aplica antes.
    /// </summary>
    private async Task<int> LoginAsync(string ipProxy, string ipVisitante)
    {
        var contexto = await _api.Servidor.SendAsync(c =>
        {
            c.Request.Method = HttpMethods.Post;
            c.Request.Scheme = "https";
            c.Request.Path = "/api/auth/login";
            c.Connection.RemoteIpAddress = IPAddress.Parse(ipProxy);
            c.Request.Headers["X-Forwarded-For"] = ipVisitante;
        });

        return contexto.Response.StatusCode;
    }
}
