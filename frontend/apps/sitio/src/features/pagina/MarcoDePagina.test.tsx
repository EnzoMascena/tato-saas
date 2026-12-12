import { cleanup, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { json, renderizarSitio, simularApi } from '@/pruebas'
import { pagina } from '@/pruebasPagina'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const abrir = (datos: object) => {
  simularApi({ 'GET /api/publico/paginas/ink': () => json(datos) })
  renderizarSitio('/ink')
}

const link = (nombre: string) => screen.getByRole('link', { name: nombre }).getAttribute('href')

describe('el marco de una página', () => {
  it('muestra el nombre, la bio y los links de contacto (doc 07, 7.1; D-53)', async () => {
    abrir(pagina())

    await screen.findByRole('heading', { name: 'Ink' })
    screen.getByText('Black & grey')
    expect(link('Instagram')).toBe('https://www.instagram.com/ink.tattoo/')
    expect(link('WhatsApp')).toBe('https://wa.me/5492215550000')
    expect(link('Sobre mí')).toBe('/ink/sobre')
  })

  it('sin contactos no muestra los botones, y en la del estudio la pestaña es «Sobre nosotros»', async () => {
    abrir(pagina({ esDelEstudio: true, instagram: null, whatsApp: null }))

    await screen.findByRole('link', { name: 'Sobre nosotros' })
    expect(screen.queryByRole('link', { name: 'Instagram' })).toBeNull()
    expect(screen.queryByRole('link', { name: 'WhatsApp' })).toBeNull()
  })

  it('una página que no existe o está oculta lo dice (RN-BLG-01)', async () => {
    simularApi({})
    renderizarSitio('/nadie')

    expect(await screen.findByRole('heading', { name: 'Esta página no existe' })).toBeTruthy()
  })
})
