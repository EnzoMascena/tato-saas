import { buscarMarcas } from '@tato/formato'
import { describe, expect, it } from 'vitest'
import { marcar } from './formato'

/** Marca lo que está entre corchetes, o donde está el cursor (|), y devuelve el texto con lo que queda elegido. */
function probar(dibujo: string, marca: '*' | '_') {
  const cursor = dibujo.indexOf('|')
  const inicio = cursor >= 0 ? cursor : dibujo.indexOf('[')
  const fin = cursor >= 0 ? cursor : dibujo.indexOf(']') - 1
  const nuevo = marcar(dibujo.replace(/[[\]|]/g, ''), inicio, fin, marca)
  const elegido = nuevo.inicio === nuevo.fin ? '|' : `[${nuevo.texto.slice(nuevo.inicio, nuevo.fin)}]`
  return nuevo.texto.slice(0, nuevo.inicio) + elegido + nuevo.texto.slice(nuevo.fin)
}

/** El texto como se ve en el sitio, sin las marcas que cuentan. */
const seVe = (texto: string): string => {
  let visto = ''
  let leido = 0
  for (const marcado of buscarMarcas(texto)) {
    visto += texto.slice(leido, marcado.desde) + seVe(marcado.contenido)
    leido = marcado.hasta
  }
  return visto + texto.slice(leido)
}

describe('marcar (D-72, RN-BLG-17)', () => {
  it.each([
    ['el texto elegido', 'Un [tatuaje] fino', 'Un *[tatuaje]* fino'],
    ['sin los espacios de los bordes', 'Un[ tatuaje ]fino', 'Un *[tatuaje]* fino'],
    ['la palabra entera, si se eligió una parte', 'Ell[a lo que quiere es] que la', '*[Ella lo que quiere es]* que la'],
    ['cada renglón por separado', '[Lunes 10 a 18\nMartes 10 a 20]', '*[Lunes 10 a 18*\n*Martes 10 a 20]*'],
    ['todo junto, si una parte ya estaba marcada', '[uno *dos* tres]', '*[uno dos tres]*'],
    ['un usuario de Instagram, sin romperlo', 'con [@juan_perez]', 'con *[@juan_perez]*'],
    ['un texto en cursiva', '_[hola]_', '*_[hola]_*'],
    ['cruzado con una cursiva, que se parte', '[uno _dos] tres_', '*[uno _dos]_* _tres_'],
  ])('marca %s', (_caso, antes, despues) => {
    expect(probar(antes, '*')).toBe(despues)
  })

  it.each([
    ['todo', '*[hola]*', '[hola]'],
    ['una parte, y deja el resto', '*uno [dos] tres*', '*uno* [dos] *tres*'],
    ['de los dos renglones', '[*uno*\n*dos*]', '[uno\ndos]'],
    ['solo la suya', '*_[hola]_*', '_[hola]_'],
  ])('si ya está marcado, saca %s', (_caso, antes, despues) => {
    expect(probar(antes, '*')).toBe(despues)
  })

  it.each([
    ['marca la palabra del cursor, y sigue después de la marca', '12 a 20hs|', '12 a *20hs*|'],
    ['con el cursor en el medio de la palabra, queda ahí', 'ho|la', '*ho|la*'],
    ['la saca si ya estaba', 'hola *mun|do*', 'hola mun|do'],
    ['sin una palabra, pone las dos marcas', 'Hola |', 'Hola *|*'],
    ['las saca si están vacías', 'Hola *|*', 'Hola |'],
    ['adentro de un texto marcado no pone otras', '*uno | dos*', '*uno | dos*'],
  ])('sin texto elegido, %s', (_caso, antes, despues) => {
    expect(probar(antes, '*')).toBe(despues)
  })

  it('no toca nada si un guion bajo suelto empezaría a contar', () => {
    expect(probar('_a[_1.]', '_')).toBe('_a[_1.]')
  })

  it('con cualquier texto elegido, nunca deja una marca que se vea en el sitio', () => {
    const texto = 'Ella, la *más* (_re_)\nloca: ra-ta *y _dos_*'

    for (let inicio = 0; inicio < texto.length; inicio++)
      for (let fin = inicio + 1; fin <= texto.length; fin++) {
        if (!/[\p{L}\p{N}]/u.test(texto.slice(inicio, fin))) continue

        for (const marca of ['*', '_'] as const)
          expect(seVe(marcar(texto, inicio, fin, marca).texto), `${marca} de ${inicio} a ${fin}`).toBe(seVe(texto))
      }
  })
})
