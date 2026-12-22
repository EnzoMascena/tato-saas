import { cleanup, fireEvent, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { abrir, artista } from '@/features/publicaciones/pruebasPublicacion'
import { json } from '@/pruebas'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const alkimya = { estudioId: 'e2', nombre: 'Alkimya', seSumoEn: '2026-12-22T15:00:00+00:00' }
const posts = (pedidos: ReturnType<typeof abrir>) =>
  pedidos().filter((p) => p.metodo === 'POST').map((p) => [p.ruta, p.cuerpo])

describe('la invitación a un estudio (D-78, RN-BLG-16)', () => {
  it('muestra de qué estudio es y hasta cuándo sirve, y al sumarse lleva a sus estudios', async () => {
    let sumado = false
    const pedidos = abrir(
      '/invitacion/abc123',
      artista,
      {
        'POST /api/invitaciones/ver': () => json({ estudio: 'Alkimya', venceEn: '2026-12-29T15:00:00+00:00' }),
        'POST /api/invitaciones/aceptar': () => {
          sumado = true
          return new Response(null, { status: 204 })
        },
        'GET /api/estudios': () => json(sumado ? [alkimya] : []),
      },
      '/api/',
    )

    const invito = await screen.findByText(/te invitó a sumarte como tatuador/)
    expect(invito.textContent).toBe('Alkimya te invitó a sumarte como tatuador.')
    screen.getByText(/Vence el 29\/12\/2026 12:00/)
    fireEvent.click(screen.getByRole('button', { name: 'Sumarme a Alkimya' }))

    await screen.findByRole('heading', { name: 'Estudios' })
    await screen.findByText('Alkimya')
    expect(posts(pedidos)).toEqual([
      ['/api/invitaciones/ver', { codigo: 'abc123' }],
      ['/api/invitaciones/aceptar', { codigo: 'abc123' }],
    ])
  })

  it('si el link ya no sirve, muestra el motivo de la API y no deja sumarse', async () => {
    abrir('/invitacion/abc123', artista, {
      'POST /api/invitaciones/ver': () =>
        json(
          { status: 422, detail: 'Esta invitación ya se usó. Pedile al estudio otro link.', regla: 'RN-BLG-16' },
          422,
        ),
    })

    await screen.findByText('Esta invitación ya se usó. Pedile al estudio otro link.')
    expect(screen.queryByRole('button', { name: /Sumarme/ })).toBeNull()
  })

  it('si no se puede sumar, muestra el motivo de la API', async () => {
    abrir('/invitacion/abc123', artista, {
      'POST /api/invitaciones/ver': () => json({ estudio: 'Alkimya', venceEn: '2026-12-29T15:00:00+00:00' }),
      'POST /api/invitaciones/aceptar': () =>
        json({ status: 422, detail: 'Ya sos parte de este estudio.', regla: 'RN-BLG-16' }, 422),
    })

    fireEvent.click(await screen.findByRole('button', { name: 'Sumarme a Alkimya' }))

    expect((await screen.findByRole('alert')).textContent).toContain('Ya sos parte de este estudio.')
  })
})
