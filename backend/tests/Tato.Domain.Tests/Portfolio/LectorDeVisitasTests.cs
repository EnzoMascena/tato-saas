namespace Tato.Domain.Tests.Portfolio;

using Tato.Domain.Portfolio;
using Xunit;

/// <summary>
/// Qué se lee de cada visita (D-77, RN-BLG-14): los robots, el origen y el país.
/// </summary>
public class LectorDeVisitasTests
{
    private const string Celular = "Mozilla/5.0 (Linux; Android 14; SM-A546E) AppleWebKit/537.36 Chrome/131.0 Mobile Safari/537.36";
    private const string AppInstagram = "Mozilla/5.0 (iPhone; CPU iPhone OS 18_1 like Mac OS X) AppleWebKit/605.1.15 Mobile/22B83 Instagram 361.0.0.35.82";

    [Theory]
    [InlineData("Mozilla/5.0 (compatible; Googlebot/2.1; +http://www.google.com/bot.html)", true)]
    [InlineData("Mozilla/5.0 AppleWebKit/537.36 (compatible; bingbot/2.0; +http://www.bing.com/bingbot.htm)", true)]
    [InlineData("facebookexternalhit/1.1", true)]
    [InlineData("WhatsApp/2.23.20.0", true)]
    [InlineData("Mozilla/5.0 (X11; Linux x86_64) HeadlessChrome/131.0.0.0 Safari/537.36", true)]
    [InlineData("", true)]
    [InlineData(null, true)]
    [InlineData(Celular, false)]
    [InlineData(AppInstagram, false)]
    [InlineData("Mozilla/5.0 (Linux; Android 12; CUBOT X50) AppleWebKit/537.36 Chrome/131.0 Mobile Safari/537.36", false)]
    public void EsRobot(string? userAgent, bool esperado)
    {
        Assert.Equal(esperado, LectorDeVisitas.EsRobot(userAgent));
    }

    [Theory]
    [InlineData(AppInstagram, null, null, OrigenVisita.Instagram)]
    [InlineData(Celular, "https://l.instagram.com/", null, OrigenVisita.Instagram)]
    [InlineData(Celular, "android-app://com.instagram.android/", null, OrigenVisita.Instagram)]
    [InlineData(Celular, "https://web.whatsapp.com/", null, OrigenVisita.WhatsApp)]
    [InlineData(Celular, "https://www.google.com.ar/", null, OrigenVisita.Google)]
    [InlineData(Celular, "https://otra.com/nota", null, OrigenVisita.OtraWeb)]
    [InlineData(Celular, "https://instagram.com.otra.com/", null, OrigenVisita.OtraWeb)]
    [InlineData(Celular, "", null, OrigenVisita.Directo)]
    [InlineData(Celular, "no es un link", null, OrigenVisita.Directo)]
    [InlineData(Celular, "https://tato.test/ink", null, OrigenVisita.Directo)]
    [InlineData(Celular, "https://panel.tato.test/", null, OrigenVisita.Directo)]
    [InlineData(Celular, "", "wsp", OrigenVisita.WhatsApp)]
    [InlineData(Celular, "https://otra.com/", " IG ", OrigenVisita.Instagram)]
    [InlineData(Celular, "https://www.google.com/", "cualquiera", OrigenVisita.Google)]
    public void LeerOrigen(string userAgent, string? referente, string? marca, OrigenVisita esperado)
    {
        Assert.Equal(esperado, LectorDeVisitas.LeerOrigen(userAgent, referente, marca, "tato.test"));
    }

    [Theory]
    [InlineData("AR", "AR")]
    [InlineData(" bo ", "BO")]
    [InlineData("XX", null)]
    [InlineData("T1", null)]
    [InlineData("ARG", null)]
    [InlineData("", null)]
    [InlineData(null, null)]
    public void LeerPais(string? codigo, string? esperado)
    {
        Assert.Equal(esperado, LectorDeVisitas.LeerPais(codigo));
    }
}
