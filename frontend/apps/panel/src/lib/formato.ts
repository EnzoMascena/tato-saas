import { buscarMarcas, esLetraONumero, type Marca } from '@tato/formato'

/** Una letra del texto como se ve en el sitio, con sus estilos y su lugar en el texto con las marcas. */
interface Letra {
  caracter: string
  lugar: number
  estilos: Marca[]
}

/** Las letras desde `desde` hasta `hasta`, sin incluirla. */
interface Tramo {
  desde: number
  hasta: number
}

/**
 * Lo que hacen los botones Negrita y Cursiva (D-72): marca el texto elegido, o le saca la marca si ya la tiene todo. Lo
 * que marca siempre se ve en el sitio: completa las palabras a medio elegir y marca cada renglón por separado, porque una
 * marca en la mitad de una palabra o que cruza de renglón no cuenta (RN-BLG-17). Sin texto elegido, marca la palabra del
 * cursor; si no hay ninguna, pone las dos marcas para escribir en el medio.
 *
 * Devuelve el texto nuevo, qué queda elegido y si las marcas que puso están vacías.
 */
export function marcar(
  texto: string,
  inicio: number,
  fin: number,
  marca: Marca,
): { texto: string; inicio: number; fin: number; vacias?: boolean } {
  const letras = leer(texto)
  const posicion = (lugar: number) => letras.filter((letra) => letra.lugar < lugar).length
  const esLetra = (i: number) => esLetraONumero(letras[i]?.caracter)
  let desde = posicion(inicio)
  let hasta = posicion(fin)

  while (desde < hasta && esEspacio(letras[desde])) desde++
  while (hasta > desde && esEspacio(letras[hasta - 1])) hasta--

  const sinElegir = desde === hasta
  const cursor = posicion(fin)
  if (sinElegir) desde = hasta = cursor

  if (sinElegir || esLetra(desde)) while (esLetra(desde - 1)) desde--
  if (sinElegir || esLetra(hasta - 1)) while (esLetra(hasta)) hasta++

  if (desde === hasta) return marcarSinPalabra(texto, fin, marca, letras, cursor)

  const elegidas = letras.slice(desde, hasta).filter((letra) => !esEspacio(letra) && letra.caracter !== marca)
  const yaEsta = elegidas.length > 0 && elegidas.every((letra) => letra.estilos.includes(marca))
  const nuevo = escribir(
    letras.map((letra, i) => {
      if (i < desde || i >= hasta) return letra
      const otros = letra.estilos.filter((estilo) => estilo !== marca)
      return { ...letra, estilos: yaEsta ? otros : [...otros, marca] }
    }),
  )

  // Un asterisco o un guion bajo que ya estaba suelto puede empezar a contar por la marca nueva: ahí no se toca nada.
  if (leer(nuevo.texto).length !== letras.length) return { texto, inicio, fin }

  // Con una palabra marcada desde el cursor, el cursor sigue donde estaba: al final de la palabra, afuera de la marca.
  if (sinElegir) {
    const lugar = cursor < hasta ? nuevo.lugares[cursor] : nuevo.cierres[hasta]
    return { texto: nuevo.texto, inicio: lugar, fin: lugar }
  }

  return { texto: nuevo.texto, inicio: nuevo.lugares[desde], fin: nuevo.lugares[hasta - 1] + 1 }
}

/** Sin una palabra en el cursor: saca las dos marcas si están vacías, o las pone. */
function marcarSinPalabra(texto: string, lugar: number, marca: Marca, letras: Letra[], cursor: number) {
  if (texto[lugar - 1] === marca && texto[lugar] === marca)
    return { texto: texto.slice(0, lugar - 1) + texto.slice(lugar + 1), inicio: lugar - 1, fin: lugar - 1 }

  // En el medio de un texto que ya está marcado, otras dos marcas lo romperían.
  if (letras[cursor - 1]?.estilos.includes(marca) && letras[cursor]?.estilos.includes(marca))
    return { texto, inicio: lugar, fin: lugar }

  return {
    texto: texto.slice(0, lugar) + marca + marca + texto.slice(lugar),
    inicio: lugar + 1,
    fin: lugar + 1,
    vacias: true,
  }
}

