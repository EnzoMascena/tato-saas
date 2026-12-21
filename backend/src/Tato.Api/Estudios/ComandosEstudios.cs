using System.Text;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Tato.Application.Estudios;
using Tato.Domain.Estudios;

namespace Tato.Api.Estudios;

/// <summary>
/// Comandos de consola para dar de alta y administrar estudios y usuarios (P-19, D-76). No hay registro: las cuentas
/// las crea y las administra el desarrollador, en su máquina o en el servidor. Desde la carpeta backend:
/// <code>
/// dotnet run --project src/Tato.Api -- alta-estudio
/// dotnet run --project src/Tato.Api -- editar-usuario
/// </code>
/// </summary>
public static class ComandosEstudios
{
    private static readonly Dictionary<string, Func<IServiceProvider, Task<int>>> Comandos = new()
    {
        ["alta-estudio"] = AltaEstudioAsync,
        ["alta-usuario"] = AltaUsuarioAsync,
        ["alta-tatuador"] = AltaTatuadorAsync,
        ["listar-estudios"] = ListarEstudiosAsync,
        ["editar-estudio"] = EditarEstudioAsync,
        ["listar-usuarios"] = ListarUsuariosAsync,
        ["editar-usuario"] = EditarUsuarioAsync,
        ["cambiar-contrasenia"] = CambiarContraseniaAsync,
        ["suspender-usuario"] = servicios => CambiarSuspensionAsync(servicios, suspender: true),
        ["reactivar-usuario"] = servicios => CambiarSuspensionAsync(servicios, suspender: false),
    };

    public static bool EsComando(string[] args) => args.Length > 0 && Comandos.ContainsKey(args[0]);

    /// <summary>
    /// Ejecuta el comando y devuelve el código de salida: 0 si salió bien, 1 si no.
    /// </summary>
    public static async Task<int> EjecutarAsync(IServiceProvider servicios, string[] args)
    {
        await using var alcance = servicios.CreateAsyncScope();

        try
        {
            return await Comandos[args[0]](alcance.ServiceProvider);
        }
        catch (ArgumentException ex)
        {
            // Las validaciones del dominio llegan como ArgumentException: se muestra el motivo.
            Console.Error.WriteLine($"Error: {ex.Message}");
            return 1;
        }
    }

    private static async Task<int> AltaEstudioAsync(IServiceProvider servicios)
    {
        Console.WriteLine("Alta de estudio");

        var nombre = Preguntar("Nombre del estudio");
        var plan = Preguntar("Plan (por ejemplo, piloto)");
        var zonaHoraria = PreguntarOpcional($"Zona horaria (Enter para {Estudio.ZonaHorariaPorDefecto})");

        var id = await servicios.GetRequiredService<AltaEstudio>().EjecutarAsync(nombre, plan, zonaHoraria);

        Console.WriteLine($"Estudio creado. Id: {id}");
        Console.WriteLine("Guardá el Id: lo pide alta-usuario.");
        return 0;
    }

    private static async Task<int> AltaUsuarioAsync(IServiceProvider servicios)
    {
        Console.WriteLine("Alta de usuario de un estudio (para un tatuador, alta-tatuador)");

        if (!Guid.TryParse(Preguntar("Id del estudio"), out var estudioId))
        {
            Console.Error.WriteLine("Error: el Id del estudio no tiene formato de UUID.");
            return 1;
        }

        var email = Preguntar("Email");
        var nombre = Preguntar("Nombre");

        // Enum.TryParse acepta varios roles separados por coma, por ejemplo "Duenio, Tatuador".
        var textoRoles = Preguntar("Roles (Duenio, Tatuador, Administrativo; separados por coma)");

        if (!Enum.TryParse<Rol>(textoRoles, ignoreCase: true, out var roles))
        {
            Console.Error.WriteLine("Error: no se reconocen los roles.");
            return 1;
        }

        string? nombreArtistico = null;
        string? instagram = null;

        if (roles.HasFlag(Rol.Tatuador))
        {
            nombreArtistico = Preguntar("Nombre artístico");
            instagram = PreguntarOpcional("Instagram (Enter para omitir)");
        }

        if (PedirContrasenia(servicios) is not { } contrasenia)
            return 1;

        var solicitud = new SolicitudAltaUsuario(estudioId, email, nombre, roles, nombreArtistico, instagram);
        var resultado = await servicios.GetRequiredService<AltaUsuario>().EjecutarAsync(solicitud, contrasenia);

        return Informar(resultado, "Usuario creado: ya puede iniciar sesión.");
    }

