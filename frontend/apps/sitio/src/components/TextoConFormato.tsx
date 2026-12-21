import { buscarMarcas } from '@tato/formato'
import type { ReactNode } from 'react'

/**
 * Un texto largo con su negrita y su cursiva (D-72, RN-BLG-17). Arma elementos de React, nunca HTML: el texto no puede
 * meter código.
 */
export function TextoConFormato({ texto }: { texto: string }) {
  return <>{formatear(texto)}</>
}

function formatear(texto: string): ReactNode[] {
  const partes: ReactNode[] = []
  let desde = 0

  for (const marcado of buscarMarcas(texto)) {
    const Estilo = marcado.marca === '*' ? 'strong' : 'em'
    partes.push(texto.slice(desde, marcado.desde))
    partes.push(<Estilo key={marcado.desde}>{formatear(marcado.contenido)}</Estilo>)
    desde = marcado.hasta
  }

  partes.push(texto.slice(desde))
  return partes
}
