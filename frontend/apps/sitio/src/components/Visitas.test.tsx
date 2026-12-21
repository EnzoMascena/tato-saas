import { cleanup, render } from '@testing-library/react'
import { afterEach, expect, it } from 'vitest'
import { Visitas } from './Visitas'

afterEach(cleanup)

const texto = (cantidad: number) =>
  [...render(<Visitas cantidad={cantidad} />).container.querySelectorAll('span > span')].map((s) => s.textContent?.replace(/\s/g, ' '))

// El corto es el que se ve, y el largo, el que lee un lector de pantalla.
it.each([
  [0, []],
  [1, ['1', '1 visita']],
  [23, ['23', '23 visitas']],
  [1234, ['1,2 mil', '1.234 visitas']],
])('con %d visitas', (cantidad, esperado) => {
  expect(texto(cantidad)).toEqual(esperado)
})