    private static async Task<int> AltaTatuadorAsync(IServiceProvider servicios)
    {
        Console.WriteLine("Alta de tatuador, con su propia página");

        var email = Preguntar("Email");
        var nombre = Preguntar("Nombre");
        var plan = Preguntar("Plan (por ejemplo, piloto)");

        if (PedirContrasenia(servicios) is not { } contrasenia)
            return 1;

        var resultado = await servicios.GetRequiredService<AltaTatuador>().EjecutarAsync(email, nombre, plan, contrasenia);

        return Informar(resultado, "Tatuador creado: ya puede iniciar sesión y armar su página.");
    }

    private static async Task<int> ListarEstudiosAsync(IServiceProvider servicios)
    {
        var estudios = await servicios.GetRequiredService<AdministracionPorConsola>().ListarEstudiosAsync();

        foreach (var e in estudios)
            Console.WriteLine($"{e.Id}  {e.Nombre}  ({e.Tipo}, plan {e.Plan}, {e.ZonaHoraria}, hasta {e.MaxFotosPorPublicacion} fotos)");

        Console.WriteLine($"{estudios.Count} estudio(s).");
        return 0;
    }

    private static async Task<int> EditarEstudioAsync(IServiceProvider servicios)
    {
        Console.WriteLine("Editar estudio (Enter deja cada dato como está)");

        var administracion = servicios.GetRequiredService<AdministracionPorConsola>();

        if (!Guid.TryParse(Preguntar("Id del estudio"), out var estudioId))
        {
            Console.Error.WriteLine("Error: el Id del estudio no tiene formato de UUID.");
            return 1;
        }

        var actual = (await administracion.ListarEstudiosAsync()).SingleOrDefault(e => e.Id == estudioId);

        if (actual is null)
        {
            Console.Error.WriteLine($"Error: no existe un estudio con el Id {estudioId}.");
            return 1;
        }

        var nombre = PreguntarOpcional($"Nombre (Enter para dejar «{actual.Nombre}»)");
        var plan = PreguntarOpcional($"Plan (Enter para dejar «{actual.Plan}»)");
        var zonaHoraria = PreguntarOpcional($"Zona horaria (Enter para dejar {actual.ZonaHoraria})");
        var textoMaxFotos = PreguntarOpcional(
            $"Máximo de fotos por publicación (Enter para dejar {actual.MaxFotosPorPublicacion})");
        int? maxFotos = null;

        if (textoMaxFotos is not null)
        {
            if (!int.TryParse(textoMaxFotos, out var numero))
            {
                Console.Error.WriteLine("Error: el máximo de fotos tiene que ser un número.");
                return 1;
            }

            maxFotos = numero;
        }

        var resultado = await administracion.EditarEstudioAsync(
            estudioId, new CambiosEstudio(nombre, plan, zonaHoraria, maxFotos));

        return Informar(resultado, "Estudio actualizado.");
    }

    private static async Task<int> ListarUsuariosAsync(IServiceProvider servicios)
    {
        var textoEstudio = PreguntarOpcional("Id del estudio (Enter para todos)");
        Guid? estudioId = null;

        if (textoEstudio is not null)
        {
            if (!Guid.TryParse(textoEstudio, out var id))
            {
                Console.Error.WriteLine("Error: el Id del estudio no tiene formato de UUID.");
                return 1;
            }

            estudioId = id;
        }

        var usuarios = await servicios.GetRequiredService<AdministracionPorConsola>().ListarUsuariosAsync(estudioId);

        foreach (var u in usuarios)
        {
            var suspendido = u.Suspendido ? "  SUSPENDIDO" : string.Empty;
            var lugar = u.Tipo == TipoEspacio.Tatuador ? "(Tatuador, con su página)" : $"({u.Roles})  en {u.Estudio}";
            Console.WriteLine($"{u.Email}  {u.Nombre}  {lugar}{suspendido}");
        }

        Console.WriteLine($"{usuarios.Count} usuario(s).");
        return 0;
    }

