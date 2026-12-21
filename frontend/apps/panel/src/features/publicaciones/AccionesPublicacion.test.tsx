import { cleanup, fireEvent, screen, waitFor } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { pagina } from '@/features/paginas/pruebasPagina'
import { json } from '@/pruebas'
import { abrir, administrativo, artista, detalle, duenio, escribir, foto } from './pruebasPublicacion'

const lista = { fotos: [foto(1)], tieneConsentimiento: true }

const publicar = () => screen.getByRole('button', { name: /^(Publicar|Volver a publicar)$/ })

const cambios = (pedidos: ReturnType<typeof abrir>) => pedidos().filter((p) => p.metodo === 'POST')

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
  vi.unstubAllEnvs()
})

describe('consentimiento (RN-BLG-03)', () => {
  it('confirmarlo manda la versión, deja la casilla marcada y sin poder desmarcarse, y la versión nueva sigue', async () => {
    const pedidos = abrir('/publicaciones/p1', artista, {
      'GET /api/publicaciones/p1': () => json(detalle({ fotos: [foto(1)] })),
      'POST /api/publicaciones/p1/consentimiento': () => json({ version: 'v2' }),
      'POST /api/publicaciones/p1/publicar': () => json({ version: 'v3' }),
    })
    const casilla = (await screen.findByLabelText('El cliente aceptó que se publiquen las fotos')) as HTMLInputElement
    expect(casilla.checked).toBe(false)

    fireEvent.click(casilla)

    await waitFor(() => expect(casilla.checked).toBe(true))
    expect(casilla.disabled).toBe(true)
    screen.getByText(/Confirmado\. Queda registrado quién lo confirmó y cuándo/)
    expect(cambios(pedidos)[0].cuerpo).toEqual({ version: 'v1' })

    fireEvent.click(publicar())
    await screen.findByText('Publicada')
    expect(cambios(pedidos)[1].cuerpo).toEqual({ version: 'v2' })
  })

  it('una publicación que ya lo tiene lo muestra confirmado', async () => {
    abrir('/publicaciones/p1', artista, { 'GET /api/publicaciones/p1': () => json(detalle(lista)) })

    const casilla = (await screen.findByLabelText('El cliente aceptó que se publiquen las fotos')) as HTMLInputElement

    expect(casilla.checked).toBe(true)
    expect(casilla.disabled).toBe(true)
  })

  it('si la API no deja confirmarlo (403), muestra el mensaje y no lo marca', async () => {
    abrir('/publicaciones/p1', artista, {
      'GET /api/publicaciones/p1': () => json(detalle()),
      'POST /api/publicaciones/p1/consentimiento': () =>
        json({ status: 403, detail: 'Solo un Dueño o un Administrativo puede gestionar las publicaciones del estudio.' }, 403),
    })
    const casilla = (await screen.findByLabelText('El cliente aceptó que se publiquen las fotos')) as HTMLInputElement

    fireEvent.click(casilla)

    expect((await screen.findByRole('alert')).textContent).toBe(
      'Solo un Dueño o un Administrativo puede gestionar las publicaciones del estudio.',
    )
    expect(casilla.checked).toBe(false)
  })
})

