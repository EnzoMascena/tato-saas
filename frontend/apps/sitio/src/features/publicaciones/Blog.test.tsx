import { cleanup, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { json, renderizarSitio, simularApi } from '@/pruebas'
import { pagina } from '@/pruebasPagina'
import { lista, publicacion } from '@/pruebasPublicacion'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

describe('el blog', () => {
  it('pide solo entradas y muestra título, fecha, comienzo del texto y cuál está fijada', async () => {
    const pedidos = simularApi({
      'GET /api/publico/paginas/ink': () => json(pagina()),
      'GET /api/publico/paginas/ink/publicaciones': () =>
        json(lista([publicacion('p1', 'Cuidados', { destacada: true, extracto: 'No lo rasques…' })], 1, 1)),
    })
    renderizarSitio('/ink/blog')

    const entrada = await screen.findByRole('link', { name: /Cuidados/ })
    expect(entrada.getAttribute('href')).toBe('/ink/publicaciones/p1')
    expect(entrada.textContent).toContain('Fijada')
    expect(entrada.textContent).toContain('11/12/2026')
    expect(entrada.textContent).toContain('No lo rasques…')
    expect(pedidos.mock.calls.some(([url]) => url.includes('tipo=Blog'))).toBe(true)
  })
})
