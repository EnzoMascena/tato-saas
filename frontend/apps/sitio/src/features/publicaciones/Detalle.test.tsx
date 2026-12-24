import { cleanup, fireEvent, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { json, renderizarSitio, simularApi } from '@/pruebas'
import { pagina } from '@/pruebasPagina'
import { lista } from '@/pruebasPublicacion'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const foto = (id: string) => ({ id, ancho: 800, alto: 1000 })

const detalle = (cambios: object = {}) => ({
  id: 'p1',
  tipo: 'Trabajo',
  titulo: 'Espiral',
  descripcion: 'Dos sesiones.',
  // 01:00 UTC del 12 es todavía el 11 en Argentina (D-43).
  publicadaEn: '2026-12-12T01:00:00+00:00',
  visitas: 0,
  fotos: [foto('f1'), foto('f2')],
  tatuadores: [],
  ...cambios,
})

const abrir = (datos: object) => {
  simularApi({
    'GET /api/publico/paginas/ink': () => json(pagina()),
    'GET /api/publico/paginas/ink/publicaciones': () => json(lista([], 0, 1)),
    'GET /api/publico/paginas/ink/publicaciones/p1': () => json(datos),
  })
  renderizarSitio('/ink/publicaciones/p1')
}

describe('el detalle', () => {
  it('muestra título, fecha, texto y fotos, que las flechas van pasando', async () => {
    abrir(detalle())

    await screen.findByRole('heading', { name: 'Espiral' })
    screen.getByText('11/12/2026')
    screen.getByText('Dos sesiones.')
    screen.getByRole('img', { name: 'Espiral, foto 2 de 2' })
    screen.getByText('1/2')

    fireEvent.click(screen.getByRole('button', { name: 'Foto siguiente' }))

    screen.getByText('2/2')
    expect(screen.queryByRole('button', { name: 'Foto siguiente' })).toBeNull()
    screen.getByRole('button', { name: 'Foto anterior' })
  })

  it('un trabajo de un estudio dice quiénes lo hicieron, con el link a su página (RN-BLG-15)', async () => {
    abrir(detalle({ tatuadores: [{ direccion: 'emma', nombre: 'Emma', foto: null }, { direccion: 'nico', nombre: 'Nico', foto: null }] }))

    await screen.findByRole('heading', { name: 'Hecho por' })
    expect(screen.getByRole('link', { name: 'Emma' }).getAttribute('href')).toBe('/emma')
    expect(screen.getByRole('link', { name: 'Nico' }).getAttribute('href')).toBe('/nico')
  })

  it('sin crédito, no dice nada', async () => {
    abrir(detalle())

    await screen.findByRole('heading', { name: 'Espiral' })
    expect(screen.queryByText('Hecho por')).toBeNull()
  })

  it('el texto muestra la negrita y la cursiva (D-72)', async () => {
    abrir(detalle({ descripcion: '*Dos* sesiones, _a mano_.' }))

    expect((await screen.findByText('Dos')).tagName).toBe('STRONG')
    expect(screen.getByText('a mano').tagName).toBe('EM')
  })

  it('«Volver», entrando directo por el link, lleva a la página', async () => {
    abrir(detalle())

    fireEvent.click(await screen.findByRole('button', { name: 'Volver' }))

    await screen.findByRole('heading', { name: 'Ink' })
  })

  it('«Compartir» sin menú del sistema copia el link', async () => {
    const escribir = vi.fn().mockResolvedValue(undefined)
    vi.stubGlobal('navigator', { clipboard: { writeText: escribir } })
    window.history.replaceState(null, '', '/ink/publicaciones/p1?de=ig')
    abrir(detalle())

    fireEvent.click((await screen.findAllByRole('button', { name: 'Compartir' }))[0])

    await screen.findByText('Link copiado')
    // Sin la marca de cómo llegó esta persona (D-77).
    expect(escribir).toHaveBeenCalledExactlyOnceWith(`${window.location.origin}/ink/publicaciones/p1`)
    window.history.replaceState(null, '', '/')
  })

  it('lo que no existe o no se ve lo dice (RN-BLG-01)', async () => {
    simularApi({})
    renderizarSitio('/ink/publicaciones/nada')

    expect(await screen.findByRole('heading', { name: 'Esta página no existe' })).toBeTruthy()
  })
})
