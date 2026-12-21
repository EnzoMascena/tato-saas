import { cleanup, fireEvent, screen, waitFor } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { artista, escribir } from '@/features/publicaciones/pruebasPublicacion'
import { json } from '@/pruebas'
import { abrirMiPagina, pagina } from './pruebasPagina'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
  vi.unstubAllEnvs()
})

describe('la dirección', () => {
  it('muestra el link completo con la base del sitio, o solo la ruta si todavía no hay sitio', async () => {
    vi.stubEnv('VITE_URL_SITIO', 'https://tato.test/')
    abrirMiPagina(artista, { 'GET /api/paginas': () => json([pagina()]) })
    await screen.findByText('https://tato.test/ink')

    cleanup()
    vi.stubEnv('VITE_URL_SITIO', '')
    abrirMiPagina(artista, { 'GET /api/paginas': () => json([pagina()]) })
    await screen.findByText('/ink')
  })

  it('cambiarla avisa que los links ya compartidos dejan de andar, y la cambia con la versión', async () => {
    vi.stubEnv('VITE_URL_SITIO', '')
    const pedidos = abrirMiPagina(artista, {
      'GET /api/paginas': () => json([pagina()]),
      'PUT /api/paginas/pg1/direccion': () => json({ version: 'v2' }),
    })
    await screen.findByText('/ink')

    fireEvent.click(screen.getByRole('button', { name: 'Cambiar la dirección' }))
    screen.getByText('Los links que ya compartiste con la dirección actual dejan de andar.')
    escribir('Nueva dirección', 'ink-studio')
    fireEvent.click(screen.getByRole('button', { name: 'Sí, cambiar la dirección' }))

    await screen.findByText('/ink-studio')
    expect(pedidos().find((p) => p.metodo === 'PUT')?.cuerpo).toEqual({ direccion: 'ink-studio', version: 'v1' })
  })

  it('al cambiarla, «Ver página» lleva a la nueva (D-80)', async () => {
    vi.stubEnv('VITE_URL_SITIO', 'https://tato.test/')
    let actual = pagina({ visible: true })
    abrirMiPagina(artista, {
      'GET /api/paginas': () => json([actual]),
      'PUT /api/paginas/pg1/direccion': () => {
        actual = { ...actual, direccion: 'ink-studio', version: 'v2' }
        return json({ version: 'v2' })
      },
    })
    const verPagina = () => screen.getByRole('link', { name: /Ver página/ }).getAttribute('href')
    await waitFor(() => expect(verPagina()).toBe('https://tato.test/ink'))

    fireEvent.click(screen.getByRole('button', { name: 'Cambiar la dirección' }))
    escribir('Nueva dirección', 'ink-studio')
    fireEvent.click(screen.getByRole('button', { name: 'Sí, cambiar la dirección' }))

    await waitFor(() => expect(verPagina()).toBe('https://tato.test/ink-studio'))
  })

  it('si ya la usa otra página, muestra el mensaje de la API y no la cambia', async () => {
    vi.stubEnv('VITE_URL_SITIO', '')
    abrirMiPagina(artista, {
      'GET /api/paginas': () => json([pagina()]),
      'PUT /api/paginas/pg1/direccion': () =>
        json({ status: 422, detail: 'La dirección «tato» ya la usa otra página. Elegí otra.', regla: 'RN-BLG-07' }, 422),
    })
    await screen.findByText('/ink')

    fireEvent.click(screen.getByRole('button', { name: 'Cambiar la dirección' }))
    escribir('Nueva dirección', 'tato')
    fireEvent.click(screen.getByRole('button', { name: 'Sí, cambiar la dirección' }))

    await screen.findByText('La dirección «tato» ya la usa otra página. Elegí otra.')
    screen.getByText('/ink')
  })
})
