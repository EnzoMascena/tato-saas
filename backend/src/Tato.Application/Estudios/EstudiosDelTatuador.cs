using Tato.Application.Comun;
using Tato.Domain.Comun;
using Tato.Domain.Estudios;

namespace Tato.Application.Estudios;

/// <summary>
/// Caso de uso: los estudios de un tatuador, de su lado (D-78, RN-BLG-16). Ve y acepta una invitación, ve en qué
/// estudios está y se va de uno. Su sesión es la de su propio espacio (D-79): lo de cada estudio se guarda con un
/// contexto limitado a ese estudio (D-81).
/// </summary>
public sealed class EstudiosDelTatuador
{
    private readonly IRepositorioEstudiosDelTatuador _repositorio;
    private readonly IConsultasTatuadores _consultas;
    private readonly IUsuarioActual _usuario;
    private readonly TimeProvider _reloj;

    public EstudiosDelTatuador(
        IRepositorioEstudiosDelTatuador repositorio,
        IConsultasTatuadores consultas,
        IUsuarioActual usuario,
        TimeProvider reloj)
    {
        _repositorio = repositorio;
        _consultas = consultas;
        _usuario = usuario;
        _reloj = reloj;
    }

    /// <summary>
    /// De qué estudio es la invitación y hasta cuándo sirve, sin usarla.
    /// </summary>
    public async Task<InvitacionParaAceptar> VerInvitacionAsync(string codigo, CancellationToken cancellationToken = default)
    {
        ExigirCuentaDeTatuadorParaSumarse();

        var invitacion = await LeerInvitacionAsync(codigo, cancellationToken);
        invitacion.ExigirVigente(_reloj.GetUtcNow());
        var estudio = await _repositorio.ObtenerEstudioAsync(invitacion.EstudioId, cancellationToken)
            ?? throw new NoEncontradoException("Esta invitación no existe.");

        return new InvitacionParaAceptar(estudio.Nombre, invitacion.VenceEn);
    }

    /// <summary>
    /// Se suma al estudio como Tatuador, o vuelve si se había ido, y la invitación queda usada (RN-BLG-16). Si ya es
    /// parte, la invitación no se gasta.
    /// </summary>
    public async Task AceptarAsync(string codigo, CancellationToken cancellationToken = default)
    {
        ExigirCuentaDeTatuadorParaSumarse();

        var huella = CodigoInvitacion.Huella(codigo);
        var estudioId = (await LeerInvitacionAsync(codigo, cancellationToken)).EstudioId;
        var usuarioId = _usuario.UsuarioId!.Value;
        var ahora = _reloj.GetUtcNow();

        await using var estudio = _repositorio.EnElEstudio(estudioId);
        var invitacion = await estudio.ObtenerInvitacionAsync(huella, cancellationToken)
            ?? throw new NoEncontradoException("Esta invitación no existe.");

        invitacion.Usar(usuarioId, ahora);

        if (await estudio.ObtenerIntegranteAsync(usuarioId, cancellationToken) is { } integrante)
            integrante.Volver(ahora);
        else
            estudio.Agregar(Integrante.Crear(estudioId, usuarioId, Rol.Tatuador, ahora));

        await estudio.GuardarCambiosAsync(cancellationToken);
    }

    public Task<IReadOnlyList<EstudioDelTatuador>> ListarAsync(CancellationToken cancellationToken = default)
    {
        ExigirCuentaDeTatuador();
        return _consultas.ListarEstudiosAsync(_usuario.UsuarioId!.Value, cancellationToken);
    }

    /// <summary>
    /// Se va del estudio cuando quiere (RN-BLG-16). No se borra: queda cuándo se fue (D-78).
    /// </summary>
    public async Task IrseAsync(Guid estudioId, CancellationToken cancellationToken = default)
    {
        ExigirCuentaDeTatuador();

        await using var estudio = _repositorio.EnElEstudio(estudioId);
        var integrante = await estudio.ObtenerIntegranteAsync(_usuario.UsuarioId!.Value, cancellationToken);

        // En su propio espacio es el Dueño: de ahí no se va.
        if (integrante is not { Roles: Rol.Tatuador, SeFueEn: null })
            throw new NoEncontradoException("No estás en ese estudio.");

        integrante.Irse(_reloj.GetUtcNow());
        await estudio.GuardarCambiosAsync(cancellationToken);
    }

    private async Task<Invitacion> LeerInvitacionAsync(string codigo, CancellationToken cancellationToken) =>
        await _repositorio.LeerInvitacionAsync(CodigoInvitacion.Huella(codigo), cancellationToken)
        ?? throw new NoEncontradoException("Esta invitación no existe.");

    // Una cuenta es de un estudio o de un tatuador, nunca de los dos: la de un estudio no se suma a otro (D-79).
    private void ExigirCuentaDeTatuadorParaSumarse()
    {
        if (!_usuario.EsTatuador)
            throw new ReglaDeNegocioException("RN-BLG-16", "Esta invitación es para la cuenta de un tatuador.");
    }

    private void ExigirCuentaDeTatuador()
    {
        if (!_usuario.EsTatuador)
            throw new AccesoDenegadoException("Solo la cuenta de un tatuador está en estudios.");
    }
}

/// <summary>
/// Lo que se muestra antes de aceptar una invitación: de qué estudio es y hasta cuándo sirve.
/// </summary>
public sealed record InvitacionParaAceptar(string Estudio, DateTimeOffset VenceEn);
