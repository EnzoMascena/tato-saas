import { cleanup, fireEvent, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { administrativo, artista, escribir } from '@/features/publicaciones/pruebasPublicacion'
import { json } from '@/pruebas'
import { abrirMiPagina, delEstudio, duenioArtista, pagina } from './pruebasPagina'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

describe('elegir la página', () => {
  it('quien no gestiona ninguna lo ve dicho, sin pedirlas', async () => {
    const pedidos = abrirMiPagina(administrativo)

    await screen.findByText(/No gestionás ninguna página/)
    expect(pedidos()).toHaveLength(0)
  })

  it('un artista ve la suya, sin elegir', async () => {
    abrirMiPagina(artista, { 'GET /api/paginas': () => json([pagina()]) })

    await screen.findByRole('heading', { name: 'Ink' })
    expect(screen.queryByRole('group', { name: 'Página' })).toBeNull()
    screen.getByText('Oculta: todavía no aparece en el sitio')
  })

  it('un Dueño que también es artista elige entre la suya y la del estudio', async () => {
    abrirMiPagina(duenioArtista, { 'GET /api/paginas': () => json([pagina()]) })
    await screen.findByRole('heading', { name: 'Ink' })

    fireEvent.click(screen.getByRole('button', { name: 'Estudio' }))

    await screen.findByText(/El estudio todavía no tiene su página/)
  })

  it('el «Sobre» es «Sobre mí» en la de un artista y «Sobre nosotros» en la del estudio (doc 07, 7)', async () => {
    abrirMiPagina(duenioArtista, { 'GET /api/paginas': () => json([pagina(), delEstudio()]) })
    await screen.findByRole('heading', { name: 'Ink' })
    screen.getByLabelText('Sobre mí')
    screen.getByText('Foto de «Sobre mí»')

    fireEvent.click(screen.getByRole('button', { name: 'Estudio' }))

    await screen.findByRole('heading', { name: 'Estudio' })
    screen.getByLabelText('Sobre nosotros')
    screen.getByText('Foto de «Sobre nosotros»')
  })
})

describe('crear la página', () => {
  it('un artista crea la suya con lo que escribió, y la pantalla pasa a mostrarla', async () => {
    let creada = false
    const pedidos = abrirMiPagina(artista, {
      'GET /api/paginas': () => json(creada ? [pagina({ bio: null, instagram: null, whatsApp: null, sobre: null })] : []),
      'POST /api/paginas': () => {
        creada = true
        return json({ id: 'pg1' }, 201)
      },
    })
    await screen.findByText(/Todavía no tenés tu página/)
    // Un artista también tiene ubicación y horarios (D-73). El link del mapa se carga al editarla: el alta no lo recibe.
    screen.getByLabelText('Ubicación')
    screen.getByLabelText('Horarios')
    expect(screen.queryByLabelText('Link de Google Maps')).toBeNull()

    escribir('Nombre', '  Ink  ')
    escribir('Bio', 'Black & grey')
    fireEvent.click(screen.getByRole('button', { name: 'Crear mi página' }))

    await screen.findByRole('heading', { name: 'Ink' })
    expect(pedidos().find((p) => p.metodo === 'POST')?.cuerpo).toEqual({
      delEstudio: false,
      nombre: 'Ink',
      bio: 'Black & grey',
      instagram: null,
      whatsApp: null,
      sobre: null,
      ubicacion: null,
      horarios: null,
    })
  })

  it('la del estudio pide además la ubicación y los horarios', async () => {
    const pedidos = abrirMiPagina(
      duenioArtista,
      {
        'GET /api/paginas': () => json([pagina()]),
        'POST /api/paginas': () => json({ id: 'pg2' }, 201),
      },
      '/mi-pagina?de=estudio',
    )
    await screen.findByText(/El estudio todavía no tiene su página/)

    escribir('Nombre', 'Estudio')
    escribir('Ubicación', 'Calle 1 n.º 100')
    escribir('Horarios', 'Martes a sábado, de 11 a 20')
    fireEvent.click(screen.getByRole('button', { name: 'Crear la página del estudio' }))

    await vi.waitFor(() =>
      expect(pedidos().find((p) => p.metodo === 'POST')?.cuerpo).toMatchObject({
        delEstudio: true,
        nombre: 'Estudio',
        ubicacion: 'Calle 1 n.º 100',
        horarios: 'Martes a sábado, de 11 a 20',
      }),
    )
  })

  it('sin nombre, dice qué falta y no manda nada', async () => {
    const pedidos = abrirMiPagina(artista, { 'GET /api/paginas': () => json([]) })
    await screen.findByText(/Todavía no tenés tu página/)

    fireEvent.click(screen.getByRole('button', { name: 'Crear mi página' }))

    await screen.findByText('Escribí el nombre.')
    expect(pedidos().filter((p) => p.metodo === 'POST')).toHaveLength(0)
  })

  it('cuenta los caracteres de la bio, y con más de 150 no deja crear', async () => {
    const pedidos = abrirMiPagina(artista, { 'GET /api/paginas': () => json([]) })
    await screen.findByText(/Todavía no tenés tu página/)
    screen.getByText('0 / 150')

    escribir('Nombre', 'Ink')
    escribir('Bio', 'a'.repeat(151))
    screen.getByText('151 / 150')
    fireEvent.click(screen.getByRole('button', { name: 'Crear mi página' }))

    await screen.findByText('La bio no puede pasar de 150 caracteres.')
    expect(pedidos().filter((p) => p.metodo === 'POST')).toHaveLength(0)
  })

  it('si la API la rechaza, muestra su mensaje', async () => {
    abrirMiPagina(artista, {
      'GET /api/paginas': () => json([]),
      'POST /api/paginas': () =>
        json({ status: 422, detail: 'La dirección «ink» ya la usa otra página.', regla: 'RN-BLG-07' }, 422),
    })
    await screen.findByText(/Todavía no tenés tu página/)

    escribir('Nombre', 'Ink')
    fireEvent.click(screen.getByRole('button', { name: 'Crear mi página' }))

    await screen.findByText('La dirección «ink» ya la usa otra página.')
  })
})
