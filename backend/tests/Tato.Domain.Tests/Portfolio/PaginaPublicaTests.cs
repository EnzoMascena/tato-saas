namespace Tato.Domain.Tests.Portfolio;

using Tato.Domain.Portfolio;
using Xunit;

/// <summary>
/// La página pública de un estudio o de un artista (D-49): dirección, visibilidad y datos del encabezado.
/// </summary>
public class PaginaPublicaTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 10, 16, 12, 0, 0, TimeSpan.Zero);

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Crear_ArmaLaDireccionConElNombreYArrancaOculta(bool esDelEstudio)
    {
        // Act
        var pagina = PaginaPublica.Crear(Guid.NewGuid(), esDelEstudio, new DatosPagina("Ink Mortal"), Ahora);

        // Assert
        Assert.Equal("inkmortal", pagina.Direccion.Valor);
        Assert.Equal(esDelEstudio, pagina.EsDelEstudio);
        Assert.False(pagina.Visible);
    }

    [Fact]
    public void Editar_CambiarElNombre_NoCambiaLaDireccion()
    {
        // Arrange
        var pagina = CrearPagina("Ink Mortal");

        // Act
        pagina.Editar(new DatosPagina("Belén Ink"), Ahora.AddHours(1));

        // Assert: los links ya compartidos siguen funcionando (RN-BLG-07).
        Assert.Equal("Belén Ink", pagina.Nombre);
        Assert.Equal("inkmortal", pagina.Direccion.Valor);
    }

    [Fact]
    public void CambiarDireccion_UsaLaNueva()
    {
        var pagina = CrearPagina("Ink Mortal");

        pagina.CambiarDireccion(DireccionPublica.Crear("belen-ink"), Ahora.AddHours(1));

        Assert.Equal("belen-ink", pagina.Direccion.Valor);
    }

    [Fact]
    public void Mostrar_YOcultar_CambianLaVisibilidad()
    {
        var pagina = CrearPagina("Ink Mortal");

        pagina.Mostrar(Ahora);
        Assert.True(pagina.Visible);

        pagina.Ocultar(Ahora);
        Assert.False(pagina.Visible);
    }

    [Fact]
    public void Editar_InstagramConArroba_LoGuardaSinArroba()
    {
        var pagina = CrearPagina("Ink Mortal");

        pagina.Editar(new DatosPagina("Ink Mortal", Instagram: "@ink.mortall"), Ahora);

        Assert.Equal("ink.mortall", pagina.Instagram);
    }

    [Fact]
    public void Editar_WhatsAppConEspaciosYGuiones_LoGuardaEnFormatoInternacional()
    {
        var pagina = CrearPagina("Ink Mortal");

        pagina.Editar(new DatosPagina("Ink Mortal", WhatsApp: "+54 9 221 555-0000"), Ahora);

        Assert.Equal("+5492215550000", pagina.WhatsApp);
    }

    [Theory]
    [InlineData("221 555-0000")]
    [InlineData("+0 221 555 0000")]
    [InlineData("+54 9 221 555-0000 int 2")]
    [InlineData("+123")]
    public void Editar_WhatsAppInvalido_LanzaArgumentException(string whatsApp)
    {
        var pagina = CrearPagina("Ink Mortal");

        Assert.Throws<ArgumentException>(
            () => pagina.Editar(new DatosPagina("Ink Mortal", WhatsApp: whatsApp), Ahora));
    }

    [Fact]
    public void Editar_LaPaginaDeUnArtista_GuardaSuUbicacionSusHorariosYSuMapa()
    {
        // D-73: hay artistas que tatúan en su casa o solos, y también muestran dónde.
        var pagina = CrearPagina("Ink Mortal");
        var mapa = UbicacionEnMapa.Crear("https://maps.app.goo.gl/AohD1tG48APhTdUM8", -34.951616m, -58.000106m, null);

        pagina.Editar(
            new DatosPagina("Ink Mortal", Ubicacion: "City Bell", Horarios: "Con turno", Mapa: mapa), Ahora);

        Assert.Equal("City Bell", pagina.Ubicacion);
        Assert.Equal("Con turno", pagina.Horarios);
        Assert.Equal(mapa, pagina.Mapa);
    }

    [Fact]
    public void Crear_ConUbicacionYHorarios_LosGuarda()
    {
        var datos = new DatosPagina("Alkimya Tattoo", Ubicacion: "Calle 7 nº 1234, La Plata", Horarios: "Lun a sáb, 11 a 20");

        var pagina = PaginaPublica.Crear(Guid.NewGuid(), esDelEstudio: true, datos, Ahora);

        Assert.Equal("Calle 7 nº 1234, La Plata", pagina.Ubicacion);
        Assert.Equal("Lun a sáb, 11 a 20", pagina.Horarios);
    }

    [Fact]
    public void Crear_ConUnaBioDeMasDe150Caracteres_LanzaArgumentException()
    {
        var datos = new DatosPagina("Ink Mortal", Bio: new string('a', 151));

        Assert.Throws<ArgumentException>(
            () => PaginaPublica.Crear(Guid.NewGuid(), esDelEstudio: false, datos, Ahora));
    }

    private static PaginaPublica CrearPagina(string nombre) =>
        PaginaPublica.Crear(Guid.NewGuid(), esDelEstudio: false, new DatosPagina(nombre), Ahora);
}
