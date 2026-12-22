using Tato.Domain.Estudios;

namespace Tato.Application.Estudios;

/// <summary>
/// Caso de uso: dar de alta la cuenta de un tatuador con su propio espacio (D-78, D-79). En él es el Dueño, y nadie más
/// tiene cuenta ahí.
/// </summary>
public sealed class AltaTatuador
{
    private readonly IRegistroEstudios _registro;
    private readonly TimeProvider _reloj;

    public AltaTatuador(IRegistroEstudios registro, TimeProvider reloj)
    {
        _registro = registro;
        _reloj = reloj;
    }

    /// <summary>
    /// Crea la cuenta y su espacio. Como en <see cref="AltaUsuario"/>, los datos que el dominio rechaza lanzan
    /// ArgumentException, los problemas de la cuenta vuelven en el resultado, y la contraseña va aparte para que no
    /// termine en un log.
    /// </summary>
    public async Task<ResultadoAlta> EjecutarAsync(
        string email,
        string nombre,
        string plan,
        string contrasenia,
        CancellationToken cancellationToken = default)
    {
        var usuario = Usuario.Crear(email, nombre);
        var espacio = Estudio.Crear(usuario.Nombre, plan, tipo: TipoEspacio.Tatuador);
        var integrante = Integrante.Crear(espacio.Id, usuario.Id, Rol.Duenio, _reloj.GetUtcNow());

        return await _registro.AgregarTatuadorAsync(
            espacio,
            CatalogosIniciales.CrearEstilos(espacio.Id),
            CatalogosIniciales.CrearZonasCuerpo(espacio.Id),
            usuario,
            integrante,
            contrasenia,
            cancellationToken);
    }
}
