import { cleanup, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { renderizarSitio, simularApi } from './pruebas'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

describe('el sitio', () => {
  it('una ruta que no es ninguna página lo dice', async () => {
    simularApi({})
    renderizarSitio('/')

    expect(await screen.findByRole('heading', { name: 'Esta página no existe' })).toBeTruthy()
  })
})
