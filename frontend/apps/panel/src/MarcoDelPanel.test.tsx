import { cleanup, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { duenioArtista, pagina } from '@/features/paginas/pruebasPagina'
import { abrir, administrativo, artista } from '@/features/publicaciones/pruebasPublicacion'
import { json } from '@/pruebas'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const sinPublicaciones = () => json({ items: [], numeroPagina: 1, tamanioPagina: 20, total: 0 })
const conFoto = { foto: { id: 'logo', ancho: 400, alto: 400 } }

const fotoDeLaBarra = () => screen.getByRole('banner').querySelector('img')?.getAttribute('src')

describe('la barra del panel', () => {
  it('muestra la foto de su página y su nombre, y Cerrar sesión', async () => {
    abrir('/publicaciones', artista, {
      'GET /api/publicaciones': sinPublicaciones,
      'GET /api/paginas': () => json([pagina(conFoto)]),
    })

    await vi.waitFor(() => expect(fotoDeLaBarra()).toBe('/api/fotos/logo/miniatura'))
    screen.getByText('Ink')
    screen.getByRole('button', { name: 'Cerrar sesión' })
  })

  it('un Dueño que no es artista ve la foto del estudio', async () => {
    const duenio = { ...duenioArtista, roles: ['Duenio'], tatuadorId: null }
    abrir('/publicaciones', duenio, {
      'GET /api/publicaciones': sinPublicaciones,
      'GET /api/paginas': () => json([pagina({ esDelEstudio: true, tatuadorId: null, ...conFoto })]),
    })

    await vi.waitFor(() => expect(fotoDeLaBarra()).toBe('/api/fotos/logo/miniatura'))
  })

  it('sin página o sin foto, un ícono; y quien no gestiona páginas no las pide', async () => {
    const pedidos = abrir('/publicaciones', administrativo, { 'GET /api/publicaciones': sinPublicaciones }, '/api/paginas')

    await screen.findByRole('button', { name: 'Cerrar sesión' })
    expect(fotoDeLaBarra()).toBeUndefined()
    expect(pedidos()).toHaveLength(0)
  })
})
