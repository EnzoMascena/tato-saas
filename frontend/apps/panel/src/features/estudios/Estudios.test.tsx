import { cleanup, fireEvent, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { abrir, artista, duenio } from '@/features/publicaciones/pruebasPublicacion'
import { json } from '@/pruebas'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const alkimya = { estudioId: 'e2', nombre: 'Alkimya', seSumoEn: '2026-12-22T15:00:00+00:00' }
const posts = (pedidos: ReturnType<typeof abrir>) => pedidos().filter((p) => p.metodo === 'POST').map((p) => p.ruta)

describe('los estudios del tatuador (D-78, RN-BLG-16)', () => {
  it('muestra sus estudios y desde cuándo está en cada uno', async () => {
    abrir('/estudios', artista, { 'GET /api/estudios': () => json([alkimya]) })

    await screen.findByText('Alkimya')
    screen.getByText('Desde el 22/12/2026')
  })

  it('sin estudios, dice cómo sumarse a uno', async () => {
    abrir('/estudios', artista, { 'GET /api/estudios': () => json([]) })

    await screen.findByText(/Todavía no estás en ningún estudio/)
  })

  it('irse pide confirmar, y Cancelar no lo saca', async () => {
    let lista = [alkimya]
    const pedidos = abrir(
      '/estudios',
      artista,
      {
        'GET /api/estudios': () => json(lista),
        'POST /api/estudios/e2/irme': () => {
          lista = []
          return new Response(null, { status: 204 })
        },
      },
      '/api/estudios',
    )

    fireEvent.click(await screen.findByRole('button', { name: 'Irme de Alkimya' }))
    fireEvent.click(screen.getByRole('button', { name: 'Cancelar' }))
    expect(posts(pedidos)).toEqual([])

    fireEvent.click(screen.getByRole('button', { name: 'Irme de Alkimya' }))
    fireEvent.click(screen.getByRole('button', { name: 'Sí, irme del estudio' }))

    await screen.findByText(/Todavía no estás en ningún estudio/)
    expect(posts(pedidos)).toEqual(['/api/estudios/e2/irme'])
  })

  it('la cuenta de un estudio no tiene estudios, y no pide nada', async () => {
    const pedidos = abrir('/estudios', duenio, {}, '/api/estudios')

    await screen.findByText('Los estudios son de la cuenta de un tatuador.')
    expect(pedidos()).toHaveLength(0)
  })
})
