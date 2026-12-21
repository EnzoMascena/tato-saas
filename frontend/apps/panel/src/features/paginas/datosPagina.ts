import type { PaginaDetalle } from '@tato/api-client'
import type { ValoresPagina } from './FormularioPagina'

/**
 * Los valores del formulario a partir de la página, o vacíos para crearla.
 */
export const valoresDe = (pagina?: PaginaDetalle): ValoresPagina => ({
  nombre: pagina?.nombre ?? '',
  bio: pagina?.bio ?? '',
  instagram: pagina?.instagram ?? '',
  whatsApp: pagina?.whatsApp ?? '',
  sobre: pagina?.sobre ?? '',
  ubicacion: pagina?.ubicacion ?? '',
  horarios: pagina?.horarios ?? '',
  linkMapa: pagina?.linkMapa ?? '',
})

/**
 * Los valores como los espera la API para crearla: sin espacios de más, y null lo que está vacío. Sin el link del mapa,
 * que se manda al editarla (D-73).
 */
export function datosDe(valores: ValoresPagina) {
  const opcional = (texto: string) => texto.trim() || null

  return {
    nombre: valores.nombre.trim(),
    bio: opcional(valores.bio),
    instagram: opcional(valores.instagram),
    whatsApp: opcional(valores.whatsApp),
    sobre: opcional(valores.sobre),
    ubicacion: opcional(valores.ubicacion),
    horarios: opcional(valores.horarios),
  }
}
