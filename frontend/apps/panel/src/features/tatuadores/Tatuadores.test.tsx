import { cleanup, fireEvent, screen, waitFor } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { abrir, administrativo, duenio } from '@/features/publicaciones/pruebasPublicacion'
import { json } from '@/pruebas'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

// 15:00 UTC es mediodía en Argentina, la hora en que se muestran las fechas (D-43).
const nico = { usuarioId: 'u2', nombre: 'Nico', seSumoEn: '2026-12-22T15:00:00+00:00' }
const emma = { usuarioId: 'u3', nombre: 'Emma', seSumoEn: '2026-12-20T15:00:00+00:00' }

const posts = (pedidos: ReturnType<typeof abrir>) => pedidos().filter((p) => p.metodo === 'POST').map((p) => p.ruta)

describe('Tatuadores del estudio (D-78)', () => {
  it('muestra los tatuadores del estudio y desde cuándo están', async () => {
    abrir('/tatuadores', duenio, { 'GET /api/tatuadores': () => json([emma, nico]) })

    await screen.findByText('Nico')
    screen.getByText('Desde el 22/12/2026')
    screen.getByText('Emma')
    screen.getByText('Desde el 20/12/2026')
  })

  it('sin tatuadores, lo dice', async () => {
    abrir('/tatuadores', duenio, { 'GET /api/tatuadores': () => json([]) })

    await screen.findByText('Todavía no hay tatuadores en el estudio.')
  })

  it('invitar muestra el link, que se ve una sola vez, con su vencimiento, y lo comparte', async () => {
    const pedidos = abrir(
      '/tatuadores',
      duenio,
      {
        'GET /api/tatuadores': () => json([]),
        'POST /api/tatuadores/invitaciones': () => json({ codigo: 'abc123', venceEn: '2026-12-29T15:00:00+00:00' }),
      },
      '/api/tatuadores',
    )

    fireEvent.click(await screen.findByRole('button', { name: 'Invitar a un tatuador' }))

    const link = `${window.location.origin}/invitacion/abc123`
    await screen.findByText(link)
    screen.getByText(/Vence el 29\/12\/2026 12:00/)
    const compartir = vi.fn().mockResolvedValue(undefined)
    vi.stubGlobal('navigator', { share: compartir })
    fireEvent.click(screen.getByRole('button', { name: 'Compartir el link' }))
    await waitFor(() => expect(compartir).toHaveBeenCalledWith(expect.objectContaining({ url: link })))
    expect(posts(pedidos)).toEqual(['/api/tatuadores/invitaciones'])
  })

  it('sacar a un tatuador pide confirmar, y Cancelar no lo saca', async () => {
    let lista = [nico]
    const pedidos = abrir(
      '/tatuadores',
      duenio,
      {
        'GET /api/tatuadores': () => json(lista),
        'POST /api/tatuadores/u2/sacar': () => {
          lista = []
          return new Response(null, { status: 204 })
        },
      },
      '/api/tatuadores',
    )

    fireEvent.click(await screen.findByRole('button', { name: 'Sacar del estudio a Nico' }))
    fireEvent.click(screen.getByRole('button', { name: 'Cancelar' }))
    expect(posts(pedidos)).toEqual([])

    fireEvent.click(screen.getByRole('button', { name: 'Sacar del estudio a Nico' }))
    fireEvent.click(screen.getByRole('button', { name: 'Sí, sacar del estudio' }))

    await screen.findByText('Todavía no hay tatuadores en el estudio.')
    expect(posts(pedidos)).toEqual(['/api/tatuadores/u2/sacar'])
  })

  it('si la API no deja, muestra su mensaje', async () => {
    abrir('/tatuadores', duenio, {
      'GET /api/tatuadores': () => json([nico]),
      'POST /api/tatuadores/u2/sacar': () => json({ status: 404, detail: 'Ese tatuador no está en el estudio.' }, 404),
    })

    fireEvent.click(await screen.findByRole('button', { name: 'Sacar del estudio a Nico' }))
    fireEvent.click(screen.getByRole('button', { name: 'Sí, sacar del estudio' }))

    expect((await screen.findByRole('alert')).textContent).toContain('Ese tatuador no está en el estudio.')
  })

  it('un Administrativo no la gestiona, y no pide nada', async () => {
    const pedidos = abrir('/tatuadores', administrativo, {}, '/api/tatuadores')

    await screen.findByText('Los tatuadores del estudio los gestiona un Dueño.')
    expect(pedidos()).toHaveLength(0)
  })
})
