import { cleanup, fireEvent, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { json, renderizarSitio, simularApi } from '@/pruebas'
import { pagina } from '@/pruebasPagina'
import { lista } from '@/pruebasPublicacion'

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

describe('deslizar entre pestañas, en el celular', () => {
  const abrirEn = (ruta: string) => {
    simularApi({
      'GET /api/publico/paginas/ink': () => json(pagina()),
      'GET /api/publico/paginas/ink/publicaciones': () => json(lista([], 0, 1)),
    })
    renderizarSitio(ruta)
  }

  const deslizar = (dx: number, dy = 0) => {
    const zona = screen.getByRole('main')
    fireEvent.touchStart(zona, { touches: [{ clientX: 200, clientY: 300 }] })
    fireEvent.touchEnd(zona, { changedTouches: [{ clientX: 200 + dx, clientY: 300 + dy }] })
  }

  const abierta = () => screen.getByRole('link', { current: 'page' }).textContent

  it('hacia la izquierda pasa a la pestaña siguiente, y hacia la derecha vuelve', async () => {
    abrirEn('/ink')
    await screen.findByText('Todavía no hay trabajos publicados.')

    deslizar(-120)
    await screen.findByText('Todavía no hay entradas en el blog.')
    expect(abierta()).toBe('Blog')

    deslizar(-120)
    await screen.findByText('Tatúo desde 2015.')
    expect(abierta()).toBe('Sobre mí')

    deslizar(120)
    await screen.findByText('Todavía no hay entradas en el blog.')
    expect(abierta()).toBe('Blog')
  })

  it('un movimiento corto o casi vertical, que es bajar por la página, no cambia de pestaña', async () => {
    abrirEn('/ink')
    await screen.findByText('Todavía no hay trabajos publicados.')

    deslizar(-40)
    deslizar(-90, 80)

    expect(abierta()).toBe('Trabajos')
  })

  it('anda en toda la pantalla debajo de las pestañas, también en el blanco fuera del contenido', async () => {
    abrirEn('/ink')
    await screen.findByText('Todavía no hay trabajos publicados.')

    fireEvent.touchStart(document.body, { touches: [{ clientX: 200, clientY: 900 }] })
    fireEvent.touchEnd(document.body, { changedTouches: [{ clientX: 80, clientY: 900 }] })

    await screen.findByText('Todavía no hay entradas en el blog.')
  })

  it('arriba de las pestañas, sobre el encabezado, no cuenta', async () => {
    abrirEn('/ink')
    await screen.findByText('Todavía no hay trabajos publicados.')
    vi.spyOn(screen.getByRole('navigation', { name: 'Pestañas' }), 'getBoundingClientRect').mockReturnValue({
      bottom: 400,
    } as DOMRect)

    deslizar(-120)

    expect(abierta()).toBe('Trabajos')
  })

  it('en la primera y en la última, hacia afuera no pasa nada', async () => {
    abrirEn('/ink')
    await screen.findByText('Todavía no hay trabajos publicados.')
    deslizar(120)
    expect(abierta()).toBe('Trabajos')

    cleanup()
    abrirEn('/ink/sobre')
    await screen.findByText('Tatúo desde 2015.')
    deslizar(-120)
    expect(abierta()).toBe('Sobre mí')
  })
})
