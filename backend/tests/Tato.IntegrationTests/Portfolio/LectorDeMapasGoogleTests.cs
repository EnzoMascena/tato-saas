using System.Net;
using Tato.Infrastructure.Portfolio;

namespace Tato.IntegrationTests.Portfolio;

/// <summary>
/// Seguir los links cortos de Google Maps (D-73), con Google simulado: los tests no salen a internet. El primer caso
/// es el salto real que da un link de «Compartir».
/// </summary>
public sealed class LectorDeMapasGoogleTests
{
    private const string Corto = "https://maps.app.goo.gl/AohD1tG48APhTdUM8";
    private const string Largo = "https://www.google.com/maps/search/-34.951616,+-58.000106?entry=tts";

    [Fact]
    public async Task LinkCorto_LoSigueYGuardaElCortoConElLugarDelLargo()
    {
        var google = new GoogleFalso { [Corto] = Redirigir(Largo) };

        var mapa = await new LectorDeMapasGoogle(google.Cliente()).LeerAsync(Corto, CancellationToken.None);

        Assert.NotNull(mapa);
        Assert.Equal(Corto, mapa.Link);
        Assert.Equal((-34.951616m, -58.000106m), (mapa.Latitud, mapa.Longitud));
        Assert.Equal([Corto], google.Pedidos);
    }

    [Fact]
    public async Task LinkLargo_LoLeeSinPedirleNadaAGoogle()
    {
        var google = new GoogleFalso();

        var mapa = await new LectorDeMapasGoogle(google.Cliente()).LeerAsync(
            "https://www.google.com/maps/place/La+Plata/@-34.9205,-57.9536,12z", CancellationToken.None);

        Assert.Equal(12, mapa?.Zoom);
        Assert.Empty(google.Pedidos);
    }

    [Theory]
    [InlineData("https://otro.com/maps/search/-34.95,-58.00")]
    [InlineData("http://www.google.com/maps/search/-34.95,-58.00")]
    public async Task UnSaltoFueraDeGoogleMaps_NoLoSigue(string destino)
    {
        var google = new GoogleFalso { [Corto] = Redirigir(destino) };

        Assert.Null(await new LectorDeMapasGoogle(google.Cliente()).LeerAsync(Corto, CancellationToken.None));
        Assert.Equal([Corto], google.Pedidos);
    }

    [Fact]
    public async Task MasDeTresSaltos_NoSigue()
    {
        var google = new GoogleFalso();

        for (var i = 0; i < 4; i++)
            google[$"https://maps.app.goo.gl/salto{i}"] = Redirigir($"https://maps.app.goo.gl/salto{i + 1}");

        Assert.Null(await new LectorDeMapasGoogle(google.Cliente()).LeerAsync(
            "https://maps.app.goo.gl/salto0", CancellationToken.None));
        Assert.Equal(3, google.Pedidos.Count);
    }

    [Theory]
    [InlineData("https://otro.com/maps")]
    [InlineData("no es un link")]
    [InlineData("https://www.google.com/maps/place/Alkimya+Tattoo")]
    public async Task UnLinkQueNoSirve_DevuelveNullSinPedirNada(string link)
    {
        var google = new GoogleFalso();

        Assert.Null(await new LectorDeMapasGoogle(google.Cliente()).LeerAsync(link, CancellationToken.None));
        Assert.Empty(google.Pedidos);
    }

    [Fact]
    public async Task SinRespuestaDeGoogle_DevuelveNull()
    {
        // Sin una respuesta cargada, GoogleFalso hace lo que el HttpClient cuando se cumple la espera.
        var google = new GoogleFalso();

        Assert.Null(await new LectorDeMapasGoogle(google.Cliente()).LeerAsync(Corto, CancellationToken.None));
    }

    private static HttpResponseMessage Redirigir(string destino) =>
        new(HttpStatusCode.Found) { Headers = { Location = new Uri(destino) } };

    /// <summary>
    /// Responde lo cargado para cada dirección y anota los pedidos. Lo que no tiene cargado, tarda demasiado.
    /// </summary>
    private sealed class GoogleFalso : HttpMessageHandler
    {
        private readonly Dictionary<string, HttpResponseMessage> _respuestas = [];

        public List<string> Pedidos { get; } = [];

        public HttpResponseMessage this[string url]
        {
            set => _respuestas[url] = value;
        }

        public HttpClient Cliente() => new(this);

        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var url = request.RequestUri!.ToString();
            Pedidos.Add(url);

            return _respuestas.TryGetValue(url, out var respuesta)
                ? Task.FromResult(respuesta)
                : throw new TaskCanceledException("Google tardó demasiado.");
        }
    }
}
