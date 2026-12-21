using Tato.Domain.Portfolio;

namespace Tato.Application.Portfolio;

/// <summary>
/// Caso de uso: anotar que alguien abrió una página del sitio o una de sus publicaciones (D-74, D-77, RN-BLG-14). Que
/// el mismo navegador cuente una sola vez cada 24 horas lo controla el sitio, que es quien lo recuerda.
/// </summary>
public sealed class RegistrarVisita
{
    private readonly IConsultasDelSitio _consultas;
    private readonly IRepositorioVisitas _visitas;
    private readonly TimeProvider _reloj;

    public RegistrarVisita(IConsultasDelSitio consultas, IRepositorioVisitas visitas, TimeProvider reloj)
    {
        _consultas = consultas;
        _visitas = visitas;
        _reloj = reloj;
    }

    /// <summary>
    /// False si la página o la publicación no existe o no se ve. De un robot no guarda nada, y no se lo dice.
    /// </summary>
    /// <param name="publicacionId">La publicación que se abrió, o null si se visitó la página.</param>
    public async Task<bool> EjecutarAsync(
        DireccionPublica direccion,
        Guid? publicacionId,
        DatosVisita datos,
        CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(datos);

        if (LectorDeVisitas.EsRobot(datos.UserAgent))
            return true;

        if (await _consultas.UbicarVisitaAsync(direccion, publicacionId, cancellationToken) is not { } lugar)
            return false;

        await _visitas.RegistrarAsync(
            Visita.Crear(
                lugar.EstudioId,
                lugar.PaginaId,
                publicacionId,
                _reloj.GetUtcNow(),
                LectorDeVisitas.LeerPais(datos.Pais),
                LectorDeVisitas.LeerOrigen(datos.UserAgent, datos.Referente, datos.Marca, datos.HostPropio)),
            cancellationToken);

        return true;
    }
}

/// <summary>
/// Lo que trae el pedido de una visita, sin interpretar. Nada de esto se guarda: solo el país y el origen que salen de acá.
/// </summary>
/// <param name="Referente">El sitio desde el que se abrió el link, si el navegador lo dice.</param>
/// <param name="Marca">La del link, por ejemplo «wsp» en ?de=wsp.</param>
/// <param name="Pais">El que dice Cloudflare según la IP (encabezado CF-IPCountry).</param>
public sealed record DatosVisita(string? UserAgent, string? Referente, string? Marca, string? Pais, string HostPropio);

/// <summary>
/// De qué estudio y de qué página es lo que se visitó.
/// </summary>
public sealed record LugarVisita(Guid EstudioId, Guid PaginaId);
