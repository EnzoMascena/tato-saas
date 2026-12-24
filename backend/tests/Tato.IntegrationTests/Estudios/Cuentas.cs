using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Tato.Application.Estudios;
using Tato.Domain.Estudios;
using Tato.Infrastructure.Estudios;
using Tato.IntegrationTests.Api;
using Tato.IntegrationTests.Portfolio;

namespace Tato.IntegrationTests.Estudios;

/// <summary>
/// Cuentas para los tests de Estudios, dadas de alta como por consola, con la sesión falsa de cada una.
/// </summary>
internal static class Cuentas
{
    /// <summary>
    /// Un estudio con su Dueño.
    /// </summary>
    public static async Task<EstudioDePrueba> EstudioAsync(ApiFixture api)
    {
        var cuenta = await api.CrearDuenioAsync();
        return new(cuenta.EstudioId, UsuarioFalso.Duenio() with { UsuarioId = await UsuarioIdAsync(api, cuenta.Email) });
    }

    /// <summary>
    /// La cuenta de un tatuador con su espacio, como alta-tatuador, y su sesión, que es la de su espacio (D-79).
    /// </summary>
    public static async Task<TatuadorDePrueba> TatuadorAsync(ApiFixture api, string nombre)
    {
        var email = $"{Guid.NewGuid():N}@tato.test";
        using var alcance = api.Servicios.CreateScope();
        var alta = await alcance.ServiceProvider.GetRequiredService<AltaTatuador>()
            .EjecutarAsync(email, nombre, "starter", Guid.NewGuid().ToString("N"));
        Assert.True(alta.Exito, string.Join(" ", alta.Errores));

        var usuarioId = await UsuarioIdAsync(api, email);
        var espacioId = (await alcance.ServiceProvider.GetRequiredService<AdministracionPorConsola>()
            .ListarUsuariosAsync(estudioId: null)).Single(u => u.Email == email).EstudioId;
        return new(usuarioId, espacioId, UsuarioFalso.Tatuador() with { UsuarioId = usuarioId });
    }

    /// <summary>
    /// Un tatuador que ya se sumó a ese estudio, directo en la base, sin invitación.
    /// </summary>
    public static async Task<TatuadorDePrueba> TatuadorSumadoAsync(ApiFixture api, Guid estudioId, string nombre)
    {
        var tatuador = await TatuadorAsync(api, nombre);
        await SumarAsync(api, estudioId, tatuador.UsuarioId);
        return tatuador;
    }

    public static async Task SumarAsync(ApiFixture api, Guid estudioId, Guid usuarioId)
    {
        await using var db = api.BaseDeDatos.CrearContexto(estudioId);
        db.Integrantes.Add(Integrante.Crear(estudioId, usuarioId, Rol.Tatuador, DateTimeOffset.UtcNow));
        await db.SaveChangesAsync();
    }

    public static async Task SeVaAsync(ApiFixture api, Guid estudioId, Guid usuarioId)
    {
        await using var db = api.BaseDeDatos.CrearContexto(estudioId);
        (await db.Integrantes.SingleAsync(i => i.UsuarioId == usuarioId)).Irse(DateTimeOffset.UtcNow);
        await db.SaveChangesAsync();
    }

    private static async Task<Guid> UsuarioIdAsync(ApiFixture api, string email)
    {
        using var alcance = api.Servicios.CreateScope();
        return (await alcance.ServiceProvider.GetRequiredService<UserManager<CuentaUsuario>>().FindByEmailAsync(email))!.Id;
    }
}

internal sealed record EstudioDePrueba(Guid Id, UsuarioFalso Duenio);

internal sealed record TatuadorDePrueba(Guid UsuarioId, Guid EspacioId, UsuarioFalso Sesion);
