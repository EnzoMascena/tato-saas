using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Tato.IntegrationTests.Portfolio;

namespace Tato.IntegrationTests.Api;

/// <summary>
/// La suspensión de usuarios por HTTP (D-69, RN-BLG-18): un suspendido no puede iniciar sesión y sus páginas siguen
/// visibles. Ojo con el límite de 5 logins por minuto: esta clase hace 3.
/// </summary>
public sealed class SuspensionApiTests : IClassFixture<ApiFixture>
{
    private readonly ApiFixture _api;

    public SuspensionApiTests(ApiFixture api)
    {
        _api = api;
    }

    [Fact]
    public async Task Login_Suspendido_Responde403ConElMotivoSoloConLaContraseniaCorrecta()
    {
        // Arrange
        var cuenta = await _api.CrearDuenioAsync();
        await CambiarSuspensionAsync(cuenta, suspendido: true);
        using var cliente = _api.CrearCliente();

        // Act
        var incorrecta = await ApiFixture.IntentarLoginAsync(cliente, cuenta.Email, "una-contrasenia-incorrecta");
        var correcta = await ApiFixture.IntentarLoginAsync(cliente, cuenta.Email, cuenta.Contrasenia);

        // Assert: con la incorrecta, lo mismo que cualquier cuenta, así no se sabe cuáles están suspendidas.
        Assert.Equal(HttpStatusCode.Unauthorized, incorrecta.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, correcta.StatusCode);
        var problema = await correcta.Content.ReadFromJsonAsync<ProblemDetails>();
        Assert.Contains("suspendida", problema!.Detail);
    }

    [Fact]
    public async Task Login_Reactivado_Responde204()
    {
        // Arrange
        var cuenta = await _api.CrearDuenioAsync();
        await CambiarSuspensionAsync(cuenta, suspendido: true);
        await CambiarSuspensionAsync(cuenta, suspendido: false);
        using var cliente = _api.CrearCliente();

        // Act
        var login = await ApiFixture.IntentarLoginAsync(cliente, cuenta.Email, cuenta.Contrasenia);

        // Assert
        Assert.Equal(HttpStatusCode.NoContent, login.StatusCode);
    }

    [Fact]
    public async Task Pagina_ConSuDuenioSuspendido_SigueVisible()
    {
        // Arrange: por ahora la suspensión no castiga la página pública (D-69).
        var cuenta = await _api.CrearDuenioAsync();
        var panel = Panel.DelEstudio(_api.BaseDeDatos, cuenta.EstudioId, UsuarioFalso.Duenio(), _api.Almacenamiento);
        var (_, direccion) = await panel.CrearPaginaVisibleAsync(delEstudio: true, $"Alkimya {Guid.NewGuid():N}");
        await CambiarSuspensionAsync(cuenta, suspendido: true);
        using var cliente = _api.CrearCliente();

        // Act
        var respuesta = await cliente.GetAsync($"/api/publico/paginas/{direccion}");

        // Assert
        Assert.Equal(HttpStatusCode.OK, respuesta.StatusCode);
    }

    private async Task CambiarSuspensionAsync(CuentaDePrueba cuenta, bool suspendido)
    {
        await using var db = _api.BaseDeDatos.CrearContexto(cuenta.EstudioId);
        var usuario = await db.Usuarios.SingleAsync(u => u.Email == cuenta.Email);

        if (suspendido)
            usuario.Suspender();
        else
            usuario.Reactivar();

        await db.SaveChangesAsync();
    }
}
