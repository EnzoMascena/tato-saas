import { cleanup, fireEvent, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { json, renderizarSitio, simularApi } from '@/pruebas'
import { pagina } from '@/pruebasPagina'
import { lista, publicacion } from '@/pruebasPublicacion'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

describe('la grilla de trabajos', () => {
  it('pide solo trabajos, marca los fijados y «Ver más» suma la tanda siguiente', async () => {
    const pedidos = simularApi({
      'GET /api/publico/paginas/ink': () => json(pagina()),
      'GET /api/publico/paginas/ink/publicaciones': (url) =>
        url.searchParams.get('pagina') === '2'
          ? json(lista([publicacion('p2', 'Rosa')], 2, 2))
          : json(lista([publicacion('p1', 'Espiral', { destacada: true, visitas: 23 })], 2, 1)),
    })
    renderizarSitio('/ink')

    const espiral = await screen.findByRole('link', { name: /Espiral/ })
    expect(espiral.getAttribute('href')).toBe('/ink/publicaciones/p1')
    screen.getByRole('img', { name: 'Fijado' })
    // El ojito, solo en la que ya tiene visitas (D-77).
    screen.getByText('23 visitas')

    fireEvent.click(screen.getByRole('button', { name: 'Ver más' }))

    await screen.findByRole('link', { name: 'Rosa' })
    expect(screen.getAllByText(/visita/)).toHaveLength(1)
    screen.getByRole('link', { name: /Espiral/ })
    expect(screen.queryByRole('button', { name: 'Ver más' })).toBeNull()
    expect(pedidos.mock.calls.map(([url]) => url).filter((url) => url.includes('tipo=Trabajo'))).toHaveLength(2)
  })

  it('sin trabajos, lo dice', async () => {
    simularApi({
      'GET /api/publico/paginas/ink': () => json(pagina()),
      'GET /api/publico/paginas/ink/publicaciones': () => json(lista([], 0, 1)),
    })
    renderizarSitio('/ink')

    expect(await screen.findByText('Todavía no hay trabajos publicados.')).toBeTruthy()
  })
})
