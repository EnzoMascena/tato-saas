using Tato.Domain.Estudios;

namespace Tato.Application.Estudios;

/// <summary>
/// Caso de uso: dar de alta un usuario en un estudio que ya existe (P-19). La cuenta de un tatuador se crea junto con su
/// espacio, con <see cref="AltaTatuador"/> (D-79).
/// </summary>
public sealed class AltaUsuario
{
    private readonly IRegistroEstudios _registro;
    private readonly TimeProvider _reloj;

    public AltaUsuario(IRegistroEstudios registro, TimeProvider reloj)
    {
        _registro = registro;
        _reloj = reloj;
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
        var integrante = Integrante.Crear(solicitud.EstudioId, usuario.Id, solicitud.Roles, _reloj.GetUtcNow());

        if (integrante.Roles == Rol.Tatuador)
            return ResultadoAlta.Fallido(["La cuenta de un tatuador se crea con alta-tatuador (D-79)."]);

        if (await _registro.ObtenerEstudioAsync(solicitud.EstudioId, cancellationToken) is not { } estudio)
            return ResultadoAlta.Fallido([$"No existe un estudio con el Id {solicitud.EstudioId}."]);

        if (estudio.Tipo == TipoEspacio.Tatuador)
            return ResultadoAlta.Fallido([$"«{estudio.Nombre}» es de un tatuador, que tiene una sola cuenta (D-79)."]);

        return await _registro.AgregarUsuarioAsync(usuario, integrante, contrasenia, cancellationToken);
    }
}

/// <summary>
/// Datos de un usuario nuevo de un estudio.
/// </summary>
public sealed record SolicitudAltaUsuario(Guid EstudioId, string Email, string Nombre, Rol Roles);
