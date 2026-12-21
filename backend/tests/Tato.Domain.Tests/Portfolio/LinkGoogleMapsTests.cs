namespace Tato.Domain.Tests.Portfolio;

using Tato.Domain.Portfolio;
using Xunit;

/// <summary>
/// Los links de Google Maps (D-73, RN-BLG-19). El primero es el largo al que lleva un link real de «Compartir» de un
/// punto marcado a mano.
/// </summary>
public class LinkGoogleMapsTests
{
    [Theory]
    [InlineData(
        "https://www.google.com/maps/search/-34.951616,+-58.000106?entry=tts&g_ep=EgoyMDI2MTIxNi4wIPu8ASoASAFQAw%3D%3D",
        "-34.951616", "-58.000106", null)]
    [InlineData(
        "https://www.google.com/maps/place/Alkimya/@-34.9214,-57.9545,17z/data=!3m1!4b1!4m6!3m5!8m2!3d-34.9215!4d-57.9546",
        "-34.9215", "-57.9546", 17)]
    [InlineData("https://www.google.com/maps/place/La+Plata/@-34.9205,-57.9536,12z", "-34.9205", "-57.9536", 12)]
    [InlineData("https://www.google.com.ar/maps/@-34.92,-57.95,14.2z", "-34.92", "-57.95", 14)]
    [InlineData("https://maps.google.com/?q=-34.92,-57.95", "-34.92", "-57.95", null)]
    [InlineData("https://www.google.com/maps/search/?api=1&query=-34.92%2C-57.95", "-34.92", "-57.95", null)]
    public void LeerLugar_DeUnLinkLargo_DevuelveElPuntoYElZoom(string link, string latitud, string longitud, int? zoom)
    {
        var lugar = LinkGoogleMaps.LeerLugar(new Uri(link));

        Assert.Equal((decimal.Parse(latitud, System.Globalization.CultureInfo.InvariantCulture),
            decimal.Parse(longitud, System.Globalization.CultureInfo.InvariantCulture), zoom), lugar);
    }

    [Theory]
    [InlineData("https://www.google.com/maps/place/Alkimya+Tattoo")]
    [InlineData("https://www.google.com/maps/@-95.1,10,10z")]
    [InlineData("https://maps.app.goo.gl/AohD1tG48APhTdUM8")]
    public void LeerLugar_SinUnPuntoValido_DevuelveNull(string link)
    {
        Assert.Null(LinkGoogleMaps.LeerLugar(new Uri(link)));
    }

    [Theory]
    [InlineData("https://maps.app.goo.gl/AohD1tG48APhTdUM8", true)]
    [InlineData("https://goo.gl/maps/abc123", true)]
    [InlineData("https://www.google.com/maps/place/Alkimya", true)]
    [InlineData("https://www.google.com.ar/maps/@-34.92,-57.95,15z", true)]
    [InlineData("https://maps.google.com/?q=-34.92,-57.95", true)]
    [InlineData("http://maps.app.goo.gl/AohD1tG48APhTdUM8", false)]
    [InlineData("https://goo.gl/abc123", false)]
    [InlineData("https://www.google.com/search?q=alkimya", false)]
    [InlineData("https://google.com.otro.com/maps", false)]
    [InlineData("https://maps.app.goo.gl.otro.com/abc", false)]
    [InlineData("https://otro.com/maps/place/Alkimya", false)]
    [InlineData("javascript:alert(1)", false)]
    public void EsDeGoogleMaps(string link, bool esperado)
    {
        Assert.Equal(esperado, LinkGoogleMaps.EsDeGoogleMaps(new Uri(link)));
    }

    [Fact]
    public void UbicacionEnMapa_SinZoom_UsaElDePorDefecto()
    {
        var mapa = UbicacionEnMapa.Crear(" https://maps.app.goo.gl/AohD1tG48APhTdUM8 ", -34.951616m, -58.000106m, null);

        Assert.Equal("https://maps.app.goo.gl/AohD1tG48APhTdUM8", mapa.Link);
        Assert.Equal(UbicacionEnMapa.ZoomPorDefecto, mapa.Zoom);
    }

    [Theory]
    [InlineData("https://otro.com/maps", 0, 0)]
    [InlineData("https://maps.app.goo.gl/abc", 91, 0)]
    [InlineData("https://maps.app.goo.gl/abc", 0, -181)]
    public void UbicacionEnMapa_ConDatosQueNoSirven_LanzaArgumentException(string link, int latitud, int longitud)
    {
        Assert.ThrowsAny<ArgumentException>(() => UbicacionEnMapa.Crear(link, latitud, longitud, null));
    }
}
