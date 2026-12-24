namespace Tato.Domain.Tests.Portfolio;

using Tato.Domain.Comun;
using Tato.Domain.Portfolio;
using Xunit;

/// <summary>
/// El crédito: qué tatuadores hicieron un trabajo (RN-BLG-15). Que sean del estudio lo controla el caso de uso.
/// </summary>
public class PublicacionCreditosTests
{
    private static readonly DateTimeOffset Ahora = PublicacionBuilder.Ahora;

    private readonly Guid _nico = Guid.NewGuid();
    private readonly Guid _emma = Guid.NewGuid();

    [Fact]
    public void Crear_UnTrabajoConVariosTatuadores_LosGuardaUnaVezCadaUno()
    {
        // Act
        var trabajo = Trabajo(_nico, _emma, _nico);

        // Assert
        Assert.Equal([_nico, _emma], trabajo.Creditos.Select(c => c.UsuarioId));
        Assert.All(trabajo.Creditos, c => Assert.Equal((trabajo.Id, trabajo.EstudioId), (c.PublicacionId, c.EstudioId)));
    }

    [Fact]
    public void Publicar_UnTrabajoSinCredito_SePuede()
    {
        // Act
        var trabajo = new PublicacionBuilder().Publicada().Build();

        // Assert: el crédito es opcional (D-78).
        Assert.Empty(trabajo.Creditos);
        Assert.Equal(EstadoPublicacion.Publicada, trabajo.Estado);
    }

    [Fact]
    public void Editar_ReemplazaLosCreditos_YConservaElQueSigue()
    {
        // Arrange
        var trabajo = Trabajo(_nico);
        var deNico = trabajo.Creditos.Single();

        // Act
        trabajo.Editar(new DatosPublicacion("Rosa", Tatuadores: [_emma, _nico]), Ahora);
        var conLosDos = trabajo.Creditos.ToList();
        trabajo.Editar(new DatosPublicacion("Rosa", Tatuadores: [_emma]), Ahora);

        // Assert: el de Nico era el mismo objeto; si no, la base borraría y crearía la misma fila.
        Assert.Contains(deNico, conLosDos);
        Assert.Equal(2, conLosDos.Count);
        Assert.Equal([_emma], trabajo.Creditos.Select(c => c.UsuarioId));
    }

    [Fact]
    public void UnaEntradaDelBlog_NoLlevaCredito()
    {
        // Arrange
        var trabajo = Trabajo(_nico);
        var comoBlog = new DatosPublicacion("Otro título", Tipo: TipoPublicacion.Blog, Tatuadores: [_nico]);

        // Act
        var alCrear = Assert.Throws<ReglaDeNegocioException>(
            () => Publicacion.Crear(Guid.NewGuid(), Guid.NewGuid(), comoBlog, Ahora));
        var alEditar = Assert.Throws<ReglaDeNegocioException>(() => trabajo.Editar(comoBlog, Ahora));

        // Assert: y al fallar no cambió nada.
        Assert.Equal(("RN-BLG-15", "RN-BLG-15"), (alCrear.Regla, alEditar.Regla));
        Assert.Equal("Rosa", trabajo.Titulo);
        Assert.Single(trabajo.Creditos);
    }

    [Fact]
    public void Crear_ConUnTatuadorVacio_LanzaArgumentException()
    {
        Assert.Throws<ArgumentException>(() => Trabajo(Guid.Empty));
    }

    private static Publicacion Trabajo(params Guid[] tatuadores) =>
        new PublicacionBuilder().ConDatos(new DatosPublicacion("Rosa", Tatuadores: tatuadores)).Build();
}
