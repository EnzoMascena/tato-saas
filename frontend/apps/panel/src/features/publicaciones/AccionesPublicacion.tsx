import {
  confirmarConsentimiento,
  eliminarPublicacion,
  EstadoPublicacion,
  ocultarPublicacion,
  publicarPublicacion,
  TipoPublicacion,
  type PublicacionDetalle,
  type UsuarioActualRespuesta,
} from '@tato/api-client'
import { useState } from 'react'
import { Button } from '@/components/ui/button'
import { puedePublicarOcultar } from './permisos'
import type { CacheDePublicacion } from './useDetallePublicacion'

/**
 * El consentimiento del cliente (RN-BLG-03) y publicar u ocultar (RN-BLG-06). Ocultar no borra: la publicación cambia de
 * estado. Los botones de publicar y ocultar los ve solo quien puede usarlos (D-51).
 *
 * Publicar necesita al menos una foto y que lo escrito esté guardado; un trabajo, además, el consentimiento. Una entrada
 * del blog no lo pide, porque no muestra necesariamente el trabajo de un cliente (D-66). Si falta algo, la pantalla dice
 * qué. La API lo controla igual.
 *
 * Eliminar la borra con sus fotos y no se puede deshacer (D-65), así que pide confirmar. Lo ve quien puede publicarla u
 * ocultarla. alEliminar: la pantalla se va a la lista.
 */
export function AccionesPublicacion({
  detalle,
  usuario,
  cache,
  ocupado,
  haySinGuardar,
  trabajar,
  alEliminar,
}: {
  detalle: PublicacionDetalle
  usuario: UsuarioActualRespuesta
  cache: CacheDePublicacion
  ocupado: boolean
  haySinGuardar: boolean
  trabajar: <T>(accion: () => Promise<T>) => Promise<T | undefined>
  alEliminar: () => void
}) {
  const [porEliminar, setPorEliminar] = useState(false)
  const publicada = detalle.estado === EstadoPublicacion.Publicada
  const puede = puedePublicarOcultar(usuario, detalle)
  const pideConsentimiento = detalle.tipo === TipoPublicacion.Trabajo

  const faltan = [
    detalle.fotos.length === 0 && 'Agregá al menos una foto.',
    pideConsentimiento && !detalle.tieneConsentimiento && 'Confirmá que el cliente aceptó que se publiquen las fotos.',
    haySinGuardar && 'Guardá los cambios antes de publicar.',
  ].filter((falta) => falta !== false)

  function confirmar() {
    return trabajar(async () => {
      const { version } = await confirmarConsentimiento(detalle.id, { version: cache.actual().version })
      cache.parchear(() => ({ tieneConsentimiento: true, version }))
    })
  }

  function eliminar() {
    setPorEliminar(false)

    return trabajar(async () => {
      await eliminarPublicacion(detalle.id, { version: cache.actual().version })
      alEliminar()
    })
  }

  function cambiarEstado(estado: EstadoPublicacion) {
    const cambiar = estado === EstadoPublicacion.Publicada ? publicarPublicacion : ocultarPublicacion

    return trabajar(async () => {
      const { version } = await cambiar(detalle.id, { version: cache.actual().version })
      cache.parchear(() => ({ estado, version }))
    })
  }

  return (
    <section aria-labelledby="publicar-titulo" className="flex flex-col gap-3">
      <h2 id="publicar-titulo" className="text-lg font-semibold">
        Publicar
      </h2>

      {pideConsentimiento && (
        <>
          <label className="flex min-h-11 items-start gap-3">
            <input
              type="checkbox"
              className="mt-2 size-6"
              checked={detalle.tieneConsentimiento}
              // Una vez confirmado queda registrado, y no se desmarca.
              disabled={detalle.tieneConsentimiento || ocupado}
              onChange={() => void confirmar()}
            />
            <span className="py-2">El cliente aceptó que se publiquen las fotos</span>
          </label>
          <p className="text-sm text-muted-foreground">
            {detalle.tieneConsentimiento
              ? 'Confirmado. Queda registrado quién lo confirmó y cuándo, y no se puede desmarcar.'
              : 'Al confirmarlo queda registrado quién lo hizo y cuándo, y no se puede desmarcar.'}
          </p>
        </>
      )}

      {!puede ? (
        <p className="text-sm text-muted-foreground">
          {detalle.tatuadorId === null
            ? 'Solo un Dueño o un Administrativo puede publicar u ocultar las publicaciones del estudio.'
            : 'Solo el artista de esta página puede publicar u ocultar sus publicaciones.'}
        </p>
      ) : publicada ? (
        <Button type="button" variant="outline" disabled={ocupado} onClick={() => void cambiarEstado(EstadoPublicacion.Oculta)}>
          Ocultar
        </Button>
      ) : (
        <>
          {faltan.length > 0 && (
            <div className="text-sm">
              <p>Para publicar falta:</p>
              <ul className="list-disc pl-5">
                {faltan.map((falta) => (
                  <li key={falta}>{falta}</li>
                ))}
              </ul>
            </div>
          )}
          <Button
            type="button"
            disabled={ocupado || faltan.length > 0}
            onClick={() => void cambiarEstado(EstadoPublicacion.Publicada)}
          >
            {detalle.estado === EstadoPublicacion.Oculta ? 'Volver a publicar' : 'Publicar'}
          </Button>
        </>
      )}

      {puede && (
        <div className="flex flex-col items-start gap-2 border-t pt-4">
          {porEliminar ? (
            <>
              <p className="text-sm">
                Se borra con sus fotos y no se puede deshacer. Para sacarla del sitio sin perderla, ocultala.
              </p>
              <div className="flex flex-wrap gap-2">
                <Button type="button" variant="destructive" disabled={ocupado} onClick={() => void eliminar()}>
                  Sí, eliminar
                </Button>
                <Button type="button" variant="outline" onClick={() => setPorEliminar(false)}>
                  Cancelar
                </Button>
              </div>
            </>
          ) : (
            <Button type="button" variant="destructive" disabled={ocupado} onClick={() => setPorEliminar(true)}>
              Eliminar la publicación
            </Button>
          )}
        </div>
      )}
    </section>
  )
}
