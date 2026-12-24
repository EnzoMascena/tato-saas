import { cleanup, fireEvent, screen, waitFor } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { json } from '@/pruebas'
import { abrir, administrativo, artista, detalle, duenio } from './pruebasPublicacion'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const nico = { usuarioId: 'u2', nombre: 'Nico', seSumoEn: '2026-12-22T15:00:00+00:00' }
const emma = { usuarioId: 'u3', nombre: 'Emma', seSumoEn: '2026-12-20T15:00:00+00:00' }
const conLosDos = { 'GET /api/tatuadores': () => json([emma, nico]) }

const casilla = (nombre: string | RegExp) => screen.getByRole('checkbox', { name: nombre }) as HTMLInputElement
const guardado = (pedidos: ReturnType<typeof abrir>, metodo: string) =>
  pedidos().find((p) => p.metodo === metodo)?.cuerpo.tatuadores

describe('«¿Quién lo hizo?» (RN-BLG-15)', () => {
  it('al crear un trabajo, manda a los que se marcaron; también lo usa un Administrativo', async () => {
    const pedidos = abrir('/publicaciones/nueva', administrativo, {
      ...conLosDos,
      'POST /api/publicaciones': () => json({ id: 'p1' }, 201),
      'GET /api/publicaciones/p1': () => json(detalle()),
    })
    await screen.findByRole('group', { name: '¿Quién lo hizo? (opcional)' })

    fireEvent.change(screen.getByLabelText('Título'), { target: { value: 'Rosa' } })
    fireEvent.click(casilla('Nico'))
    fireEvent.click(casilla('Emma'))
    fireEvent.click(casilla('Emma'))
    fireEvent.click(screen.getByRole('button', { name: 'Crear publicación' }))

    await waitFor(() => expect(guardado(pedidos, 'POST')).toEqual(['u2']))
  })

  it('el que se fue sigue marcado y se conserva al guardar; si se saca, ya no aparece', async () => {
    const pedidos = abrir('/publicaciones/p1', duenio, {
      'GET /api/tatuadores': () => json([emma]),
      'GET /api/publicaciones/p1': () => json(detalle({ tatuadores: [{ usuarioId: 'u2', nombre: 'Nico' }] })),
      'PUT /api/publicaciones/p1': () => json({ version: 'v2' }),
    })
    await screen.findByRole('group', { name: '¿Quién lo hizo? (opcional)' })
    const deNico = 'Nico (ya no está en el estudio)'
    expect([casilla(deNico).checked, casilla('Emma').checked]).toEqual([true, false])

    fireEvent.click(casilla('Emma'))
    fireEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }))
    await waitFor(() => expect(guardado(pedidos, 'PUT')).toEqual(['u2', 'u3']))

    await waitFor(() => expect(casilla(deNico).disabled).toBe(false))
    fireEvent.click(casilla(deNico))
    fireEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }))
    await waitFor(() => expect(screen.queryByRole('checkbox', { name: deNico })).toBeNull())
    expect(pedidos().filter((p) => p.metodo === 'PUT').at(-1)?.cuerpo.tatuadores).toEqual(['u3'])
    expect(casilla('Emma').checked).toBe(true)
  })

  it('si la lista no carga, lo dice y al guardar no se pierde el crédito', async () => {
    const pedidos = abrir('/publicaciones/p1', duenio, {
      'GET /api/publicaciones/p1': () => json(detalle({ tatuadores: [{ usuarioId: 'u2', nombre: 'Nico' }] })),
      'PUT /api/publicaciones/p1': () => json({ version: 'v2' }),
    })
    await screen.findByText('No se pudieron cargar los tatuadores del estudio.')

    fireEvent.click(screen.getByRole('button', { name: 'Guardar cambios' }))

    await waitFor(() => expect(guardado(pedidos, 'PUT')).toEqual(['u2']))
  })

  it.each([
    ['en una entrada del blog', '/publicaciones/nueva?tipo=Blog', duenio, conLosDos],
    ['en la cuenta de un tatuador', '/publicaciones/nueva', artista, conLosDos],
    ['en un estudio sin tatuadores', '/publicaciones/nueva', duenio, { 'GET /api/tatuadores': () => json([]) }],
  ])('no aparece %s', async (_, ruta, usuario, rutas) => {
    const pedidos = abrir(ruta, usuario, rutas, '/api/tatuadores')
    await screen.findByRole('button', { name: 'Crear publicación' })
    await new Promise((seguir) => setTimeout(seguir, 20))

    expect(screen.queryByRole('group', { name: /Quién lo hizo/ })).toBeNull()
    // La cuenta de un tatuador y el blog ni preguntan.
    expect(pedidos()).toHaveLength(rutas === conLosDos ? 0 : 1)
  })
})
