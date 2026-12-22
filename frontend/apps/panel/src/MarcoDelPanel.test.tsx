import { cleanup, fireEvent, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { pagina } from '@/features/paginas/pruebasPagina'
import { abrir, administrativo, artista, duenio } from '@/features/publicaciones/pruebasPublicacion'
import { json } from '@/pruebas'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
  vi.unstubAllEnvs()
  vi.restoreAllMocks()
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

  it('la cuenta de un estudio ve la foto del estudio', async () => {
    abrir('/publicaciones', duenio, {
      'GET /api/publicaciones': sinPublicaciones,
      'GET /api/paginas': () => json([pagina({ esDelEstudio: true, ...conFoto })]),
    })

    await vi.waitFor(() => expect(fotoDeLaBarra()).toBe('/api/fotos/logo/miniatura'))
  })

  it('sin página o sin foto, un ícono; y quien no gestiona páginas no las pide', async () => {
    vi.stubEnv('VITE_URL_SITIO', 'https://tato.test/')
    const pedidos = abrir('/publicaciones', administrativo, { 'GET /api/publicaciones': sinPublicaciones }, '/api/paginas')

    await screen.findByRole('button', { name: 'Cerrar sesión' })
    expect(fotoDeLaBarra()).toBeUndefined()
    expect(pedidos()).toHaveLength(0)
    expect(screen.queryByRole('link', { name: /Ver página/ })).toBeNull()
  })
})

describe('las secciones de cada cuenta (D-78, D-79)', () => {
  const secciones = () => screen.getAllByRole('link').map((link) => link.textContent)

  it('«Tatuadores» es solo de la cuenta de un estudio, para un Dueño', async () => {
    abrir('/publicaciones', duenio, { 'GET /api/publicaciones': sinPublicaciones })
    await screen.findByRole('link', { name: 'Tatuadores' })

    for (const otro of [administrativo, artista]) {
      cleanup()
      abrir('/publicaciones', otro, { 'GET /api/publicaciones': sinPublicaciones })
      await screen.findByRole('link', { name: 'Mi página' })
      expect(secciones()).not.toContain('Tatuadores')
    }
  })

  it('«Estudios» es solo de la cuenta de un tatuador', async () => {
    abrir('/publicaciones', artista, { 'GET /api/publicaciones': sinPublicaciones })
    await screen.findByRole('link', { name: 'Estudios' })

    for (const otro of [duenio, administrativo]) {
      cleanup()
      abrir('/publicaciones', otro, { 'GET /api/publicaciones': sinPublicaciones })
      await screen.findByRole('link', { name: 'Mi página' })
      expect(secciones()).not.toContain('Estudios')
    }
  })
})

describe('«Ver página» (D-80)', () => {
  it('abre su página en otra pestaña, y la marca de que viene del panel va solo al tocarlo', async () => {
    vi.stubEnv('VITE_URL_SITIO', 'https://tato.test/')
    const abrirPestania = vi.spyOn(window, 'open').mockReturnValue(null)
    abrir('/publicaciones', artista, {
      'GET /api/publicaciones': sinPublicaciones,
      'GET /api/paginas': () => json([pagina({ visible: true })]),
    })

    const link = await screen.findByRole('link', { name: 'Ver página (se abre en otra pestaña)' })
    // Lo que se copia manteniéndolo apretado va sin la marca: las visitas de quien lo reciba cuentan.
    expect(link.getAttribute('href')).toBe('https://tato.test/ink')
    expect(link.getAttribute('target')).toBe('_blank')

    fireEvent.click(link)
    expect(abrirPestania).toHaveBeenCalledWith('https://tato.test/ink?de=panel', '_blank', 'noopener')
  })

  it('no aparece con la página oculta, ni sin la dirección del sitio', async () => {
    vi.stubEnv('VITE_URL_SITIO', 'https://tato.test/')
    abrir('/publicaciones', artista, {
      'GET /api/publicaciones': sinPublicaciones,
      'GET /api/paginas': () => json([pagina({ visible: false, ...conFoto })]),
    })
    // Con la foto en la barra, la página ya llegó.
    await vi.waitFor(() => expect(fotoDeLaBarra()).toBe('/api/fotos/logo/miniatura'))
    expect(screen.queryByRole('link', { name: /Ver página/ })).toBeNull()

    cleanup()
    vi.stubEnv('VITE_URL_SITIO', '')
    abrir('/publicaciones', artista, {
      'GET /api/publicaciones': sinPublicaciones,
      'GET /api/paginas': () => json([pagina({ visible: true, ...conFoto })]),
    })
    await vi.waitFor(() => expect(fotoDeLaBarra()).toBe('/api/fotos/logo/miniatura'))
    expect(screen.queryByRole('link', { name: /Ver página/ })).toBeNull()
  })
})
