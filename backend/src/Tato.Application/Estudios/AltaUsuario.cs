using Tato.Domain.Estudios;

namespace Tato.Application.Estudios;

/// <summary>
/// Caso de uso: dar de alta un usuario en un estudio que ya existe (P-19). La cuenta de un tatuador se crea junto con su
/// espacio, con <see cref="AltaTatuador"/> (D-79).
/// </summary>
public sealed class AltaUsuario
{
    private readonly IRegistroEstudios _registro;

    public AltaUsuario(IRegistroEstudios registro)
    {
        _registro = registro;
    }

    /// <summary>
    /// Crea el usuario. Los datos que el dominio rechaza lanzan ArgumentException; los problemas de la cuenta
    /// (contraseña corta, email repetido) vuelven en el resultado.
    /// La contraseña va aparte de la solicitud porque el ToString de un record muestra todas sus propiedades:
    /// así no termina en un log si alguien registra la solicitud (doc 06, 7.4).
    /// </summary>
    public async Task<ResultadoAlta> EjecutarAsync(
        SolicitudAltaUsuario solicitud,
        string contrasenia,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(solicitud);

        var usuario = Usuario.Crear(solicitud.Email, solicitud.Nombre);
        var integrante = Integrante.Crear(solicitud.EstudioId, usuario.Id, solicitud.Roles);

        // Todo Tatuador tiene su perfil: es lo que muestra el blog (doc 07).
        var perfilTatuador = integrante.Roles.HasFlag(Rol.Tatuador)
            ? Tatuador.Crear(integrante, solicitud.NombreArtistico ?? string.Empty, instagram: solicitud.Instagram)
            : null;

        if (await _registro.ObtenerEstudioAsync(solicitud.EstudioId, cancellationToken) is not { } estudio)
            return ResultadoAlta.Fallido([$"No existe un estudio con el Id {solicitud.EstudioId}."]);

        if (estudio.Tipo == TipoEspacio.Tatuador)
            return ResultadoAlta.Fallido([$"«{estudio.Nombre}» es de un tatuador, que tiene una sola cuenta (D-79)."]);

        return await _registro.AgregarUsuarioAsync(usuario, integrante, perfilTatuador, contrasenia, cancellationToken);
    }
}

/// <summary>
/// Datos de un usuario nuevo. NombreArtistico e Instagram solo se usan si tiene el rol Tatuador.
/// </summary>
public sealed record SolicitudAltaUsuario(
    Guid EstudioId,
    string Email,
    string Nombre,
    Rol Roles,
    string? NombreArtistico = null,
    string? Instagram = null);
