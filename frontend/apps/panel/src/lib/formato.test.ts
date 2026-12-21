import { describe, expect, it } from 'vitest'
import { envolver } from './formato'

describe('envolver (D-72)', () => {
  it('pone la marca alrededor del texto elegido, que sigue elegido', () => {
    expect(envolver('Un tatuaje fino', 3, 10, '*')).toEqual({ texto: 'Un *tatuaje* fino', inicio: 4, fin: 11 })
  })

  it('deja afuera los espacios de los bordes, porque una marca pegada a un espacio no cuenta', () => {
    expect(envolver('Un tatuaje fino', 2, 11, '_')).toEqual({ texto: 'Un _tatuaje_ fino', inicio: 4, fin: 11 })
  })

  it('sin texto elegido, pone las dos marcas y deja el cursor en el medio', () => {
    expect(envolver('Hola ', 5, 5, '*')).toEqual({ texto: 'Hola **', inicio: 6, fin: 6 })
  })

  it('si solo hay espacios elegidos, las pone al final, sin tocar los espacios', () => {
    expect(envolver('a  b', 1, 3, '*')).toEqual({ texto: 'a  **b', inicio: 4, fin: 4 })
  })
})
