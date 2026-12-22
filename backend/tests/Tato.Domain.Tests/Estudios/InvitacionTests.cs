namespace Tato.Domain.Tests.Estudios;

using Tato.Domain.Comun;
using Tato.Domain.Estudios;
using Xunit;

public class InvitacionTests
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 22, 10, 0, 0, TimeSpan.Zero);
    private static readonly string Huella = new('a', 64);

    [Fact]
    public void Crear_EnUnEstudio_VenceALos7Dias_YNoEstaUsada()
    {
        // Arrange
        var estudio = Estudio.Crear("Alkimya", "starter");
        var duenioId = Guid.NewGuid();

        // Act
        var invitacion = Invitacion.Crear(estudio, duenioId, Huella, Ahora);

        // Assert
        Assert.Equal(estudio.Id, invitacion.EstudioId);
        Assert.Equal(duenioId, invitacion.CreadaPor);
        Assert.Equal(Huella, invitacion.HuellaCodigo);
        Assert.Equal(new DateTimeOffset(2026, 12, 29, 10, 0, 0, TimeSpan.Zero), invitacion.VenceEn);
        Assert.Null(invitacion.UsadaEn);
        Assert.Null(invitacion.UsadaPor);
    }

    [Fact]
    public void Crear_EnElEspacioDeUnTatuador_LanzaReglaDeNegocio()
    {
        // Arrange: el espacio de un tatuador es de una sola persona (D-79).
        var espacio = Estudio.Crear("Ink Mortal", "starter", tipo: TipoEspacio.Tatuador);

        // Act
        var error = Assert.Throws<ReglaDeNegocioException>(() => Invitacion.Crear(espacio, Guid.NewGuid(), Huella, Ahora));

        // Assert
        Assert.Equal("RN-BLG-16", error.Regla);
    }

    [Fact]
    public void Crear_SinQuienLaGeneraSinHuellaOFueraDeUtc_LanzaArgumentException()
    {
        var estudio = Estudio.Crear("Alkimya", "starter");

        Assert.Throws<ArgumentException>(() => Invitacion.Crear(estudio, Guid.Empty, Huella, Ahora));
        Assert.Throws<ArgumentException>(() => Invitacion.Crear(estudio, Guid.NewGuid(), " ", Ahora));
        Assert.Throws<ArgumentException>(() => Invitacion.Crear(estudio, Guid.NewGuid(), "abc", Ahora));
        Assert.Throws<ArgumentException>(
            () => Invitacion.Crear(estudio, Guid.NewGuid(), Huella, Ahora.ToOffset(TimeSpan.FromHours(-3))));
    }

    [Fact]
    public void Usar_AntesDeQueVenza_GuardaQuienYCuando()
    {
        // Arrange
        var invitacion = Invitacion.Crear(Estudio.Crear("Alkimya", "starter"), Guid.NewGuid(), Huella, Ahora);
        var tatuadorId = Guid.NewGuid();
        var justoAntes = invitacion.VenceEn.AddTicks(-1);

        // Act
        invitacion.Usar(tatuadorId, justoAntes);

        // Assert
        Assert.Equal(tatuadorId, invitacion.UsadaPor);
        Assert.Equal(justoAntes, invitacion.UsadaEn);
    }

    [Fact]
    public void Usar_DosVeces_LanzaReglaDeNegocio_YQuedaLaPrimera()
    {
        // Arrange (RN-BLG-16)
        var invitacion = Invitacion.Crear(Estudio.Crear("Alkimya", "starter"), Guid.NewGuid(), Huella, Ahora);
        var primero = Guid.NewGuid();
        invitacion.Usar(primero, Ahora);

        // Act
        var error = Assert.Throws<ReglaDeNegocioException>(() => invitacion.Usar(Guid.NewGuid(), Ahora.AddHours(1)));

        // Assert
        Assert.Equal("RN-BLG-16", error.Regla);
        Assert.Contains("ya se usó", error.Message);
        Assert.Equal(primero, invitacion.UsadaPor);
        Assert.Equal(Ahora, invitacion.UsadaEn);
    }

    [Fact]
    public void Usar_AlVencer_LanzaReglaDeNegocio_YNoQuedaUsada()
    {
        // Arrange (RN-BLG-16)
        var invitacion = Invitacion.Crear(Estudio.Crear("Alkimya", "starter"), Guid.NewGuid(), Huella, Ahora);

        // Act
        var error = Assert.Throws<ReglaDeNegocioException>(() => invitacion.Usar(Guid.NewGuid(), invitacion.VenceEn));

        // Assert
        Assert.Equal("RN-BLG-16", error.Regla);
        Assert.Contains("venció", error.Message);
        Assert.Null(invitacion.UsadaPor);
    }
}
