import { cleanup, render } from '@testing-library/react'
import { afterEach, describe, expect, it } from 'vitest'
import { TextoConFormato } from './TextoConFormato'

afterEach(cleanup)

/** El HTML que arma, para comparar sin depender de cómo parte el texto. */
const html = (texto: string) => render(<p><TextoConFormato texto={texto} /></p>).container.firstElementChild!.innerHTML

// Los mismos casos que prueba la API en FormatoTextoTests.cs (D-72, RN-BLG-17).
describe('TextoConFormato', () => {
  it.each([
    ['Un *tatuaje* fino', 'Un <strong>tatuaje</strong> fino'],
    ['Un tatuaje _fino_', 'Un tatuaje <em>fino</em>'],
    ['*Turnos abiertos:* lunes a viernes', '<strong>Turnos abiertos:</strong> lunes a viernes'],
    ['*_las dos_*', '<strong><em>las dos</em></strong>'],
    ['_*las dos*_', '<em><strong>las dos</strong></em>'],
    ['¡*Hola*! (_chau_).', '¡<strong>Hola</strong>! (<em>chau</em>).'],
    ['*a*', '<strong>a</strong>'],
    ['🔥 *nuevo* 🔥', '🔥 <strong>nuevo</strong> 🔥'],
  ])('con marcas: %s', (texto, esperado) => {
    expect(html(texto)).toBe(esperado)
  })

  it.each([
    '@juan_perez_tattoo',
    '2*3*4',
    '* separado *',
    '_ separado _',
    '*sin cerrar',
    '**',
    '*un renglón\notro renglón*',
    'Texto común, sin marcas.',
  ])('sin una marca válida, queda igual: %s', (texto) => {
    expect(html(texto)).toBe(texto)
  })

  it('arma texto y no HTML: lo que parece una etiqueta se ve como texto', () => {
    expect(html('*<b>hola</b>*')).toBe('<strong>&lt;b&gt;hola&lt;/b&gt;</strong>')
  })

  it('formatea cada renglón por separado', () => {
    expect(html('*Lunes:* 10 a 18\n*Martes:* 10 a 20')).toBe(
      '<strong>Lunes:</strong> 10 a 18\n<strong>Martes:</strong> 10 a 20',
    )
  })
})
