/**
 * La regla de la negrita y la cursiva, como en WhatsApp (D-72, RN-BLG-17): `*negrita*` y `_cursiva_`. Una marca cuenta si
 * va pegada al texto, en el borde de una palabra y en un mismo renglón, así «@juan_perez_tattoo» queda como está.
 * La comparten el sitio, que muestra el formato, y el panel, que pone las marcas. Es la misma que FormatoTexto.cs, que
 * las saca para la vista previa, y con los mismos casos de prueba (TextoConFormato.test.tsx).
 */
export type Marca = '*' | '_'

export interface TextoMarcado {
  marca: Marca
  /** Dónde empieza la marca de apertura y dónde termina la de cierre. */
  desde: number
  hasta: number
  /** Lo que hay entre las dos, que puede tener otras marcas: `*_las dos_*`. */
  contenido: string
}

// El borde del comienzo se controla a mano y no con un lookbehind, que los iPhone con iOS anterior al 16.4 no entienden.
const MARCA = /\*([^\s*](?:[^*\n]*[^\s*])?)\*(?![\p{L}\p{N}])|_([^\s_](?:[^_\n]*[^\s_])?)_(?![\p{L}\p{N}])/gu
const LETRA_O_NUMERO = /[\p{L}\p{N}]/u

export const esLetraONumero = (caracter: string | undefined) => caracter !== undefined && LETRA_O_NUMERO.test(caracter)

/** Las marcas válidas de un texto, en orden. Las combinadas se buscan de nuevo adentro del contenido. */
export function buscarMarcas(texto: string): TextoMarcado[] {
  const marcados: TextoMarcado[] = []
  const buscador = new RegExp(MARCA)
  let encontrada: RegExpExecArray | null

  while ((encontrada = buscador.exec(texto))) {
    const [completa, negrita, cursiva] = encontrada
    const desde = encontrada.index

    if (esLetraONumero(texto[desde - 1])) {
      buscador.lastIndex = desde + 1
      continue
    }

    marcados.push({
      marca: negrita !== undefined ? '*' : '_',
      desde,
      hasta: desde + completa.length,
      contenido: negrita ?? cursiva,
    })
  }

  return marcados
}