const esEspacio = (letra: Letra) => letra.caracter.trim() === ''

/** Separa el texto de sus marcas válidas. Las que no cuentan quedan como una letra más. */
function leer(texto: string, desplazado = 0, estilos: Marca[] = []): Letra[] {
  const letras: Letra[] = []
  let leido = 0

  const sumarHasta = (hasta: number) => {
    for (; leido < hasta; leido++) letras.push({ caracter: texto[leido], lugar: desplazado + leido, estilos })
  }

  for (const { marca, desde, hasta, contenido } of buscarMarcas(texto)) {
    sumarHasta(desde)
    letras.push(...leer(contenido, desplazado + desde + 1, [...estilos, marca]))
    leido = hasta
  }

  sumarHasta(texto.length)
  return letras
}

/**
 * Vuelve a poner las marcas, solo en lugares donde cuentan. Devuelve también el lugar de cada letra y, para cada posición,
 * el lugar que sigue a las marcas que se cierran ahí.
 */
function escribir(letras: Letra[]) {
  const negritas = tramosDe(letras, '*', 0, letras.length)
  // Una cursiva que se cruza con una negrita se parte en su borde: las marcas no se pueden cruzar, solo combinar.
  const cursivas = tramosDe(letras, '_', 0, letras.length).flatMap((cursiva) => {
    const cortes = negritas
      .filter((negrita) => seCruzan(negrita, cursiva))
      .flatMap((negrita) => [negrita.desde, negrita.hasta])
      .filter((corte) => corte > cursiva.desde && corte < cursiva.hasta)
    const bordes = [cursiva.desde, ...cortes, cursiva.hasta]
    return bordes.slice(1).flatMap((borde, i) => tramosDe(letras, '_', bordes[i], borde))
  })
  const tramos = [
    ...negritas.map((tramo) => ({ ...tramo, marca: '*' })),
    ...cursivas.map((tramo) => ({ ...tramo, marca: '_' })),
  ]
  const lugares: number[] = []
  const cierres: number[] = []
  let texto = ''

  for (let i = 0; i <= letras.length; i++) {
    // Se cierra primero la de adentro, que es la que empezó después, y se abre primero la de afuera.
    const cerradas = tramos.filter((tramo) => tramo.hasta === i).reverse().sort((a, b) => b.desde - a.desde)
    const abiertas = tramos.filter((tramo) => tramo.desde === i).sort((a, b) => b.hasta - a.hasta)

    texto += cerradas.map((tramo) => tramo.marca).join('')
    cierres.push(texto.length)

    if (i === letras.length) break

    texto += abiertas.map((tramo) => tramo.marca).join('')
    lugares.push(texto.length)
    texto += letras[i].caracter
  }

  return { texto, lugares, cierres }
}

const seCruzan = (a: Tramo, b: Tramo) =>
  (a.desde < b.desde && b.desde < a.hasta && a.hasta < b.hasta) ||
  (b.desde < a.desde && a.desde < b.hasta && b.hasta < a.hasta)

/**
 * Los tramos seguidos con un estilo, entre dos posiciones. Se cortan en cada renglón y en un asterisco o un guion bajo
 * suelto, y se achican hasta que sus bordes no toquen un espacio por dentro ni una letra por fuera.
 */
function tramosDe(letras: Letra[], marca: Marca, inicio: number, fin: number): Tramo[] {
  const tramos: Tramo[] = []
  const sirve = (i: number) =>
    letras[i].estilos.includes(marca) && letras[i].caracter !== '\n' && letras[i].caracter !== marca

  for (let i = inicio; i < fin; i++) {
    if (!sirve(i)) continue

    let desde = i
    while (i < fin && sirve(i)) i++
    let hasta = i

    while (desde < hasta && (esEspacio(letras[desde]) || esLetraONumero(letras[desde - 1]?.caracter))) desde++
    while (hasta > desde && (esEspacio(letras[hasta - 1]) || esLetraONumero(letras[hasta]?.caracter))) hasta--

    if (desde < hasta) tramos.push({ desde, hasta })
  }

  return tramos
}
