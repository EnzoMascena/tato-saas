using Tato.Application.Comun;
using Tato.Application.Estudios;

namespace Tato.Application.Portfolio;

/// <summary>
/// Quién crea, edita, publica, oculta y elimina publicaciones (doc 07, sección 5): en un estudio, sus Dueños y sus
/// Administrativos; en la página de un tatuador, él, que es el Dueño de su espacio. Un tatuador que se suma a un estudio
/// no: los trabajos los sube el estudio (D-79).
/// </summary>
internal static class PermisosPublicaciones
{
    public static void ExigirGestionar(IUsuarioActual usuario)
    {
        if (!usuario.EsDuenio && !usuario.EsAdministrativo)
            throw new AccesoDenegadoException(
                "Solo un Dueño o un Administrativo puede gestionar las publicaciones del estudio.");
    }
}
