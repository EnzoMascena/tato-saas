using Microsoft.EntityFrameworkCore;
using Tato.Application.Comun;
using Tato.Domain.Portfolio;
using Tato.Infrastructure.Portfolio;

namespace Tato.IntegrationTests.Portfolio;

/// <summary>
/// Eliminar una publicación contra SQL Server (D-65): se borran la fila, sus fotos y sus archivos, con los permisos
/// de publicar u ocultar (D-51) y la versión que tenía el panel.
/// </summary>
public sealed class PanelEliminarPublicacionTests : IClassFixture<BaseDeDatosFixture>
{
    private readonly BaseDeDatosFixture _baseDeDatos;

    public PanelEliminarPublicacionTests(BaseDeDatosFixture baseDeDatos)
    {
        _baseDeDatos = baseDeDatos;
    }

    [Fact]
    public async Task Eliminar_BorraLaPublicacionSusFotosYSusArchivosYDesapareceDelSitio()
    {
        // Arrange: una publicada, con dos fotos, en la página visible del estudio.
        var duenio = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Duenio());
        var (_, direccion) = await duenio.CrearPaginaVisibleAsync(delEstudio: true, $"Alkimya {Guid.NewGuid():N}");
        var id = await duenio.PublicarNuevaAsync(new DatosPublicacion("Rosa"), fotos: 2);
        var fotos = (await duenio.ObtenerAsync(id)).Fotos.Select(f => f.Id).ToList();
        Assert.All(fotos, foto => Assert.NotEmpty(duenio.Almacenamiento.DeLaFoto(foto)));

        // Act
        await duenio.EliminarAsync(id, (await duenio.ObtenerAsync(id)).Version);

        // Assert: con el contexto del estudio, que pasa el filtro por estudio (D-42).
        await using (var db = _baseDeDatos.CrearContexto(duenio.EstudioId))
        {
            Assert.False(await db.Publicaciones.AnyAsync(p => p.Id == id));
            Assert.False(await db.Set<Foto>().AnyAsync(f => fotos.Contains(f.Id)));
        }

        Assert.All(fotos, foto => Assert.Empty(duenio.Almacenamiento.DeLaFoto(foto)));

        // El sitio lee sin estudio en la sesión, como un visitante.
        await using var sitio = _baseDeDatos.CrearContexto(estudioId: null);
        Assert.Null(await new ConsultasDelSitio(sitio).ObtenerPublicacionAsync(direccion, id, CancellationToken.None));
    }

    [Fact]
    public async Task Eliminar_UnBorradorSinFotos_LoBorra()
    {
        // Arrange
        var duenio = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Duenio());
        var id = await duenio.CrearPublicacionAsync("Prueba");

        // Act
        await duenio.EliminarAsync(id, (await duenio.ObtenerAsync(id)).Version);

        // Assert
        await using var db = _baseDeDatos.CrearContexto(duenio.EstudioId);
        Assert.False(await db.Publicaciones.AnyAsync(p => p.Id == id));
    }

    [Fact]
    public async Task Eliminar_ConUnaVersionVieja_LanzaConflictoYNoBorraNada()
    {
        // Arrange: alguien la editó después de que la persona la abrió.
        var duenio = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Duenio());
        var id = await duenio.PublicarNuevaAsync(new DatosPublicacion("Rosa"));
        var vieja = (await duenio.ObtenerAsync(id)).Version;
        await duenio.EditarAsync(id, "Rosa, corregida", vieja);
        var foto = (await duenio.ObtenerAsync(id)).Fotos.Single().Id;

        // Act & Assert
        await Assert.ThrowsAsync<ConflictoDeVersionException>(() => duenio.EliminarAsync(id, vieja));
        Assert.Equal("Rosa, corregida", (await duenio.ObtenerAsync(id)).Titulo);
        Assert.NotEmpty(duenio.Almacenamiento.DeLaFoto(foto));
    }

    [Fact]
    public async Task Eliminar_UnTatuadorEnLaPaginaDelEstudio_LanzaAccesoDenegado()
    {
        // Arrange: puede editarla, pero publicar, ocultar y eliminar en la del estudio es de un Dueño o un
        // Administrativo (D-51).
        var tatuador = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Tatuador());
        var id = await tatuador.CrearPublicacionAsync("Mi trabajo");
        var version = (await tatuador.ObtenerAsync(id)).Version;

        // Act & Assert
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => tatuador.EliminarAsync(id, version));
        Assert.Equal("Mi trabajo", (await tatuador.ObtenerAsync(id)).Titulo);
    }

    [Fact]
    public async Task Eliminar_EnLaPaginaDeOtroArtista_LanzaAccesoDenegadoAunqueSeaDuenio()
    {
        // Arrange: la publicación es de la página de Emma; quien elimina es un Dueño.
        var duenio = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Duenio());
        var emma = duenio.Como(await duenio.CrearArtistaAsync());
        var id = await emma.CrearPublicacionAsync(new DatosPublicacion("De Emma", TatuadorId: emma.Usuario.TatuadorId));
        var version = (await emma.ObtenerAsync(id)).Version;

        // Act & Assert
        await Assert.ThrowsAsync<AccesoDenegadoException>(() => duenio.EliminarAsync(id, version));
    }

    [Fact]
    public async Task Eliminar_UnaPublicacionDeOtroEstudio_LanzaNoEncontradoYNoBorraNada()
    {
        // Arrange: la publicación es del estudio A.
        var estudioA = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Duenio());
        var id = await estudioA.CrearPublicacionAsync("Del estudio A");
        var version = (await estudioA.ObtenerAsync(id)).Version;
        var estudioB = await Panel.CrearAsync(_baseDeDatos, UsuarioFalso.Duenio());

        // Act & Assert: para el estudio B no existe, aunque conozca el Id y la versión (D-42).
        await Assert.ThrowsAsync<NoEncontradoException>(() => estudioB.EliminarAsync(id, version));
        Assert.Equal("Del estudio A", (await estudioA.ObtenerAsync(id)).Titulo);
    }
}
