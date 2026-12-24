using Tato.Application.Estudios;
using Tato.Domain.Comun;
using Tato.Domain.Portfolio;

namespace Tato.Application.Portfolio;

/// <summary>
/// Controla que el estilo, la zona y los tatuadores de una publicación se puedan usar. Lo comparten crear y editar.
/// <para>
/// Solo se controlan los Ids que cambian respecto de <paramref name="actual"/>: un trabajo que ya usa un estilo
/// desactivado lo conserva al editarse (R-11), y un tatuador que dejó el estudio conserva su crédito (RN-BLG-15). Al crear no hay publicación actual y se controlan todos.
/// </para>
/// </summary>
internal static class ReferenciasPublicacion
{
    public static async Task VerificarAsync(
        DatosPublicacion datos,
        Publicacion? actual,
        IReferenciasDelEstudio referencias,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(datos);

        if (datos.EstiloId is { } estiloId
            && estiloId != actual?.EstiloId
            && !await referencias.EstiloDisponibleAsync(estiloId, cancellationToken))
            throw new ReglaDeNegocioException("R-11", "El estilo elegido no existe o está desactivado.");

        if (datos.ZonaCuerpoId is { } zonaCuerpoId
            && zonaCuerpoId != actual?.ZonaCuerpoId
            && !await referencias.ZonaCuerpoDisponibleAsync(zonaCuerpoId, cancellationToken))
            throw new ReglaDeNegocioException("R-11", "La zona del cuerpo elegida no existe o está desactivada.");

        var nuevos = (datos.Tatuadores ?? []).Except(actual?.Creditos.Select(c => c.UsuarioId) ?? []).ToList();

        if (nuevos.Count > 0 && !await referencias.SonTatuadoresDelEstudioAsync(nuevos, cancellationToken))
            throw new ReglaDeNegocioException(
                "RN-BLG-15", "Solo podés indicar a los tatuadores que están hoy en el estudio.");
    }
}
