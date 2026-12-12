import { useEffect, useRef, type RefObject } from 'react'

/** Lo que tiene que recorrer el dedo para que cuente como deslizar, en píxeles. */
const MINIMO = 60

/**
 * Deslizar el dedo a los costados, en el celular, en cualquier parte de la pantalla debajo de `desde` (las pestañas):
 * hasta el final de la página, aunque el contenido sea corto. alDeslizar recibe 1 si fue hacia la izquierda (lo
 * siguiente) y -1 si fue hacia la derecha (lo anterior). Solo cuenta un movimiento largo y casi horizontal: si no, es
 * bajar por la página. Con el mouse no se dispara, porque solo escucha toques.
 */
export function useDeslizar(desde: RefObject<HTMLElement | null>, alDeslizar: (sentido: 1 | -1) => void) {
  // La última versión, sin volver a suscribirse en cada render.
  const avisar = useRef(alDeslizar)
  useEffect(() => {
    avisar.current = alDeslizar
  })

  useEffect(() => {
    let inicio: { x: number; y: number } | null = null

    const empezar = (evento: TouchEvent) => {
      const toque = evento.touches[0]
      const borde = desde.current?.getBoundingClientRect().bottom ?? Infinity
      // Con dos dedos es hacer zoom, no deslizar; y arriba de las pestañas no cuenta.
      inicio = evento.touches.length === 1 && toque && toque.clientY > borde ? { x: toque.clientX, y: toque.clientY } : null
    }

    // Si el sistema corta el gesto (una llamada, el gesto de volver), no cuenta.
    const cortar = () => {
      inicio = null
    }

    const terminar = (evento: TouchEvent) => {
      const hasta = evento.changedTouches[0]
      const desdeAca = inicio
      inicio = null

      if (!desdeAca || !hasta) return

      const dx = hasta.clientX - desdeAca.x
      const dy = hasta.clientY - desdeAca.y

      if (Math.abs(dx) >= MINIMO && Math.abs(dx) > 2 * Math.abs(dy)) avisar.current(dx < 0 ? 1 : -1)
    }

    window.addEventListener('touchstart', empezar, { passive: true })
    window.addEventListener('touchend', terminar)
    window.addEventListener('touchcancel', cortar)

    return () => {
      window.removeEventListener('touchstart', empezar)
      window.removeEventListener('touchend', terminar)
      window.removeEventListener('touchcancel', cortar)
    }
  }, [desde])
}
