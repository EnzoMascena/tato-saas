using Tato.Application.Comun;
using Tato.Application.Estudios;

namespace Tato.Application.Portfolio;

/// <summary>
/// Borra una publicación con sus fotos y sus archivos, en cualquier estado, y no se puede deshacer (D-65). Es la
/// excepción a «sin borrados operativos»: si un cliente retira su permiso, sus fotos no pueden quedar guardadas. Para
/// sacarla del sitio sin perderla sigue estando Ocultar (RN-BLG-06). Puede quien puede publicarla u ocultarla (D-51).
/// </summary>
public sealed class EliminarPublicacion
{
    private readonly IRepositorioPublicaciones _repositorio;
    private readonly IAlmacenamientoArchivos _almacenamiento;
    private readonly IUsuarioActual _usuarioActual;

    public EliminarPublicacion(
        IRepositorioPublicaciones repositorio,
        IAlmacenamientoArchivos almacenamiento,
        IUsuarioActual usuarioActual)
    {
        _repositorio = repositorio;
        _almacenamiento = almacenamiento;
        _usuarioActual = usuarioActual;
    }

    public async Task EjecutarAsync(Guid id, string version, CancellationToken cancellationToken = default)
    {
        var publicacion = await _repositorio.ObtenerAsync(id, cancellationToken)
            ?? throw new NoEncontradoException("La publicación no existe.");

        PermisosPublicaciones.ExigirPublicarUOcultar(_usuarioActual, publicacion);

        var claves = publicacion.Fotos.SelectMany(f => ClavesFotos.Todas(publicacion.EstudioId, f.Id)).ToList();

        // Primero la base: si falla, la publicación sigue entera, con sus archivos.
        await _repositorio.EliminarAsync(publicacion, version, cancellationToken);

        // Después los archivos. Si esto falla, quedan archivos que nadie muestra, pero nada se rompe.
        await ArchivosDeFotos.BorrarAsync(_almacenamiento, claves);
    }
}
