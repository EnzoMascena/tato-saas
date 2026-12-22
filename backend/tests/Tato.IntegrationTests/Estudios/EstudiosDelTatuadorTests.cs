using System.Net;
using System.Net.Http.Json;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Tato.Application.Comun;
using Tato.Application.Estudios;
using Tato.Domain.Comun;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Estudios;
using Tato.Infrastructure.Persistencia;
using Tato.IntegrationTests.Api;
using Tato.IntegrationTests.Portfolio;

namespace Tato.IntegrationTests.Estudios;

/// <summary>
/// Los estudios de un tatuador, del lado del tatuador (D-78, RN-BLG-16): ver y aceptar una invitación, ver en qué
/// estudios está e irse. Su sesión es la de su propio espacio, y lo de cada estudio se guarda con un contexto limitado
/// a ese estudio (D-81). El último test pasa por HTTP. Esta clase hace 2 logins.
/// </summary>
public sealed class EstudiosDelTatuadorTests : IClassFixture<ApiFixture>
{
    private static readonly DateTimeOffset Ahora = new(2026, 12, 22, 12, 0, 0, TimeSpan.Zero);

    private readonly ApiFixture _api;
    private readonly RelojFijo _reloj = new(Ahora);

    public EstudiosDelTatuadorTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Aceptar_LoSumaAlEstudio_GastaElLink_YElEstudioLoVe()
    {
        // Arrange
        var alkimya = await Cuentas.EstudioAsync(_api);
        var nico = await Cuentas.TatuadorAsync(_api, "Nico");
        var codigo = await InvitarAsync(alkimya);
        _reloj.Avanzar(TimeSpan.FromHours(1));

        // Act
        await AceptarAsync(nico, codigo);

        // Assert
        var suyo = Assert.Single(await ComoAsync(nico, t => t.ListarAsync()));
        Assert.Equal(alkimya.Id, suyo.EstudioId);
        Assert.Equal(Ahora.AddHours(1), suyo.SeSumoEn);
        Assert.Equal(nico.UsuarioId, Assert.Single(await ListaDelEstudioAsync(alkimya)).UsuarioId);

        await using var db = _api.BaseDeDatos.CrearContexto(alkimya.Id);
        var invitacion = await db.Invitaciones.SingleAsync();
        Assert.Equal(nico.UsuarioId, invitacion.UsadaPor);
        Assert.Equal(Ahora.AddHours(1), invitacion.UsadaEn);
    }

