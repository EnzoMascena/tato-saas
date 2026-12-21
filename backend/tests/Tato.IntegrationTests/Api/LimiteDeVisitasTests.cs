using System.Net;
using System.Net.Http.Json;

namespace Tato.IntegrationTests.Api;

/// <summary>
/// El límite de visitas por IP (RN-BLG-14), en su propia clase: gasta los 60 pedidos del minuto.
/// </summary>
public sealed class LimiteDeVisitasTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _api;

    public LimiteDeVisitasTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task PasadasLas60PorMinuto_Responde429()
    {
        using var cliente = _api.CrearCliente();
        cliente.DefaultRequestHeaders.TryAddWithoutValidation("User-Agent", "Mozilla/5.0 (Windows NT 10.0) Chrome/131.0");
        var estados = new List<HttpStatusCode>();

        for (var i = 0; i < 61; i++)
            estados.Add((await cliente.PostAsJsonAsync("/api/publico/paginas/no-existe/visitas", new { })).StatusCode);

        Assert.All(estados.Take(60), estado => Assert.Equal(HttpStatusCode.NotFound, estado));
        Assert.Equal(HttpStatusCode.TooManyRequests, estados[^1]);
    }
}
