import { cleanup, fireEvent, screen, waitFor } from '@testing-library/react'
import { afterEach, describe, expect, it, vi } from 'vitest'
import { artista } from '@/features/publicaciones/pruebasPublicacion'
import { json } from '@/pruebas'
import { abrirMiPagina, pagina } from './pruebasPagina'

const jpg = (nombre: string) => new File(['contenido'], nombre, { type: 'image/jpeg' })

const elegir = (etiqueta: string, archivo: File) =>
  fireEvent.change(screen.getByLabelText(etiqueta), { target: { files: [archivo] } })

const fotoSubida = (id: string, version: string) => () =>
  json({ foto: { id, ancho: 800, alto: 800 }, version }, 201)

afterEach(() => {
  cleanup()
  vi.unstubAllGlobals()
})

describe('las fotos de la página', () => {
  it('sube la foto o logo y la de «Sobre», cada una con la versión que dejó la anterior', async () => {
    const pedidos = abrirMiPagina(artista, {
      'GET /api/paginas': () => json([pagina()]),
      'POST /api/paginas/pg1/fotos/Encabezado': fotoSubida('fe1', 'v2'),
      'POST /api/paginas/pg1/fotos/Sobre': fotoSubida('fs1', 'v3'),
    })
    await screen.findByRole('button', { name: 'Subir la foto o logo' })
    expect(screen.getAllByText('Todavía no hay.')).toHaveLength(2)

    elegir('Elegir la foto o logo', jpg('logo.jpg'))
    expect((await screen.findByAltText('Foto o logo')).getAttribute('src')).toBe('/api/fotos/fe1/miniatura')

    elegir('Elegir la foto de «Sobre mí»', jpg('yo.jpg'))
    expect((await screen.findByAltText('Foto de «Sobre mí»')).getAttribute('src')).toBe('/api/fotos/fs1/miniatura')

    const versiones = pedidos()
      .filter((p) => p.metodo === 'POST')
      .map((p) => (p.cuerpo as FormData).get('version'))
    expect(versiones).toEqual(['v1', 'v2'])
  })

  it('con una foto, ofrece cambiarla: subir otra la reemplaza', async () => {
    abrirMiPagina(artista, {
      'GET /api/paginas': () => json([pagina({ foto: { id: 'fe1', ancho: 800, alto: 800 } })]),
      'POST /api/paginas/pg1/fotos/Encabezado': fotoSubida('fe2', 'v2'),
    })
    expect((await screen.findByAltText('Foto o logo')).getAttribute('src')).toBe('/api/fotos/fe1/miniatura')

    screen.getByRole('button', { name: 'Cambiar la foto o logo' })
    elegir('Elegir la foto o logo', jpg('logo-nuevo.jpg'))

    await waitFor(() =>
      expect(screen.getByAltText('Foto o logo').getAttribute('src')).toBe('/api/fotos/fe2/miniatura'),
    )
  })

  it('quitar pide confirmar, y Sí la quita con la versión', async () => {
    const pedidos = abrirMiPagina(artista, {
      'GET /api/paginas': () => json([pagina({ fotoSobre: { id: 'fs1', ancho: 800, alto: 1000 } })]),
      'POST /api/paginas/pg1/fotos/Sobre/quitar': () => json({ version: 'v2' }),
    })
    await screen.findByAltText('Foto de «Sobre mí»')

    fireEvent.click(screen.getByRole('button', { name: 'Quitar la foto de «Sobre mí»' }))
    expect(pedidos().filter((p) => p.metodo === 'POST')).toHaveLength(0)
    fireEvent.click(screen.getByRole('button', { name: 'Sí, quitar la foto de «Sobre mí»' }))

    await waitFor(() => expect(screen.getAllByText('Todavía no hay.')).toHaveLength(2))
    expect(pedidos().find((p) => p.metodo === 'POST')?.cuerpo).toEqual({ version: 'v1' })
  })

  it('si la API rechaza la foto, muestra su mensaje', async () => {
    abrirMiPagina(artista, {
      'GET /api/paginas': () => json([pagina()]),
      'POST /api/paginas/pg1/fotos/Encabezado': () =>
        json({ status: 400, detail: 'El archivo no es una imagen JPEG, PNG ni WebP.' }, 400),
    })
    await screen.findByRole('button', { name: 'Subir la foto o logo' })

    elegir('Elegir la foto o logo', jpg('documento.jpg'))

    await screen.findByText('El archivo no es una imagen JPEG, PNG ni WebP.')
    expect(screen.getAllByText('Todavía no hay.')).toHaveLength(2)
  })
})