    [Fact]
    public async Task Aceptar_UnLinkUsadoOVencido_NoSumaANadie()
    {
        // Arrange (RN-BLG-16)
        var alkimya = await Cuentas.EstudioAsync(_api);
        var nico = await Cuentas.TatuadorAsync(_api, "Nico");
        var emma = await Cuentas.TatuadorAsync(_api, "Emma");
        var usado = await InvitarAsync(alkimya);
        await AceptarAsync(nico, usado);
        var vencido = await InvitarAsync(alkimya);
        _reloj.Avanzar(TimeSpan.FromDays(Invitacion.DiasDeVigencia));

        // Act
        var conElUsado = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => AceptarAsync(emma, usado));
        var conElVencido = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => AceptarAsync(emma, vencido));

        // Assert
        Assert.Contains("ya se usó", conElUsado.Message);
        Assert.Contains("venció", conElVencido.Message);
        Assert.Empty(await ComoAsync(emma, t => t.ListarAsync()));
    }

    [Fact]
    public async Task Aceptar_SiYaEsParte_LoAvisa_YNoGastaElLink()
    {
        // Arrange
        var alkimya = await Cuentas.EstudioAsync(_api);
        var nico = await Cuentas.TatuadorAsync(_api, "Nico");
        var emma = await Cuentas.TatuadorAsync(_api, "Emma");
        await AceptarAsync(nico, await InvitarAsync(alkimya));
        var otro = await InvitarAsync(alkimya);

        // Act
        var error = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => AceptarAsync(nico, otro));

        // Assert: el link sigue sirviendo, y Emma se suma con él.
        Assert.Equal("RN-BLG-16", error.Regla);
        Assert.Contains("Ya sos parte", error.Message);
        await AceptarAsync(emma, otro);
        Assert.Equal(2, (await ListaDelEstudioAsync(alkimya)).Count);
    }

    [Fact]
    public async Task VerYAceptar_ConLaCuentaDeUnEstudio_NoDeja()
    {
        // Arrange: una cuenta es de un estudio o de un tatuador, nunca de los dos (D-79).
        var alkimya = await Cuentas.EstudioAsync(_api);
        var otro = await Cuentas.EstudioAsync(_api);
        var codigo = await InvitarAsync(alkimya);
        var sesionDeOtro = new TatuadorDePrueba(otro.Duenio.UsuarioId!.Value, otro.Id, otro.Duenio);

        // Act
        var ver = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => ComoAsync(sesionDeOtro, t => t.VerInvitacionAsync(codigo)));
        var aceptar = await Assert.ThrowsAsync<ReglaDeNegocioException>(() => AceptarAsync(sesionDeOtro, codigo));

        // Assert
        Assert.Contains("cuenta de un tatuador", ver.Message);
        Assert.Contains("cuenta de un tatuador", aceptar.Message);
        Assert.Empty(await ListaDelEstudioAsync(alkimya));
    }

    [Fact]
    public async Task Ver_MuestraElEstudioYHastaCuando_SinGastarElLink_YUnCodigoQueNoExisteNoSeEncuentra()
    {
        // Arrange
        var alkimya = await Cuentas.EstudioAsync(_api);
        var nico = await Cuentas.TatuadorAsync(_api, "Nico");
        var codigo = await InvitarAsync(alkimya);
        await using var db = _api.BaseDeDatos.CrearContexto(estudioId: null);
        var nombre = (await db.Estudios.SingleAsync(e => e.Id == alkimya.Id)).Nombre;

        // Act
        var vista = await ComoAsync(nico, t => t.VerInvitacionAsync(codigo));
        await Assert.ThrowsAsync<NoEncontradoException>(() => ComoAsync(nico, t => t.VerInvitacionAsync("no-existe")));

        // Assert
        Assert.Equal(nombre, vista.Estudio);
        Assert.Equal(Ahora.AddDays(7), vista.VenceEn);
        await AceptarAsync(nico, codigo);
    }

    [Fact]
    public async Task Irse_LoSacaDelEstudio_YVuelveConOtraInvitacion()
    {
        // Arrange
        var alkimya = await Cuentas.EstudioAsync(_api);
        var nico = await Cuentas.TatuadorAsync(_api, "Nico");
        await AceptarAsync(nico, await InvitarAsync(alkimya));
        _reloj.Avanzar(TimeSpan.FromDays(1));

        // Act
        await ComoAsync(nico, async t => { await t.IrseAsync(alkimya.Id); return 0; });
        var despuesDeIrse = await ComoAsync(nico, t => t.ListarAsync());
        var delEstudio = await ListaDelEstudioAsync(alkimya);
        _reloj.Avanzar(TimeSpan.FromDays(1));
        await AceptarAsync(nico, await InvitarAsync(alkimya));

        // Assert
        Assert.Empty(despuesDeIrse);
        Assert.Empty(delEstudio);
        Assert.Equal(Ahora.AddDays(2), Assert.Single(await ComoAsync(nico, t => t.ListarAsync())).SeSumoEn);
    }

    [Fact]
    public async Task Irse_DeUnEstudioDondeNoEsta_ODeSuEspacio_NoSeEncuentra_YNoTocaANadie()
    {
        // Arrange
        var alkimya = await Cuentas.EstudioAsync(_api);
        var nico = await Cuentas.TatuadorAsync(_api, "Nico");
        var emma = await Cuentas.TatuadorAsync(_api, "Emma");
        await AceptarAsync(emma, await InvitarAsync(alkimya));

        // Act
        await Assert.ThrowsAsync<NoEncontradoException>(
            () => ComoAsync(nico, async t => { await t.IrseAsync(alkimya.Id); return 0; }));
        await Assert.ThrowsAsync<NoEncontradoException>(
            () => ComoAsync(nico, async t => { await t.IrseAsync(nico.EspacioId); return 0; }));

        // Assert
        Assert.Equal(emma.UsuarioId, Assert.Single(await ListaDelEstudioAsync(alkimya)).UsuarioId);
    }

    [Fact]
    public async Task SusEstudios_SoloLosSuyos_YDondeEstaHoy()
    {
        // Arrange
        var alkimya = await Cuentas.EstudioAsync(_api);
        var otro = await Cuentas.EstudioAsync(_api);
        var tercero = await Cuentas.EstudioAsync(_api);
        var nico = await Cuentas.TatuadorAsync(_api, "Nico");
        var emma = await Cuentas.TatuadorAsync(_api, "Emma");
        await AceptarAsync(nico, await InvitarAsync(alkimya));
        await AceptarAsync(nico, await InvitarAsync(otro));
        await AceptarAsync(emma, await InvitarAsync(tercero));
        await ComoAsync(nico, async t => { await t.IrseAsync(otro.Id); return 0; });

        // Act
        var deNico = await ComoAsync(nico, t => t.ListarAsync());

        // Assert: ni el que dejó, ni el de Emma.
        Assert.Equal(alkimya.Id, Assert.Single(deNico).EstudioId);
    }

    [Fact]
    public async Task EnUnEstudioAjeno_NoSeGuardaNadaDeOtro_YElMismoLinkNoSirveDosVeces()
    {
        // Arrange
        var alkimya = await Cuentas.EstudioAsync(_api);
        var otro = await Cuentas.EstudioAsync(_api);
        var nico = await Cuentas.TatuadorAsync(_api, "Nico");
        var emma = await Cuentas.TatuadorAsync(_api, "Emma");
        var huella = Huella(await InvitarAsync(alkimya));
        var opciones = new DbContextOptionsBuilder<TatoDbContext>().UseSqlServer(_api.BaseDeDatos.CadenaConexion).Options;

        // Act: el contexto de Alkimya no guarda nada de otro estudio (D-42).
        await using var deAlkimya = new EstudioAjeno(opciones, alkimya.Id);
        deAlkimya.Agregar(Integrante.Crear(otro.Id, nico.UsuarioId, Rol.Tatuador, Ahora));
        await Assert.ThrowsAsync<InvalidOperationException>(() => deAlkimya.GuardarCambiosAsync(CancellationToken.None));

        // Y dos personas con el mismo link a la vez: la segunda encuentra que ya se usó (RN-BLG-16).
        await using var primero = new EstudioAjeno(opciones, alkimya.Id);
        await using var segundo = new EstudioAjeno(opciones, alkimya.Id);
        var paraNico = (await primero.ObtenerInvitacionAsync(huella, CancellationToken.None))!;
        var paraEmma = (await segundo.ObtenerInvitacionAsync(huella, CancellationToken.None))!;
        paraNico.Usar(nico.UsuarioId, Ahora);
        paraEmma.Usar(emma.UsuarioId, Ahora);
        await primero.GuardarCambiosAsync(CancellationToken.None);
        var aDestiempo = await Assert.ThrowsAsync<ReglaDeNegocioException>(
            () => segundo.GuardarCambiosAsync(CancellationToken.None));

        // Assert
        Assert.Contains("ya se usó", aDestiempo.Message);
    }

    [Fact]
    public async Task PorHttp_UnTatuadorVeAceptaYSeVa()
    {
        // Arrange
        var duenio = await _api.IniciarSesionAsync();
        var tatuador = await _api.IniciarSesionAsync(deTatuador: true);
        var invitar = await duenio.PostAsync("/api/tatuadores/invitaciones", content: null);
        var codigo = (await invitar.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("codigo").GetString();

        // Act
        var ver = await tatuador.PostAsJsonAsync("/api/invitaciones/ver", new { codigo });
        var aceptar = await tatuador.PostAsJsonAsync("/api/invitaciones/aceptar", new { codigo });
        var tatuadoresDelEstudio = await duenio.GetFromJsonAsync<JsonElement>("/api/tatuadores");
        var susEstudios = await tatuador.GetFromJsonAsync<JsonElement>("/api/estudios");
        var irme = await tatuador.PostAsync(
            $"/api/estudios/{susEstudios[0].GetProperty("estudioId").GetString()}/irme", content: null);
        var despues = await tatuador.GetFromJsonAsync<JsonElement>("/api/estudios");

        // Assert
        Assert.Equal(HttpStatusCode.OK, ver.StatusCode);
        Assert.StartsWith("Estudio ", (await ver.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("estudio").GetString());
        Assert.Equal(HttpStatusCode.NoContent, aceptar.StatusCode);
        Assert.Equal(1, tatuadoresDelEstudio.GetArrayLength());
        Assert.Equal(1, susEstudios.GetArrayLength());
        Assert.Equal(HttpStatusCode.NoContent, irme.StatusCode);
        Assert.Equal(0, despues.GetArrayLength());
    }

    /// <summary>
    /// Corre el caso de uso con un contexto nuevo, como cada pedido, con la sesión del tatuador en su propio espacio.
    /// </summary>
    private async Task<T> ComoAsync<T>(TatuadorDePrueba tatuador, Func<EstudiosDelTatuador, Task<T>> accion)
    {
        await using var db = _api.BaseDeDatos.CrearContexto(tatuador.EspacioId);
        var opciones = new DbContextOptionsBuilder<TatoDbContext>().UseSqlServer(_api.BaseDeDatos.CadenaConexion).Options;
        var estudios = new EstudiosDelTatuador(
            new RepositorioEstudiosDelTatuador(db, opciones), new ConsultasTatuadores(db), tatuador.Sesion, _reloj);
        return await accion(estudios);
    }

    private Task<int> AceptarAsync(TatuadorDePrueba tatuador, string codigo) =>
        ComoAsync(tatuador, async t => { await t.AceptarAsync(codigo); return 0; });

    /// <summary>
    /// Genera una invitación como el Dueño del estudio, y devuelve el código del link.
    /// </summary>
    private async Task<string> InvitarAsync(EstudioDePrueba estudio)
    {
        await using var db = _api.BaseDeDatos.CrearContexto(estudio.Id);
        var tatuadores = new TatuadoresDelEstudio(
            new RepositorioTatuadores(db), new ConsultasTatuadores(db), new EstudioFalso(estudio.Id), estudio.Duenio, _reloj);
        return (await tatuadores.InvitarAsync()).Codigo;
    }

    private async Task<IReadOnlyList<TatuadorDelEstudio>> ListaDelEstudioAsync(EstudioDePrueba estudio)
    {
        await using var db = _api.BaseDeDatos.CrearContexto(estudio.Id);
        var tatuadores = new TatuadoresDelEstudio(
            new RepositorioTatuadores(db), new ConsultasTatuadores(db), new EstudioFalso(estudio.Id), estudio.Duenio, _reloj);
        return await tatuadores.ListarAsync();
    }

    private static string Huella(string codigo) => Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(codigo)));
}
