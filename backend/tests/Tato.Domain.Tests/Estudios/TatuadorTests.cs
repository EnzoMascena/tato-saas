namespace Tato.Domain.Tests.Estudios;

using Tato.Domain.Estudios;
using Xunit;

public class TatuadorTests
{
    [Fact]
    public void Crear_ConDatosValidos_DevuelveTatuador()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);

        // Act
        var tatuador = Tatuador.Crear(
            integrante,
            "Enzo Art",
            "Mi bio",
            "enzo_tattoos");

        // Assert
        Assert.NotEqual(Guid.Empty, tatuador.Id);
        Assert.Equal(integrante.UsuarioId, tatuador.UsuarioId);
        Assert.Equal(integrante.EstudioId, tatuador.EstudioId);
        Assert.Equal("Enzo Art", tatuador.NombreArtistico);
        Assert.Equal("Mi bio", tatuador.Bio);
        Assert.Equal("enzo_tattoos", tatuador.Instagram);
    }

    [Fact]
    public void Crear_ConUsuarioNull_LanzaArgumentNullException()
    {
        // Act & Assert
        Assert.Throws<ArgumentNullException>(() =>
            Tatuador.Crear(null!, "Enzo Art", "Mi bio", "enzo_tattoos"));
    }

    [Fact]
    public void Crear_ConUsuarioSinRolTatuador_LanzaArgumentException()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio);

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            Tatuador.Crear(integrante, "Enzo Art", "Mi bio", "enzo_tattoos"));
        Assert.Contains("debe tener el rol Tatuador", ex.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Crear_ConNombreArtisticoVacio_LanzaArgumentException(string nombre)
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            Tatuador.Crear(integrante, nombre, "Mi bio", "enzo_tattoos"));
        Assert.Contains("no puede estar vacío", ex.Message);
    }

    [Fact]
    public void Crear_ConNombreArtisticoMayorA100Caracteres_LanzaArgumentException()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);
        var nombreLargo = new string('a', 101);

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            Tatuador.Crear(integrante, nombreLargo, "Mi bio", "enzo_tattoos"));
        Assert.Contains("no puede exceder 100 caracteres", ex.Message);
    }

    [Fact]
    public void Crear_ConBioVacia_SePermite()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);

        // Act
        var tatuador = Tatuador.Crear(integrante, "Enzo Art", "", "enzo_tattoos");

        // Assert
        Assert.Null(tatuador.Bio);
    }

    [Fact]
    public void Crear_ConBioMayorA1000Caracteres_LanzaArgumentException()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);
        var bioLarga = new string('a', 1001);

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            Tatuador.Crear(integrante, "Enzo Art", bioLarga, "enzo_tattoos"));
        Assert.Contains("no puede exceder 1000 caracteres", ex.Message);
    }

    [Fact]
    public void Crear_ConInstagramConArroba_LaSacaAutomaticamente()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);

        // Act
        var tatuador = Tatuador.Crear(integrante, "Enzo Art", "Mi bio", "@enzo_tattoos");

        // Assert
        Assert.Equal("enzo_tattoos", tatuador.Instagram);
    }

    [Fact]
    public void Crear_ConInstagramVacio_SePermite()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);

        // Act
        var tatuador = Tatuador.Crear(integrante, "Enzo Art", "Mi bio", "");

        // Assert
        Assert.Null(tatuador.Instagram);
    }

    [Fact]
    public void Crear_ConInstagramSoloArroba_LoGuardaComoNull()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);

        // Act
        var tatuador = Tatuador.Crear(integrante, "Enzo Art", "Mi bio", "@");

        // Assert
        Assert.Null(tatuador.Instagram);
    }

    [Fact]
    public void Crear_ConInstagramMayorA30Caracteres_LanzaArgumentException()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);
        var instagramLargo = new string('a', 31);

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            Tatuador.Crear(integrante, "Enzo Art", "Mi bio", instagramLargo));
        Assert.Contains("no puede exceder 30 caracteres", ex.Message);
    }

    [Fact]
    public void ActualizarPerfil_ConDatosValidos_Actualiza()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);
        var tatuador = Tatuador.Crear(integrante, "Enzo Art", "Mi bio", "enzo_tattoos");

        // Act
        tatuador.ActualizarPerfil("Nuevo Nombre", "Nueva bio", "nuevo_instagram");

        // Assert
        Assert.Equal("Nuevo Nombre", tatuador.NombreArtistico);
        Assert.Equal("Nueva bio", tatuador.Bio);
        Assert.Equal("nuevo_instagram", tatuador.Instagram);
    }

    [Fact]
    public void ActualizarPerfil_ConNombreVacio_LanzaArgumentException()
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio | Rol.Tatuador);
        var tatuador = Tatuador.Crear(integrante, "Enzo Art", "Mi bio", "enzo_tattoos");

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            tatuador.ActualizarPerfil("", "Nueva bio", "nuevo_instagram"));
        Assert.Contains("no puede estar vacío", ex.Message);
    }
}
