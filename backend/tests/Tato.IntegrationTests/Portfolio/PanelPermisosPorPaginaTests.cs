using Tato.Application.Comun;
using Tato.Domain.Portfolio;

namespace Tato.IntegrationTests.Portfolio;

/// <summary>
/// Quién gestiona qué, contra SQL Server (doc 07, sección 5; D-79). Lo de otra cuenta no se ve: responde como si no
/// existiera.
/// </summary>
public sealed class PanelPermisosPorPaginaTests : IClassFixture<BaseDeDatosFixture>
{
    private readonly BaseDeDatosFixture _baseDeDatos;

    public PanelPermisosPorPaginaTests(BaseDeDatosFixture baseDeDatos)
    {
        _baseDeDatos = baseDeDatos;
    }

    [Fact]
    public async Task UnTatuador_EnSuPagina_CreaYPublica()
    {
        // Arrange
        var tatuador = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Tatuador());

        // Act
        var pagina = await tatuador.CrearPaginaAsync(new DatosPagina(NombreUnico()));
        var id = await tatuador.PublicarNuevaAsync(new DatosPublicacion("Rosa en el antebrazo"));

        // Assert
        Assert.False((await tatuador.ObtenerPaginaAsync(pagina)).EsDelEstudio);
        Assert.Equal(EstadoPublicacion.Publicada, (await tatuador.ObtenerAsync(id)).Estado);
    }

    [Fact]
    public async Task UnEstudioYUnTatuador_NoVenNadaDelOtro()
    {
        // Arrange
        var estudio = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Duenio());
        var tatuador = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Tatuador());
        var pagina = await tatuador.CrearPaginaAsync(new DatosPagina(NombreUnico()));
        var deSuPagina = (await tatuador.ObtenerPaginaAsync(pagina)).Version;
        var id = await tatuador.CrearPublicacionAsync("Del tatuador");
        var version = (await tatuador.ObtenerAsync(id)).Version;

        // Act & Assert: aunque el Dueño conozca los Ids y las versiones (D-42).
        Assert.Empty(await estudio.MisPaginasAsync());
        await Assert.ThrowsAsync<NoEncontradoException>(
            () => estudio.EditarPaginaAsync(pagina, new DatosPagina("Intento"), deSuPagina));
        await Assert.ThrowsAsync<NoEncontradoException>(() => estudio.EditarAsync(id, "Intento", version));
        await Assert.ThrowsAsync<NoEncontradoException>(() => estudio.EliminarAsync(id, version));
    }

    [Fact]
    public async Task UnAdministrativo_GestionaLasPublicacionesPeroNoLaPagina()
    {
        // Arrange
        var duenio = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Duenio());
        var pagina = await duenio.CrearPaginaAsync(new DatosPagina(NombreUnico()));
        var version = (await duenio.ObtenerPaginaAsync(pagina)).Version;
        var administrativo = duenio.Como(UsuarioFalso.Administrativo());

        // Act
        var id = await administrativo.PublicarNuevaAsync(new DatosPublicacion("Rosa"));

        // Assert
        Assert.Equal(EstadoPublicacion.Publicada, (await duenio.ObtenerAsync(id)).Estado);
        Assert.Empty(await administrativo.MisPaginasAsync());
        await Assert.ThrowsAsync<AccesoDenegadoException>(
            () => administrativo.EditarPaginaAsync(pagina, new DatosPagina("Intento"), version));
        await Assert.ThrowsAsync<AccesoDenegadoException>(
            () => administrativo.SubirFotoPaginaAsync(pagina, LugarFotoPagina.Encabezado, version));
        await Assert.ThrowsAsync<AccesoDenegadoException>(
            () => administrativo.QuitarFotoPaginaAsync(pagina, LugarFotoPagina.Encabezado, version));
    }

    [Fact]
    public async Task UnTatuadorSumadoAUnEstudio_NoGestionaNadaDelEstudio()
    {
        // Arrange: todavía nadie puede tener esta sesión; se prueba que, si la tuviera, no podría nada (D-79).
        var duenio = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Duenio());
        var id = await duenio.CrearPublicacionAsync("Del estudio");
        var version = (await duenio.ObtenerAsync(id)).Version;
        var sumado = duenio.Como(UsuarioFalso.Sumado());

        // Act & Assert: el permiso se controla antes que las reglas del dominio (fotos, consentimiento).
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => sumado.CrearPublicacionAsync("Intento"));
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => sumado.EditarAsync(id, "Intento", version));
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => sumado.SubirFotoAsync(id, version));
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => sumado.ConfirmarConsentimientoAsync(id, version));
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => sumado.PublicarAsync(id, version));
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => sumado.OcultarAsync(id, version));
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => sumado.EliminarAsync(id, version));
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => sumado.CrearPaginaAsync(new DatosPagina(NombreUnico())));
        Assert.Equal("Del estudio", (await duenio.ObtenerAsync(id)).Titulo);
    }

    /// <summary>
    /// Todos los tests de la clase comparten la base: cada página necesita un nombre, y una dirección, únicos.
    /// </summary>
    private static string NombreUnico() => $"Pagina {Guid.NewGuid():N}";
}
