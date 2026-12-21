namespace Tato.Domain.Tests.Estudios;

using Tato.Domain.Estudios;
using Xunit;

public class UsuarioTests
{
    [Fact]
    public void Crear_ConDatosValidos_DevuelveUsuario()
    {
        // Act
        var usuario = Usuario.Crear("enzo@example.com", "Enzo");

        // Assert
        Assert.NotEqual(Guid.Empty, usuario.Id);
        Assert.Equal("enzo@example.com", usuario.Email);
        Assert.Equal("Enzo", usuario.Nombre);
    }

    [Fact]
    public void Crear_ConEmailVacio_LanzaArgumentException()
    {
        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            Usuario.Crear("", "Enzo"));
        Assert.Contains("no puede estar vacío", ex.Message);
    }

    [Fact]
    public void Crear_ConEmailMayorA256Caracteres_LanzaArgumentException()
    {
        // Arrange
        var emailLargo = new string('a', 250) + "@example.com";

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            Usuario.Crear(emailLargo, "Enzo"));
        Assert.Contains("no puede exceder 256 caracteres", ex.Message);
    }

    [Fact]
    public void Crear_ConNombreVacio_LanzaArgumentException()
    {
        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            Usuario.Crear("enzo@example.com", ""));
        Assert.Contains("no puede estar vacío", ex.Message);
    }

    [Fact]
    public void Crear_ConNombreMayorA100Caracteres_LanzaArgumentException()
    {
        // Arrange
        var nombreLargo = new string('a', 101);

        // Act & Assert
        var ex = Assert.Throws<ArgumentException>(() =>
            Usuario.Crear("enzo@example.com", nombreLargo));
        Assert.Contains("no puede exceder 100 caracteres", ex.Message);
    }

    [Fact]
    public void Crear_ConEspaciosAlrededor_GuardaLosTextosRecortados()
    {
        // Act
        var usuario = Usuario.Crear("  enzo@example.com  ", "  Enzo  ");

        // Assert
        Assert.Equal("enzo@example.com", usuario.Email);
        Assert.Equal("Enzo", usuario.Nombre);
    }

    [Fact]
    public void Crear_NoQuedaSuspendido()
    {
        var usuario = Usuario.Crear("enzo@example.com", "Enzo");

        Assert.False(usuario.Suspendido);
    }

    [Fact]
    public void CambiarEmailYNombre_ConDatosValidos_LosGuardaSinEspacios()
    {
        // Arrange
        var usuario = Usuario.Crear("enzo@example.com", "Enzo");

        // Act
        usuario.CambiarEmail("  nuevo@example.com ");
        usuario.CambiarNombre(" Enzo Mario ");

        // Assert
        Assert.Equal("nuevo@example.com", usuario.Email);
        Assert.Equal("Enzo Mario", usuario.Nombre);
    }

    [Fact]
    public void CambiarEmail_Vacio_LanzaArgumentExceptionYNoLoCambia()
    {
        var usuario = Usuario.Crear("enzo@example.com", "Enzo");

        Assert.Throws<ArgumentException>(() => usuario.CambiarEmail(" "));
        Assert.Equal("enzo@example.com", usuario.Email);
    }

    [Fact]
    public void CambiarNombre_MuyLargo_LanzaArgumentException()
    {
        var usuario = Usuario.Crear("enzo@example.com", "Enzo");

        var ex = Assert.Throws<ArgumentException>(() => usuario.CambiarNombre(new string('a', Usuario.MaxNombre + 1)));
        Assert.Contains($"no puede exceder {Usuario.MaxNombre} caracteres", ex.Message);
    }

    [Fact]
    public void SuspenderYReactivar_CambianElEstado()
    {
        // D-69: se suspende y se reactiva por consola.
        var usuario = Usuario.Crear("enzo@example.com", "Enzo");

        usuario.Suspender();
        Assert.True(usuario.Suspendido);

        usuario.Reactivar();
        Assert.False(usuario.Suspendido);
    }
}
