import { cleanup, screen } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { json, renderizarSitio, simularApi } from '@/pruebas'
import { pagina } from '@/pruebasPagina'

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

const abrir = (datos: object) => {
  simularApi({ 'GET /api/publico/paginas/ink': () => json(datos) })
  renderizarSitio('/ink/sobre')
}

const enlace = (direccion: string, nombre: string) => ({ direccion, nombre, foto: null })

describe('«Sobre» (doc 07, 7.4)', () => {
  it('la de un artista muestra el texto y el link a cada estudio donde trabaja, sin ubicación ni artistas', async () => {
    abrir(pagina({ estudios: [enlace('alkimya', 'Alkimya'), enlace('budha', 'Budha')] }))

    await screen.findByText('Tatúo desde 2015.')
    expect(screen.getByRole('link', { name: 'Alkimya' }).getAttribute('href')).toBe('/alkimya')
    expect(screen.getByRole('link', { name: 'Budha' }).getAttribute('href')).toBe('/budha')
    screen.getByRole('heading', { name: 'Trabaja en' })
    expect(screen.queryByRole('heading', { name: 'Ubicación' })).toBeNull()
    expect(screen.queryByRole('heading', { name: 'Artistas' })).toBeNull()
  })

  it('la del estudio suma la ubicación, los horarios y sus artistas', async () => {
    abrir(
      pagina({
        esDelEstudio: true,
        ubicacion: 'Calle 1 n.º 100',
        horarios: 'Martes a sábado',
        artistas: [enlace('emma', 'Emma')],
      }),
    )

    await screen.findByText('Calle 1 n.º 100')
    screen.getByText('Martes a sábado')
    expect(screen.getByRole('link', { name: 'Emma' }).getAttribute('href')).toBe('/emma')
    expect(screen.queryByRole('heading', { name: 'Trabaja en' })).toBeNull()
  })

  it('la bio, el texto y los horarios muestran la negrita y la cursiva; la ubicación, no (D-72)', async () => {
    abrir(
      pagina({
        esDelEstudio: true,
        bio: 'Blackwork _a mano_',
        sobre: 'Somos *un equipo*',
        ubicacion: 'Calle *1*',
        horarios: '*Martes* a sábado',
      }),
    )

    expect((await screen.findByText('a mano')).tagName).toBe('EM')
    expect(screen.getByText('un equipo').tagName).toBe('STRONG')
    expect(screen.getByText('Martes').tagName).toBe('STRONG')
    screen.getByText('Calle *1*')
  })

  it('con un lugar en Google Maps, muestra el mapa chico y el botón para abrirlo, también en la de un artista (D-73)', async () => {
    const link = 'https://maps.app.goo.gl/AohD1tG48APhTdUM8'
    abrir(pagina({ sobre: null, ubicacion: 'City Bell', mapa: { link, latitud: -34.951616, longitud: -58.000106, zoom: 15 } }))

    const mapa = await screen.findByTitle('Mapa de Ink')
    expect(mapa.getAttribute('src')).toBe('https://maps.google.com/maps?q=-34.951616,-58.000106&z=15&output=embed')
    expect(mapa.getAttribute('loading')).toBe('lazy')
    const boton = screen.getByRole('link', { name: 'Abrir en Google Maps' })
    expect([boton.getAttribute('href'), boton.getAttribute('target')]).toEqual([link, '_blank'])
    // Con borde: sin cn, el transparente de todo botón le gana al del que tiene borde.
    expect(boton.className).not.toContain('border-transparent')
    screen.getByText('City Bell')
  })

  it('sin lugar en Google Maps, no hay mapa', async () => {
    abrir(pagina({ ubicacion: 'City Bell' }))

    await screen.findByText('City Bell')
    expect(screen.queryByTitle('Mapa de Ink')).toBeNull()
  })

  it('sin nada cargado, lo dice', async () => {
    abrir(pagina({ sobre: null }))

    expect(await screen.findByText('Todavía no hay nada para contar.')).toBeTruthy()
  })
})
