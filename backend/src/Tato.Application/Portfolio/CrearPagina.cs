using Tato.Application.Estudios;
using Tato.Domain.Comun;
using Tato.Domain.Portfolio;

namespace Tato.Application.Portfolio;

/// <summary>
/// Caso de uso: crear la página de la sesión, que es del estudio o del tatuador según la cuenta (D-79). Nace oculta y su
/// dirección sale del nombre (RN-BLG-07). Cada espacio tiene una sola (D-49).
/// </summary>
public sealed class CrearPagina
{
    private readonly IRepositorioPaginas _repositorio;
    private readonly IEstudioActual _estudioActual;
    private readonly IUsuarioActual _usuarioActual;
    private readonly TimeProvider _reloj;

    public CrearPagina(
        IRepositorioPaginas repositorio,
        IEstudioActual estudioActual,
        IUsuarioActual usuarioActual,
        TimeProvider reloj)
    {
        _repositorio = repositorio;
        _estudioActual = estudioActual;
        _usuarioActual = usuarioActual;
        _reloj = reloj;
    }

    /// <summary>
    /// Crea la página y devuelve su Id.
    /// </summary>
    public async Task<Guid> EjecutarAsync(DatosPagina datos, CancellationToken cancellationToken = default)
    {
        var estudioId = _estudioActual.EstudioId
            ?? throw new InvalidOperationException("No hay un estudio en la sesión.");

        PermisosPaginas.ExigirGestionar(_usuarioActual);

        // El dominio valida los datos y arma la dirección con el nombre, sin ir a la base.
        var pagina = PaginaPublica.Crear(estudioId, !_usuarioActual.EsTatuador, datos, _reloj.GetUtcNow());

        if (await _repositorio.ExisteAsync(cancellationToken))
            throw new ReglaDeNegocioException(
                "D-49", pagina.EsDelEstudio ? "El estudio ya tiene su página." : "Ya tenés tu página.");

        if (await _repositorio.DireccionEnUsoAsync(pagina.Direccion, cancellationToken))
            throw new ReglaDeNegocioException(
                "RN-BLG-07",
                $"La dirección «{pagina.Direccion}» ya la usa otra página. Como sale del nombre, probá con otro.");

        await _repositorio.AgregarAsync(pagina, cancellationToken);

        return pagina.Id;
    }
}
