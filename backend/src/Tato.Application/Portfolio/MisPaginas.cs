using Tato.Application.Estudios;

namespace Tato.Application.Portfolio;

/// <summary>
/// Caso de uso: la página que gestiona la persona de la sesión, para la pantalla «Mi página». La lista viene vacía si
/// todavía no la creó, o si no la gestiona.
/// </summary>
public sealed class MisPaginas
{
    private readonly IConsultasPaginas _consultas;
    private readonly IUsuarioActual _usuarioActual;

    public MisPaginas(IConsultasPaginas consultas, IUsuarioActual usuarioActual)
    {
        _consultas = consultas;
        _usuarioActual = usuarioActual;
    }

    public async Task<IReadOnlyList<PaginaDetalle>> EjecutarAsync(CancellationToken cancellationToken = default) =>
        PermisosPaginas.PuedeGestionar(_usuarioActual) ? await _consultas.ListarAsync(cancellationToken) : [];
}
