namespace Tato.Domain.Tests.Estudios;

using Tato.Domain.Estudios;
using Xunit;

public class IntegranteTests
{
    [Theory]
    [InlineData(Rol.Duenio)]
    [InlineData(Rol.Tatuador)]
    [InlineData(Rol.Administrativo)]
    [InlineData(Rol.Duenio | Rol.Administrativo)]
    public void Crear_ConRolesValidos_DevuelveIntegrante(Rol roles)
    {
        // Arrange
        var (estudioId, usuarioId) = (Guid.NewGuid(), Guid.NewGuid());

        // Act
        var integrante = Integrante.Crear(estudioId, usuarioId, roles);

        // Assert
        Assert.Equal(estudioId, integrante.EstudioId);
        Assert.Equal(usuarioId, integrante.UsuarioId);
        Assert.Equal(roles, integrante.Roles);
    }

    [Fact]
    public void Crear_SinEstudioOSinUsuario_LanzaArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Integrante.Crear(Guid.Empty, Guid.NewGuid(), Rol.Duenio));
        Assert.Throws<ArgumentException>(() => Integrante.Crear(Guid.NewGuid(), Guid.Empty, Rol.Duenio));
    }

    [Theory]
    [InlineData((Rol)0, "debe tener al menos un rol")]
    [InlineData((Rol)8, "rol desconocido")]
    [InlineData(Rol.Duenio | Rol.Tatuador, "no se combina")]
    [InlineData(Rol.Tatuador | Rol.Administrativo, "no se combina")]
    [InlineData(Rol.Duenio | Rol.Tatuador | Rol.Administrativo, "no se combina")]
    public void CrearOCambiarRoles_ConRolesInvalidos_LanzaArgumentExceptionYNoLosCambia(Rol roles, string motivo)
    {
        // Arrange
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio);

        // Act
        var alCrear = Assert.Throws<ArgumentException>(
            () => Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), roles));
        var alCambiar = Assert.Throws<ArgumentException>(() => integrante.CambiarRoles(roles));

        // Assert
        Assert.Contains(motivo, alCrear.Message);
        Assert.Contains(motivo, alCambiar.Message);
        Assert.Equal(Rol.Duenio, integrante.Roles);
    }

    [Fact]
    public void CambiarRoles_ConRolesValidos_Cambia()
    {
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio);

        integrante.CambiarRoles(Rol.Duenio | Rol.Administrativo);

        Assert.Equal(Rol.Duenio | Rol.Administrativo, integrante.Roles);
    }
}
