import { abrir, artista } from '@/features/publicaciones/pruebasPublicacion'

export const duenioArtista = { ...artista, roles: ['Duenio', 'Tatuador'] }

export const pagina = (cambios: object = {}) => ({
  id: 'pg1',
  esDelEstudio: false,
  tatuadorId: 't1',
  direccion: 'ink',
  nombre: 'Ink',
  bio: 'Black & grey',
  instagram: 'ink.tattoo',
  whatsApp: '+5492215550000',
  sobre: 'Tatúo desde 2015.',
  ubicacion: null,
  horarios: null,
  linkMapa: null,
  foto: null,
  fotoSobre: null,
  visible: false,
  actualizadaEn: '2026-12-11T13:30:00+00:00',
  version: 'v1',
  ...cambios,
})

export const delEstudio = (cambios: object = {}) =>
  pagina({
    id: 'pg2',
    esDelEstudio: true,
    tatuadorId: null,
    direccion: 'estudio',
    nombre: 'Estudio',
    ubicacion: 'Calle 1 n.º 100',
    horarios: 'Martes a sábado, de 11 a 20',
    ...cambios,
  })

/**
 * «Mi página» abierta con sesión de esa persona. Devuelve los pedidos que se hicieron a /api/paginas.
 */
export const abrirMiPagina = (
  usuario: object,
  rutas: Record<string, (url: URL) => Response | Promise<Response>> = {},
  ruta = '/mi-pagina',
) => abrir(ruta, usuario, rutas, '/api/paginas')
