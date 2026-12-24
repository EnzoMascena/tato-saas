import { cleanup, fireEvent, screen, waitFor } from '@testing-library/react'
import { afterEach, beforeEach, describe, expect, it, vi } from 'vitest'
import { pagina } from '@/pruebasPagina'
import { lista, publicacion } from '@/pruebasPublicacion'

const UNA_HORA = 60 * 60 * 1000

/**
 * El sitio recién cargado en una dirección, llegando desde otra web. Cómo se llegó se lee una sola vez, al cargar: por eso
 * cada test importa el sitio de nuevo, como si se recargara. Devuelve las visitas que mandó.
 */
async function cargar(ruta: string, referente = '') {
  cleanup()
  vi.resetModules()
  window.history.replaceState(null, '', ruta)
  Object.defineProperty(document, 'referrer', { value: referente, configurable: true })
  const { json, renderizarSitio, simularApi } = await import('@/pruebas')
  const contada = () => new Response(null, { status: 204 })
  const api = simularApi({
    'GET /api/publico/paginas/ink': () => json(pagina()),
    'GET /api/publico/paginas/ink/publicaciones': () => json(lista([publicacion('p1', 'Espiral')], 1, 1)),
    'GET /api/publico/paginas/ink/publicaciones/p1': () =>
      json({
        ...publicacion('p1', 'Espiral'),
        tipo: 'Trabajo',
        descripcion: null,
        fotos: [{ id: 'f1', ancho: 8, alto: 10 }],
        tatuadores: [],
      }),
    'POST /api/publico/paginas/ink/visitas': contada,
    'POST /api/publico/paginas/ink/publicaciones/p1/visitas': contada,
  })
  renderizarSitio(ruta)

  return () =>
    api.mock.calls
      .filter(([, opciones]) => opciones?.method === 'POST')
      .map(([url, opciones]) => [url.replace('/api/publico/paginas/', ''), JSON.parse(String(opciones?.body))])
}

const envejecer = (horas: number) => {
  const anotadas = JSON.parse(localStorage.getItem('visitas')!) as Record<string, number>
  localStorage.setItem(
    'visitas',
    JSON.stringify(Object.fromEntries(Object.entries(anotadas).map(([clave, cuando]) => [clave, cuando - horas * UNA_HORA]))),
  )
}

// Cada llamada adelanta el reloj desde donde quedó.
const adelantarElReloj = (minutos: number) => {
  const ahora = Date.now()
  vi.spyOn(Date, 'now').mockReturnValue(ahora + minutos * 60 * 1000)
}

beforeEach(() => localStorage.clear())
afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
  vi.restoreAllMocks()
  window.history.replaceState(null, '', '/')
})

describe('contar las visitas (D-74, D-77, RN-BLG-14)', () => {
  it('abrir una publicación cuenta una vez cada 24 horas, y dice desde qué web se llegó', async () => {
    const ruta = '/ink/publicaciones/p1'
    let visitas = await cargar(ruta, 'https://l.instagram.com/')
    await screen.findByRole('heading', { name: 'Espiral' })
    expect(visitas()).toEqual([
      ['ink/publicaciones/p1/visitas', { referente: 'https://l.instagram.com/', marca: null }],
    ])

    envejecer(23)
    visitas = await cargar(ruta)
    await screen.findByRole('heading', { name: 'Espiral' })
    expect(visitas()).toEqual([])

    envejecer(2)
    visitas = await cargar(ruta)
    await screen.findByRole('heading', { name: 'Espiral' })
    expect(visitas()).toHaveLength(1)
  })

  it('cuenta la página una vez aunque se cambie de pestaña, y la marca del link sigue al abrir una publicación', async () => {
    const visitas = await cargar('/ink?de=wsp')
    fireEvent.click(await screen.findByRole('link', { name: 'Blog' }))
    fireEvent.click(screen.getByRole('link', { name: 'Trabajos' }))
    fireEvent.click(await screen.findByRole('link', { name: 'Espiral' }))

    await waitFor(() => expect(visitas()).toHaveLength(2))
    expect(visitas()).toEqual([
      ['ink/visitas', { referente: null, marca: 'wsp' }],
      ['ink/publicaciones/p1/visitas', { referente: null, marca: 'wsp' }],
    ])
  })

  it('si el navegador no deja guardar nada, cuenta igual, sin repetir', async () => {
    vi.stubGlobal('localStorage', { getItem: () => { throw new Error('bloqueado') }, clear: () => {} })
    const visitas = await cargar('/ink')
    await screen.findByRole('link', { name: 'Espiral' })
    fireEvent.click(screen.getByRole('link', { name: 'Espiral' }))
    fireEvent.click(await screen.findByRole('button', { name: 'Volver' }))
    await screen.findByRole('link', { name: 'Espiral' })

    expect(visitas().map(([ruta]) => ruta)).toEqual(['ink/visitas', 'ink/publicaciones/p1/visitas'])
  })

  it('lo que no existe no cuenta', async () => {
    const visitas = await cargar('/otra')
    await screen.findByText('Esta página no existe')

    expect(visitas()).toEqual([])
  })
})

describe('abrir el sitio desde el panel (D-80)', () => {
  it('ese navegador no cuenta nada durante una hora, aunque recargue, y la marca sale de la dirección', async () => {
    let visitas = await cargar('/ink?de=panel')
    fireEvent.click(await screen.findByRole('link', { name: 'Espiral' }))
    await screen.findByRole('heading', { name: 'Espiral' })
    expect(visitas()).toEqual([])
    // Lo que se copie de la dirección ya no lleva la marca: quien lo reciba, cuenta.
    expect(`${window.location.pathname}${window.location.search}`).toBe('/ink')

    adelantarElReloj(59)
    visitas = await cargar('/ink/publicaciones/p1')
    await screen.findByRole('heading', { name: 'Espiral' })
    expect(visitas()).toEqual([])

    adelantarElReloj(2)
    visitas = await cargar('/ink/publicaciones/p1')
    await screen.findByRole('heading', { name: 'Espiral' })
    expect(visitas()).toHaveLength(1)
  })
})
