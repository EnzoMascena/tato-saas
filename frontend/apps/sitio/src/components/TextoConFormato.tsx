import type { ReactNode } from 'react'

/**
 * Las marcas de la negrita y la cursiva, como en WhatsApp (D-72, RN-BLG-17): `*negrita*` y `_cursiva_`. Una marca cuenta
 * si va pegada al texto, en el borde de una palabra y en un mismo renglón, así «@juan_perez_tattoo» queda como está.
 * Es la misma regla que FormatoTexto.cs, que las saca para la vista previa, y con los mismos casos de prueba. El borde
 * del comienzo se controla a mano y no con un lookbehind, que los iPhone con iOS anterior al 16.4 no entienden.
 */
const MARCA = /\*([^\s*](?:[^*\n]*[^\s*])?)\*(?![\p{L}\p{N}])|_([^\s_](?:[^_\n]*[^\s_])?)_(?![\p{L}\p{N}])/gu
const LETRA_O_NUMERO = /[\p{L}\p{N}]/u

/** Un texto largo con su negrita y su cursiva. Arma elementos de React, nunca HTML: el texto no puede meter código. */
export function TextoConFormato({ texto }: { texto: string }) {
  return <>{formatear(texto)}</>
}

function formatear(texto: string): ReactNode[] {
  const partes: ReactNode[] = []
  // Una copia por llamada: el lastIndex es de cada una, y las marcas combinadas se formatean llamándose de nuevo.
  const marca = new RegExp(MARCA)
  let desde = 0
  let encontrada: RegExpExecArray | null

  while ((encontrada = marca.exec(texto))) {
    const { index } = encontrada

    if (index > 0 && LETRA_O_NUMERO.test(texto[index - 1])) {
      marca.lastIndex = index + 1
      continue
    }

    const [completa, negrita, cursiva] = encontrada
    partes.push(texto.slice(desde, index))
    partes.push(
      negrita !== undefined ? (
        <strong key={index}>{formatear(negrita)}</strong>
      ) : (
        <em key={index}>{formatear(cursiva)}</em>
      ),
    )
    desde = index + completa.length
  }

  partes.push(texto.slice(desde))
  return partes
}
