using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Tato.Application.Portfolio;
using Tato.Domain.Comun;
using Tato.Domain.Portfolio;
using Tato.IntegrationTests.Api;
using Tato.IntegrationTests.Estudios;

namespace Tato.IntegrationTests.Portfolio;

/// <summary>
/// El crédito desde el panel (RN-BLG-15): se elige entre los tatuadores que están hoy en el estudio, y el que ya estaba se
/// mantiene aunque se haya ido. Esta clase hace 1 login.
/// </summary>
public sealed class PanelCreditosTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _api;

    public PanelCreditosTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Crear_ConTatuadoresDelEstudio_GuardaElCreditoConSusNombres()
    {
        // Arrange
        var (alkimya, panel) = await EstudioAsync();
        var nico = await SumadoAsync(alkimya.Id, "Nico");
        var emma = await SumadoAsync(alkimya.Id, "Emma");

        // Act: lo carga el Administrativo, que también puede (D-51).
        var id = await panel.Como(UsuarioFalso.Administrativo())
            .CrearPublicacionAsync(new DatosPublicacion("Rosa", Tatuadores: [nico.UsuarioId, emma.UsuarioId]));

        // Assert: por nombre.
        Assert.Equal(
            [new TatuadorDelTrabajo(emma.UsuarioId, "Emma"), new TatuadorDelTrabajo(nico.UsuarioId, "Nico")],
            (await panel.ObtenerAsync(id)).Tatuadores);
    }

    [Fact]
    public async Task Crear_ConAlguienQueNoEstaEnElEstudio_SeRechaza()
    {
        // Arrange: uno de otro estudio, uno que se fue, el propio Dueño y uno que no existe.
        var (alkimya, panel) = await EstudioAsync();
        var (otro, _) = await EstudioAsync();
        var nico = await SumadoAsync(alkimya.Id, "Nico");
        var sofi = await SumadoAsync(otro.Id, "Sofi");
        var emma = await SumadoAsync(alkimya.Id, "Emma");
        await SeVaAsync(alkimya.Id, emma.UsuarioId);

        foreach (var ajeno in new[] { sofi.UsuarioId, emma.UsuarioId, alkimya.Duenio.UsuarioId!.Value, Guid.NewGuid() })
        {
            // Act: aunque el otro sí esté.
            var error = await Assert.ThrowsAsync<ReglaDeNegocioException>(
                () => panel.CrearPublicacionAsync(new DatosPublicacion("Rosa", Tatuadores: [nico.UsuarioId, ajeno])));

            // Assert
            Assert.Equal("RN-BLG-15", error.Regla);
        }
    }

    [Fact]
    public async Task UnTatuadorEnSuEspacio_NoLlevaCredito()
    {
        // Arrange: su página es suya, no hace falta decir quién lo hizo.
        var nico = await Cuentas.TatuadorAsync(_api, "Nico");
        var panel = Panel.DelEstudio(_api.BaseDeDatos, nico.EspacioId, nico.Sesion, new AlmacenamientoEnMemoria());

        // Act
        var error = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => panel.CrearPublicacionAsync(new DatosPublicacion("Rosa", Tatuadores: [nico.UsuarioId])));

        // Assert
        Assert.Equal("RN-BLG-15", error.Regla);
    }

    [Fact]
    public async Task Editar_ElQueSeFueConservaSuCredito_YSiSeSacaNoSePuedeVolverAPoner()
    {
        // Arrange
        var (alkimya, panel) = await EstudioAsync();
        var nico = await SumadoAsync(alkimya.Id, "Nico");
        var conNico = new DatosPublicacion("Rosa", Tatuadores: [nico.UsuarioId]);
        var id = await panel.CrearPublicacionAsync(conNico);
        await SeVaAsync(alkimya.Id, nico.UsuarioId);

        // Act & Assert: se corrige el título y sigue, con su nombre.
        var version = await panel.EditarAsync(
            id, conNico with { Titulo = "Rosa nueva" }, (await panel.ObtenerAsync(id)).Version);
        Assert.Equal("Nico", Assert.Single((await panel.ObtenerAsync(id)).Tatuadores).Nombre);

        // Act & Assert: se saca, y ya no se puede elegir.
        version = await panel.EditarAsync(id, "Rosa nueva", version);
        Assert.Empty((await panel.ObtenerAsync(id)).Tatuadores);
        await Assert.ThrowsAsync<ReglaDeNegocioException>(() => panel.EditarAsync(id, conNico, version));
    }

    [Fact]
    public async Task Eliminar_BorraTambienSusCreditos()
    {
        // Arrange
        var (alkimya, panel) = await EstudioAsync();
        var nico = await SumadoAsync(alkimya.Id, "Nico");
        var id = await panel.CrearPublicacionAsync(new DatosPublicacion("Rosa", Tatuadores: [nico.UsuarioId]));

        // Act (D-65)
        await panel.EliminarAsync(id, (await panel.ObtenerAsync(id)).Version);

        // Assert
        await using var db = _api.BaseDeDatos.CrearContexto(alkimya.Id);
        Assert.False(await db.Set<Credito>().AnyAsync());
    }

    [Fact]
    public async Task PorHttp_CrearSinTatuadoresSePuede_YEditarSinMandarlosNo()
    {
        // Arrange
        var duenio = await _api.IniciarSesionAsync();

        // Act
        var crear = await duenio.PostAsJsonAsync("/api/publicaciones", new { titulo = "Rosa", destacada = false });
        var ruta = $"/api/publicaciones/{(await crear.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("id").GetString()}";
        var detalle = await duenio.GetFromJsonAsync<JsonElement>(ruta);
        var version = detalle.GetProperty("version").GetString();
        var sinMandarlos = await duenio.PutAsJsonAsync(
            ruta, new { titulo = "Rosa", destacada = false, tipo = "Trabajo", version });
        var conUnAjeno = await duenio.PutAsJsonAsync(
            ruta, new { titulo = "Rosa", destacada = false, tipo = "Trabajo", tatuadores = new[] { Guid.NewGuid() }, version });
        var vacio = await duenio.PutAsJsonAsync(
            ruta, new { titulo = "Rosa", destacada = false, tipo = "Trabajo", tatuadores = Array.Empty<Guid>(), version });

        // Assert: el PUT reemplaza todo, así que un panel viejo que no los manda no los tiene que borrar.
        Assert.Equal(HttpStatusCode.Created, crear.StatusCode);
        Assert.Empty(detalle.GetProperty("tatuadores").EnumerateArray());
        Assert.Equal(HttpStatusCode.BadRequest, sinMandarlos.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, conUnAjeno.StatusCode);
        Assert.Equal(HttpStatusCode.OK, vacio.StatusCode);
    }

    private async Task<(EstudioDePrueba, Panel)> EstudioAsync()
    {
        var estudio = await Cuentas.EstudioAsync(_api);
        return (estudio, Panel.DelEstudio(_api.BaseDeDatos, estudio.Id, estudio.Duenio, new AlmacenamientoEnMemoria()));
    }

    private Task<TatuadorDePrueba> SumadoAsync(Guid estudioId, string nombre) =>
        Cuentas.TatuadorSumadoAsync(_api, estudioId, nombre);

    private Task SeVaAsync(Guid estudioId, Guid usuarioId) => Cuentas.SeVaAsync(_api, estudioId, usuarioId);
}