    private static async Task<int> EditarUsuarioAsync(IServiceProvider servicios)
    {
        Console.WriteLine("Editar usuario (Enter deja cada dato como está)");

        var administracion = servicios.GetRequiredService<AdministracionPorConsola>();
        var email = Preguntar("Email del usuario");
        var actual = (await administracion.ListarUsuariosAsync(estudioId: null))
            .SingleOrDefault(u => string.Equals(u.Email, email, StringComparison.OrdinalIgnoreCase));

        if (actual is null)
        {
            Console.Error.WriteLine($"Error: no hay ningún usuario con el email {email}.");
            return 1;
        }

        var emailNuevo = PreguntarOpcional($"Email para iniciar sesión (Enter para dejar {actual.Email})");
        var nombre = PreguntarOpcional($"Nombre (Enter para dejar «{actual.Nombre}»)");
        // La cuenta de un tatuador no tiene roles para elegir (D-79).
        var textoRoles = actual.Tipo == TipoEspacio.Tatuador ? null : PreguntarOpcional(
            $"Roles: Duenio, Tatuador, Administrativo, separados por coma (Enter para dejar «{actual.Roles}»)");
        Rol? roles = null;
        string? nombreArtistico = null;

        if (textoRoles is not null)
        {
            if (!Enum.TryParse<Rol>(textoRoles, ignoreCase: true, out var rolesNuevos))
            {
                Console.Error.WriteLine("Error: no se reconocen los roles.");
                return 1;
            }

            roles = rolesNuevos;

            // Todo Tatuador tiene su perfil: si recién pasa a serlo, puede que haya que crearlo.
            if (rolesNuevos.HasFlag(Rol.Tatuador) && !actual.Roles.HasFlag(Rol.Tatuador))
                nombreArtistico = PreguntarOpcional("Nombre artístico (Enter si ya tenía perfil de tatuador)");
        }

        var resultado = await administracion.EditarUsuarioAsync(
            actual.Email, new CambiosUsuario(emailNuevo, nombre, roles, nombreArtistico));

        return Informar(resultado, "Usuario actualizado. Si tenía la sesión abierta, ve los cambios en hasta 30 minutos.");
    }

    private static async Task<int> CambiarContraseniaAsync(IServiceProvider servicios)
    {
        Console.WriteLine("Cambiar la contraseña");

        var email = Preguntar("Email del usuario");

        if (PedirContrasenia(servicios) is not { } contrasenia)
            return 1;

        var resultado = await servicios.GetRequiredService<AdministracionPorConsola>()
            .CambiarContraseniaAsync(email, contrasenia);

        return Informar(resultado, "Contraseña cambiada. Sus sesiones abiertas se cierran en hasta 30 minutos.");
    }

    /// <summary>
    /// Suspende o reactiva un usuario (D-69). Suspendido, no puede iniciar sesión, y sus páginas siguen visibles.
    /// </summary>
    private static async Task<int> CambiarSuspensionAsync(IServiceProvider servicios, bool suspender)
    {
        var email = Preguntar("Email del usuario");
        var administracion = servicios.GetRequiredService<AdministracionPorConsola>();

        return suspender
            ? Informar(
                await administracion.SuspenderAsync(email),
                "Usuario suspendido: no puede iniciar sesión, y sus sesiones abiertas se cierran en hasta 30 minutos. " +
                "Sus páginas siguen visibles.")
            : Informar(await administracion.ReactivarAsync(email), "Usuario reactivado: ya puede iniciar sesión.");
    }

    /// <summary>
    /// Pide la contraseña dos veces, sin mostrarla. Devuelve null si no coinciden.
    /// </summary>
    private static string? PedirContrasenia(IServiceProvider servicios)
    {
        // El largo mínimo sale de la configuración de Identity, no de un número repetido acá.
        var largoMinimo = servicios.GetRequiredService<IOptions<IdentityOptions>>().Value.Password.RequiredLength;
        var contrasenia = LeerOculto($"Contraseña (mínimo {largoMinimo} caracteres)");

        if (contrasenia == LeerOculto("Repetí la contraseña"))
            return contrasenia;

        Console.Error.WriteLine("Error: las contraseñas no coinciden.");
        return null;
    }

    /// <summary>
    /// Muestra el mensaje si salió bien, o los errores si no, y devuelve el código de salida.
    /// </summary>
    private static int Informar(ResultadoAlta resultado, string mensajeExito)
    {
        if (resultado.Exito)
        {
            Console.WriteLine(mensajeExito);
            return 0;
        }

        foreach (var error in resultado.Errores)
            Console.Error.WriteLine($"Error: {error}");

        return 1;
    }

    private static string Preguntar(string etiqueta)
    {
        Console.Write($"{etiqueta}: ");
        return Console.ReadLine()?.Trim() ?? string.Empty;
    }

    private static string? PreguntarOpcional(string etiqueta)
    {
        var respuesta = Preguntar(etiqueta);
        return respuesta.Length == 0 ? null : respuesta;
    }

    /// <summary>
    /// Lee un texto sin mostrarlo en pantalla. Si la entrada viene de un archivo o de un pipe, la lee normal.
    /// </summary>
    private static string LeerOculto(string etiqueta)
    {
        Console.Write($"{etiqueta}: ");

        if (Console.IsInputRedirected)
            return Console.ReadLine() ?? string.Empty;

        var texto = new StringBuilder();

        while (true)
        {
            var tecla = Console.ReadKey(intercept: true);

            if (tecla.Key == ConsoleKey.Enter)
                break;

            if (tecla.Key == ConsoleKey.Backspace)
            {
                if (texto.Length > 0)
                    texto.Length--;

                continue;
            }

            if (!char.IsControl(tecla.KeyChar))
                texto.Append(tecla.KeyChar);
        }

        Console.WriteLine();
        return texto.ToString();
    }
}
