import { registrarVisitaDePagina, registrarVisitaDePublicacion } from '@tato/api-client'
import { useEffect } from 'react'

const CLAVE = 'visitas'
const UN_DIA = 24 * 60 * 60 * 1000

/**
 * Cómo se llegó al sitio (D-77): desde qué web, si el navegador lo dice, y la marca del link (?de=ig, ?de=wsp). Se lee al
 * cargar, porque al pasar de una pantalla a otra la marca ya no está en la dirección.
 */
const llegada = {
  referente: document.referrer || null,
  marca: new URLSearchParams(window.location.search).get('de')?.slice(0, 50) ?? null,
}

// Por si el navegador no deja guardar nada: al menos no se repite mientras no se recargue.
const enMemoria = new Set<string>()

/**
 * Si hay que contar esta visita: el mismo navegador cuenta una vez cada 24 horas (RN-BLG-14). La deja anotada en el propio
 * navegador, y de paso olvida las que ya vencieron. En el servidor no se guarda nada de quién fue.
 */
function esNueva(clave: string) {
  if (enMemoria.has(clave)) return false
  enMemoria.add(clave)

  try {
    const ahora = Date.now()
    const anotadas = JSON.parse(localStorage.getItem(CLAVE) ?? '{}') as Record<string, number>
    const vigentes = Object.fromEntries(Object.entries(anotadas).filter(([, cuando]) => ahora - cuando < UN_DIA))
    if (clave in vigentes) return false
    localStorage.setItem(CLAVE, JSON.stringify({ ...vigentes, [clave]: ahora }))
  } catch {
    // Sin localStorage, queda solo en memoria.
  }

  return true
}

/**
 * Cuenta la visita a una página, o a una publicación si trae su id, cuando ya se ve en pantalla. Si falla, no se avisa ni
 * se reintenta: a quien mira no le cambia nada.
 */
export function useVisita(direccion: string, publicacionId: string | null, seVe: boolean) {
  useEffect(() => {
    if (!seVe || !esNueva(publicacionId ?? direccion)) return

    const pedido = publicacionId
      ? registrarVisitaDePublicacion(direccion, publicacionId, llegada)
      : registrarVisitaDePagina(direccion, llegada)
    pedido.catch(() => {})
  }, [direccion, publicacionId, seVe])
}
