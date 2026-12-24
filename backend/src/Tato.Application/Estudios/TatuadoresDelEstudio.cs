using Tato.Application.Comun;
using Tato.Domain.Estudios;

namespace Tato.Application.Estudios;

/// <summary>
/// Caso de uso: «Tatuadores del estudio», para un Dueño (doc 07, 8; D-78). Invita con un link, ve quiénes se sumaron y
/// saca a uno. El espacio de un tatuador no invita: el dominio lo frena (D-79).
/// </summary>
public sealed class TatuadoresDelEstudio
{
    private readonly IRepositorioTatuadores _repositorio;
    private readonly IConsultasTatuadores _consultas;
    private readonly IEstudioActual _estudio;
    private readonly IUsuarioActual _usuario;
    private readonly TimeProvider _reloj;

    public TatuadoresDelEstudio(
        IRepositorioTatuadores repositorio,
        IConsultasTatuadores consultas,
        IEstudioActual estudio,
        IUsuarioActual usuario,
        TimeProvider reloj)
    {
        _repositorio = repositorio;
        _consultas = consultas;
        _estudio = estudio;
        _usuario = usuario;
        _reloj = reloj;
    }

    /// <summary>
    /// Genera el link de invitación (RN-BLG-16). El código vuelve esta única vez: en la base queda solo su huella (D-81).
    /// </summary>
    public async Task<InvitacionGenerada> InvitarAsync(CancellationToken cancellationToken = default)
    {
        ExigirDuenio();

        var estudio = await _repositorio.ObtenerEstudioAsync(_estudio.EstudioId!.Value, cancellationToken)
            ?? throw new NoEncontradoException("El estudio no existe.");
        var codigo = CodigoInvitacion.Nuevo();
        var invitacion = Invitacion.Crear(
            estudio, _usuario.UsuarioId!.Value, CodigoInvitacion.Huella(codigo), _reloj.GetUtcNow());

        await _repositorio.AgregarAsync(invitacion, cancellationToken);

        return new InvitacionGenerada(codigo, invitacion.VenceEn);
    }

    /// <summary>
    /// Los que están hoy. También la ve un Administrativo: carga los trabajos y elige quién los hizo (D-82).
    /// </summary>
    public Task<IReadOnlyList<TatuadorDelEstudio>> ListarAsync(CancellationToken cancellationToken = default)
    {
        if (!_usuario.EsDuenio && !_usuario.EsAdministrativo)
            throw new AccesoDenegadoException("Los tatuadores del estudio los ve un Dueño o un Administrativo.");

        return _consultas.ListarAsync(cancellationToken);
    }

    /// <summary>
    /// Lo saca del estudio (RN-BLG-16). No se borra: queda cuándo se fue, y el crédito de sus trabajos (D-78).
    /// </summary>
    public async Task SacarAsync(Guid usuarioId, CancellationToken cancellationToken = default)
    {
        ExigirDuenio();

        var tatuador = await _repositorio.ObtenerTatuadorAsync(usuarioId, cancellationToken)
            ?? throw new NoEncontradoException("Ese tatuador no está en el estudio.");

        tatuador.Irse(_reloj.GetUtcNow());
        await _repositorio.GuardarCambiosAsync(cancellationToken);
    }

    // Invitar y sacar son de los Dueños (doc 07, 5).
    private void ExigirDuenio()
    {
        if (!_usuario.EsDuenio)
            throw new AccesoDenegadoException("Solo un Dueño gestiona los tatuadores del estudio.");
    }
}

/// <summary>
/// El código del link de invitación, que se ve una sola vez, y hasta cuándo sirve.
/// </summary>
public sealed record InvitacionGenerada(string Codigo, DateTimeOffset VenceEn);
