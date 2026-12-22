import { cleanup, fireEvent, screen, waitFor, within } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { artista, escribir } from '@/features/publicaciones/pruebasPublicacion'
import { json } from '@/pruebas'
import { abrirMiPagina, pagina } from './pruebasPagina'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
  vi.unstubAllEnvs()
})

const valor = (etiqueta: string) => (screen.getByLabelText(etiqueta) as HTMLInputElement).value

describe('editar los datos', () => {
  it('guarda todos los datos con su versión, y el cambio siguiente usa la que devolvió la API', async () => {
    const versiones = ['v2', 'v3']
    const pedidos = abrirMiPagina(artista, {
      'GET /api/paginas': () => json([pagina()]),
      'PUT /api/paginas/pg1': () => json({ version: versiones.shift() }),
    })
    await screen.findByRole('heading', { name: 'Ink' })
    expect(valor('Bio')).toBe('Black & grey')

    escribir('Nombre', 'Ink Studio')
    escribir('Bio', 'Solo black')
    fireEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }))

    await screen.findByRole('heading', { name: 'Ink Studio' })
    // El PUT reemplaza todo: también van la ubicación, los horarios y el link del mapa, aunque estén vacíos.
    expect(pedidos().find((p) => p.metodo === 'PUT')?.cuerpo).toEqual({
      nombre: 'Ink Studio',
      bio: 'Solo black',
      instagram: 'ink.tattoo',
      whatsApp: '+5492215550000',
      sobre: 'Tatúo desde 2015.',
      ubicacion: null,
      horarios: null,
      linkMapa: null,
      version: 'v1',
    })

    escribir('Sobre mí', '')
    fireEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }))

    await waitFor(() => expect(pedidos().filter((p) => p.metodo === 'PUT')).toHaveLength(2))
    expect(pedidos().filter((p) => p.metodo === 'PUT')[1].cuerpo).toMatchObject({ sobre: null, version: 'v2' })
  })

  it('la bio y el «Sobre» tienen negrita y cursiva, y el cambio cuenta como sin guardar (D-72)', async () => {
    abrirMiPagina(artista, { 'GET /api/paginas': () => json([pagina()]) })
    await screen.findByRole('heading', { name: 'Ink' })
    const bio = screen.getByLabelText('Bio') as HTMLTextAreaElement

    bio.setSelectionRange(0, 5)
    fireEvent.click(within(screen.getByRole('group', { name: 'Formato de Bio' })).getByRole('button', { name: 'Negrita' }))

    expect(bio.value).toBe('*Black* & grey')
    screen.getByRole('group', { name: 'Formato de Sobre mí' })

    fireEvent.click(screen.getByRole('link', { name: 'Publicaciones' }))

    expect((await screen.findByRole('alert')).textContent).toContain('Tenés cambios sin guardar')
  })

  it('manda el link de Google Maps, y si no tiene un lugar, muestra el motivo de la API (D-73, RN-BLG-19)', async () => {
    const motivo = 'No pudimos leer el lugar de ese link. En Google Maps, buscá el lugar, tocá Compartir y copiá el link.'
    const respuestas = [json({ status: 422, regla: 'RN-BLG-19', detail: motivo }, 422), json({ version: 'v2' })]
    const pedidos = abrirMiPagina(artista, {
      'GET /api/paginas': () => json([pagina()]),
      'PUT /api/paginas/pg1': () => respuestas.shift()!,
    })
    await screen.findByRole('heading', { name: 'Ink' })
    expect(screen.getByLabelText('Link de Google Maps').getAttribute('aria-describedby')).toBe('linkMapa-ayuda')

    escribir('Ubicación', 'City Bell')
    escribir('Link de Google Maps', '  https://maps.app.goo.gl/sin-lugar  ')
    fireEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }))

    expect((await screen.findByRole('alert')).textContent).toContain(motivo)

    escribir('Link de Google Maps', 'https://maps.app.goo.gl/AohD1tG48APhTdUM8')
    fireEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }))

    await waitFor(() => expect(pedidos().filter((p) => p.metodo === 'PUT')).toHaveLength(2))
    const [primero, segundo] = pedidos().filter((p) => p.metodo === 'PUT')
    expect(primero.cuerpo).toMatchObject({ ubicacion: 'City Bell', linkMapa: 'https://maps.app.goo.gl/sin-lugar' })
    expect(segundo.cuerpo).toMatchObject({ linkMapa: 'https://maps.app.goo.gl/AohD1tG48APhTdUM8', version: 'v1' })
  })

  it('si otra persona la cambió (409), lo avisa sin pisar su cambio, y Recargar trae lo último', async () => {
    let actual = pagina()
    abrirMiPagina(artista, {
      'GET /api/paginas': () => json([actual]),
      'PUT /api/paginas/pg1': () => json({ status: 409, detail: 'La página cambió.' }, 409),
    })
    await screen.findByRole('heading', { name: 'Ink' })

    escribir('Bio', 'Mi cambio')
    fireEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }))

    expect((await screen.findByRole('alert')).textContent).toContain('Alguien cambió esta página')

    actual = pagina({ bio: 'El cambio del otro', version: 'v9' })
    fireEvent.click(screen.getByRole('button', { name: 'Recargar' }))

    await waitFor(() => expect(valor('Bio')).toBe('El cambio del otro'))
    expect(screen.queryByRole('alert')).toBeNull()
  })

  it('con cambios sin guardar, pregunta antes de irse', async () => {
    abrirMiPagina(artista, { 'GET /api/paginas': () => json([pagina()]) })
    await screen.findByRole('heading', { name: 'Ink' })

    escribir('Bio', 'Un cambio sin guardar')
    fireEvent.click(screen.getByRole('link', { name: 'Publicaciones' }))

    expect((await screen.findByRole('alert')).textContent).toContain('Tenés cambios sin guardar')
  })
})