describe('publicar y ocultar (RN-BLG-06)', () => {
  it('dice qué falta para publicar, y no deja hasta que está todo', async () => {
    abrir('/publicaciones/p1', artista, { 'GET /api/publicaciones/p1': () => json(detalle()) })
    await screen.findByText('Para publicar falta:')

    screen.getByText('Agregá al menos una foto.')
    screen.getByText('Confirmá que el cliente aceptó que se publiquen las fotos.')
    expect(publicar().hasAttribute('disabled')).toBe(true)
  })

  it('con una foto pero sin consentimiento, falta solo el consentimiento', async () => {
    abrir('/publicaciones/p1', artista, {
      'GET /api/publicaciones/p1': () => json(detalle({ fotos: [foto(1)] })),
    })
    await screen.findByText('Para publicar falta:')

    expect(screen.queryByText('Agregá al menos una foto.')).toBeNull()
    screen.getByText('Confirmá que el cliente aceptó que se publiquen las fotos.')
    expect(publicar().hasAttribute('disabled')).toBe(true)
  })

  it('una entrada del blog no pide el consentimiento: con una foto, ya se puede publicar (D-66)', async () => {
    const pedidos = abrir('/publicaciones/p1', artista, {
      'GET /api/publicaciones/p1': () => json(detalle({ tipo: 'Blog', fotos: [foto(1)] })),
      'POST /api/publicaciones/p1/publicar': () => json({ version: 'v2' }),
    })
    await screen.findByRole('heading', { name: 'Publicar' })

    expect(screen.queryByRole('checkbox', { name: 'El cliente aceptó que se publiquen las fotos' })).toBeNull()
    expect(screen.queryByText('Para publicar falta:')).toBeNull()
    fireEvent.click(publicar())

    await screen.findByText('Publicada')
    expect(cambios(pedidos).map((p) => p.ruta)).toEqual(['/api/publicaciones/p1/publicar'])
  })

  it('con foto y consentimiento publica, y después se puede ocultar sin borrar', async () => {
    const pedidos = abrir('/publicaciones/p1', artista, {
      'GET /api/publicaciones/p1': () => json(detalle(lista)),
      'POST /api/publicaciones/p1/publicar': () => json({ version: 'v2' }),
      'POST /api/publicaciones/p1/ocultar': () => json({ version: 'v3' }),
    })
    await screen.findByRole('heading', { name: 'Publicar' })
    expect(screen.queryByText('Para publicar falta:')).toBeNull()

    fireEvent.click(publicar())

    await screen.findByText('Publicada')
    fireEvent.click(screen.getByRole('button', { name: 'Ocultar' }))
    await screen.findByText('Oculta')

    expect(cambios(pedidos).map((p) => [p.ruta, p.cuerpo.version])).toEqual([
      ['/api/publicaciones/p1/publicar', 'v1'],
      ['/api/publicaciones/p1/ocultar', 'v2'],
    ])
    // Ocultar no borra: la publicación sigue, con sus fotos, y se puede volver a publicar.
    screen.getByRole('heading', { name: 'Fotos (1)' })
    screen.getByRole('button', { name: 'Volver a publicar' })
  })

  it('con cambios sin guardar, pide guardar antes de publicar', async () => {
    abrir('/publicaciones/p1', artista, { 'GET /api/publicaciones/p1': () => json(detalle(lista)) })
    await screen.findByRole('heading', { name: 'Publicar' })
    expect(publicar().hasAttribute('disabled')).toBe(false)

    escribir('Título', 'Otro título')

    await screen.findByText('Guardá los cambios antes de publicar.')
    expect(publicar().hasAttribute('disabled')).toBe(true)
  })

  it('si una regla no lo deja publicar (422), muestra el mensaje de la API', async () => {
    abrir('/publicaciones/p1', artista, {
      'GET /api/publicaciones/p1': () => json(detalle(lista)),
      'POST /api/publicaciones/p1/publicar': () =>
        json({ status: 422, detail: 'Falta el consentimiento del cliente.', regla: 'RN-BLG-03' }, 422),
    })
    await screen.findByRole('heading', { name: 'Publicar' })

    fireEvent.click(publicar())

    expect((await screen.findByRole('alert')).textContent).toBe('Falta el consentimiento del cliente.')
    screen.getByText('Borrador')
  })
})

