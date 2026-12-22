namespace Tato.Domain.Tests.Estudios;

using Tato.Domain.Estudios;
using Xunit;

public class IntegranteTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 22, 10, 0, 0, TimeSpan.Zero);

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
        var integrante = Integrante.Crear(estudioId, usuarioId, roles, Ahora);

        // Assert
        Assert.Equal(estudioId, integrante.EstudioId);
        Assert.Equal(usuarioId, integrante.UsuarioId);
        Assert.Equal(roles, integrante.Roles);
        Assert.Equal(Ahora, integrante.SeSumoEn);
        Assert.Null(integrante.SeFueEn);
    }

    [Fact]
    public void Crear_SinEstudioOSinUsuario_LanzaArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Integrante.Crear(Guid.Empty, Guid.NewGuid(), Rol.Duenio, Ahora));
        Assert.Throws<ArgumentException>(() => Integrante.Crear(Guid.NewGuid(), Guid.Empty, Rol.Duenio, Ahora));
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
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio, Ahora);

        // Act
        var alCrear = Assert.Throws<ArgumentException>(
            () => Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), roles, Ahora));
        var alCambiar = Assert.Throws<ArgumentException>(() => integrante.CambiarRoles(roles));

        // Assert
        Assert.Contains(motivo, alCrear.Message);
        Assert.Contains(motivo, alCambiar.Message);
        Assert.Equal(Rol.Duenio, integrante.Roles);
    }

    [Fact]
    public void CambiarRoles_ConRolesValidos_Cambia()
    {
        var integrante = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio, Ahora);

        integrante.CambiarRoles(Rol.Duenio | Rol.Administrativo);

        Assert.Equal(Rol.Duenio | Rol.Administrativo, integrante.Roles);
    }

    [Fact]
    public void Irse_UnTatuador_QuedaCuandoSeFue_SinBorrarse()
    {
        // Arrange (RN-BLG-16): el crédito de sus trabajos se mantiene porque el integrante sigue (D-78).
        var tatuador = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Tatuador, Ahora);

        // Act
        tatuador.Irse(Ahora.AddDays(30));

        // Assert
        Assert.Equal(Ahora.AddDays(30), tatuador.SeFueEn);
        Assert.Equal(Ahora, tatuador.SeSumoEn);
    }

    [Fact]
    public void Irse_ElDuenioDeUnEspacio_LanzaInvalidOperation()
    {
        var duenio = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Duenio, Ahora);

        Assert.Throws<InvalidOperationException>(() => duenio.Irse(Ahora));
        Assert.Null(duenio.SeFueEn);
    }

    [Fact]
    public void Volver_DespuesDeIrse_EmpiezaDeNuevo()
    {
        // Arrange: se fue, y vuelve con otra invitación.
        var tatuador = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Tatuador, Ahora);
        tatuador.Irse(Ahora.AddDays(30));

        // Act
        tatuador.Volver(Ahora.AddDays(60));

        // Assert
        Assert.Equal(Ahora.AddDays(60), tatuador.SeSumoEn);
        Assert.Null(tatuador.SeFueEn);
    }

    [Fact]
    public void Volver_SinHaberseIdo_LanzaReglaDeNegocio()
    {
        // Arrange (RN-BLG-16)
        var tatuador = Integrante.Crear(Guid.NewGuid(), Guid.NewGuid(), Rol.Tatuador, Ahora);

        // Act
        var error = Assert.Throws<Tato.Domain.Comun.ReglaDeNegocioException>(() => tatuador.Volver(Ahora.AddDays(1)));

        // Assert
        Assert.Equal("RN-BLG-16", error.Regla);
        Assert.Equal(Ahora, tatuador.SeSumoEn);
    }
}