describe('mostrar u ocultar', () => {
  it('una página oculta se muestra con su versión, y después se oculta con la que devolvió la API', async () => {
    const pedidos = abrirMiPagina(artista, {
      'GET /api/paginas': () => json([pagina()]),
      'POST /api/paginas/pg1/mostrar': () => json({ version: 'v2' }),
      'POST /api/paginas/pg1/ocultar': () => json({ version: 'v3' }),
    })
    await screen.findByText('Oculta: todavía no aparece en el sitio')

    fireEvent.click(screen.getByRole('button', { name: 'Mostrar en el sitio' }))
    await screen.findByText('Visible en el sitio')

    fireEvent.click(screen.getByRole('button', { name: 'Ocultar' }))
    await screen.findByText('Oculta: todavía no aparece en el sitio')

    expect(pedidos().filter((p) => p.metodo === 'POST').map((p) => [p.ruta, p.cuerpo])).toEqual([
      ['/api/paginas/pg1/mostrar', { version: 'v1' }],
      ['/api/paginas/pg1/ocultar', { version: 'v2' }],
    ])
  })

  it('al ocultarla, «Ver página» se va de la barra, y al mostrarla vuelve (D-80)', async () => {
    vi.stubEnv('VITE_URL_SITIO', 'https://tato.test/')
    let actual = pagina({ visible: true })
    abrirMiPagina(artista, {
      'GET /api/paginas': () => json([actual]),
      'POST /api/paginas/pg1/ocultar': () => {
        actual = { ...actual, visible: false, version: 'v2' }
        return json({ version: 'v2' })
      },
      'POST /api/paginas/pg1/mostrar': () => {
        actual = { ...actual, visible: true, version: 'v3' }
        return json({ version: 'v3' })
      },
    })
    await screen.findByRole('link', { name: /Ver página/ })

    fireEvent.click(screen.getByRole('button', { name: 'Ocultar' }))
    await waitFor(() => expect(screen.queryByRole('link', { name: /Ver página/ })).toBeNull())

    fireEvent.click(screen.getByRole('button', { name: 'Mostrar en el sitio' }))
    await screen.findByRole('link', { name: /Ver página/ })
  })

  it('si otra persona la cambió (409), lo avisa y no la muestra', async () => {
    abrirMiPagina(artista, {
      'GET /api/paginas': () => json([pagina()]),
      'POST /api/paginas/pg1/mostrar': () => json({ status: 409, detail: 'La página cambió.' }, 409),
    })
    await screen.findByText('Oculta: todavía no aparece en el sitio')

    fireEvent.click(screen.getByRole('button', { name: 'Mostrar en el sitio' }))

    expect((await screen.findByRole('alert')).textContent).toContain('Alguien cambió esta página')
    screen.getByText('Oculta: todavía no aparece en el sitio')
  })
})