describe('verla en el sitio (D-80)', () => {
  const verla = () => screen.queryByRole('link', { name: /Verla en el sitio/ })

  it('aparece al publicarla, con el link a su detalle en el sitio, y se va al ocultarla', async () => {
    vi.stubEnv('VITE_URL_SITIO', 'https://tato.test/')
    abrir('/publicaciones/p1', artista, {
      'GET /api/publicaciones/p1': () => json(detalle(lista)),
      'GET /api/paginas': () => json([pagina({ visible: true })]),
      'POST /api/publicaciones/p1/publicar': () => json({ version: 'v2' }),
      'POST /api/publicaciones/p1/ocultar': () => json({ version: 'v3' }),
    })
    // Con «Ver página» en la barra, la página ya llegó.
    await screen.findByRole('link', { name: /Ver página/ })
    await screen.findByRole('heading', { name: 'Publicar' })
    expect(verla()).toBeNull()

    fireEvent.click(publicar())

    const link = await screen.findByRole('link', { name: 'Verla en el sitio (se abre en otra pestaña)' })
    expect(link.getAttribute('href')).toBe('https://tato.test/ink/publicaciones/p1')

    fireEvent.click(screen.getByRole('button', { name: 'Ocultar' }))
    await screen.findByText('Oculta')
    expect(verla()).toBeNull()
  })

  it('con la página oculta no aparece, aunque esté publicada', async () => {
    vi.stubEnv('VITE_URL_SITIO', 'https://tato.test/')
    abrir('/publicaciones/p1', artista, {
      'GET /api/publicaciones/p1': () => json(detalle({ ...lista, estado: 'Publicada' })),
      'GET /api/paginas': () => json([pagina({ visible: false, foto: { id: 'logo', ancho: 400, alto: 400 } })]),
    })
    // Con la foto en la barra, la página ya llegó.
    await waitFor(() => expect(screen.getByRole('banner').querySelector('img')).not.toBeNull())
    await screen.findByRole('button', { name: 'Ocultar' })

    expect(verla()).toBeNull()
  })
})

describe('los botones según el rol y la página (D-51)', () => {
  it('un Dueño o un Administrativo puede publicar en la página del estudio', async () => {
    abrir('/publicaciones/p1', duenio, {
      'GET /api/publicaciones/p1': () => json(detalle({ ...lista })),
    })
    await screen.findByRole('button', { name: 'Publicar' })
    cleanup()

    abrir('/publicaciones/p1', administrativo, {
      'GET /api/publicaciones/p1': () => json(detalle({ ...lista })),
    })
    await screen.findByRole('button', { name: 'Publicar' })
  })
})

describe('eliminar (D-65)', () => {
  const eliminada = () => new Response(null, { status: 204 })

  it('pide confirmar, y Cancelar no borra nada', async () => {
    const pedidos = abrir('/publicaciones/p1', artista, { 'GET /api/publicaciones/p1': () => json(detalle(lista)) })

    fireEvent.click(await screen.findByRole('button', { name: 'Eliminar la publicación' }))
    screen.getByText(/Se borra con sus fotos y no se puede deshacer/)
    fireEvent.click(screen.getByRole('button', { name: 'Cancelar' }))

    screen.getByRole('button', { name: 'Eliminar la publicación' })
    expect(cambios(pedidos)).toHaveLength(0)
  })

  it('confirmar la elimina con su versión y vuelve a la lista, aunque hubiera cambios sin guardar', async () => {
    const pedidos = abrir('/publicaciones/p1', artista, {
      'GET /api/publicaciones/p1': () => json(detalle(lista)),
      'POST /api/publicaciones/p1/eliminar': eliminada,
      'GET /api/publicaciones': () => json({ items: [], numeroPagina: 1, tamanioPagina: 20, total: 0 }),
    })
    await screen.findByRole('heading', { name: 'Publicar' })
    escribir('Título', 'Otro título')

    fireEvent.click(screen.getByRole('button', { name: 'Eliminar la publicación' }))
    fireEvent.click(screen.getByRole('button', { name: 'Sí, eliminar' }))

    await screen.findByText('No hay publicaciones para mostrar.')
    expect(screen.queryByText('Tenés cambios sin guardar. Si salís, se pierden.')).toBeNull()
    expect(cambios(pedidos).map((p) => [p.ruta, p.cuerpo.version])).toEqual([['/api/publicaciones/p1/eliminar', 'v1']])
  })

  it('si alguien la cambió (409), avisa y no sale de la pantalla', async () => {
    abrir('/publicaciones/p1', artista, {
      'GET /api/publicaciones/p1': () => json(detalle(lista)),
      'POST /api/publicaciones/p1/eliminar': () => json({ status: 409, detail: 'Cambió.' }, 409),
    })

    fireEvent.click(await screen.findByRole('button', { name: 'Eliminar la publicación' }))
    fireEvent.click(screen.getByRole('button', { name: 'Sí, eliminar' }))

    await screen.findByText(/Alguien cambió esta publicación/)
    screen.getByRole('heading', { name: 'Publicar' })
  })
})
