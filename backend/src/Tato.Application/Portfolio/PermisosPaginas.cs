using Tato.Application.Comun;
using Tato.Application.Estudios;

namespace Tato.Application.Portfolio;

/// <summary>
/// Quién gestiona la página de la sesión (doc 07, sección 5): los Dueños. Un tatuador es el Dueño de su espacio (D-79).
/// Gestionar es crearla, cambiar sus datos y su dirección, y mostrarla u ocultarla.
/// </summary>
internal static class PermisosPaginas
{
    public static bool PuedeGestionar(IUsuarioActual usuario) => usuario.EsDuenio;

    public static void ExigirGestionar(IUsuarioActual usuario)
    {
        if (!PuedeGestionar(usuario))
            throw new AccesoDenegadoException("Solo un Dueño puede gestionar la página del estudio.");
    }
}
