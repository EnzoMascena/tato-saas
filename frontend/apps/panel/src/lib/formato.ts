/** La marca de la negrita y la de la cursiva, como en WhatsApp (D-72). */
export type Marca = '*' | '_'

/**
 * Pone la marca alrededor del texto elegido (D-72). Los espacios de los bordes quedan afuera, porque una marca pegada a
 * un espacio no cuenta: al tocar dos veces una palabra, algunos teclados eligen también el espacio de después. Sin
 * texto elegido, pone las dos marcas juntas. Devuelve el texto nuevo y qué queda elegido: lo mismo que antes, ya
 * marcado, o el cursor entre las dos marcas.
 */
export function envolver(texto: string, inicio: number, fin: number, marca: Marca) {
  const elegido = texto.slice(inicio, fin)
  const vacio = elegido.trim() === ''
  const desde = vacio ? fin : inicio + elegido.length - elegido.trimStart().length
  const hasta = vacio ? fin : fin - (elegido.length - elegido.trimEnd().length)

  return {
    texto: `${texto.slice(0, desde)}${marca}${texto.slice(desde, hasta)}${marca}${texto.slice(hasta)}`,
    inicio: desde + 1,
    fin: hasta + 1,
  }
}
