import { useRef, type TouchEvent } from 'react'

/** Lo que tiene que recorrer el dedo para que cuente como deslizar, en píxeles. */
const MINIMO = 60

/**
 * Deslizar el dedo a los costados, en el celular. alDeslizar recibe 1 si fue hacia la izquierda (lo siguiente) y -1 si
 * fue hacia la derecha (lo anterior). Solo cuenta un movimiento largo y casi horizontal: si no, es bajar por la página.
 * Con el mouse no se dispara, porque solo escucha toques.
 */
export function useDeslizar(alDeslizar: (sentido: 1 | -1) => void) {
  const inicio = useRef<{ x: number; y: number } | null>(null)

  return {
    onTouchStart: (evento: TouchEvent) => {
      const toque = evento.touches[0]
      // Con dos dedos es hacer zoom, no deslizar.
      inicio.current = evento.touches.length === 1 && toque ? { x: toque.clientX, y: toque.clientY } : null
    },
    // Si el sistema corta el gesto (una llamada, el gesto de volver), no cuenta.
    onTouchCancel: () => {
      inicio.current = null
    },
    onTouchEnd: (evento: TouchEvent) => {
      const desde = inicio.current
      const hasta = evento.changedTouches[0]
      inicio.current = null

      if (!desde || !hasta) return

      const dx = hasta.clientX - desde.x
      const dy = hasta.clientY - desde.y

      if (Math.abs(dx) >= MINIMO && Math.abs(dx) > 2 * Math.abs(dy)) alDeslizar(dx < 0 ? 1 : -1)
    },
  }
}
