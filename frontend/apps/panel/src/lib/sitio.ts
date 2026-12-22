/**
 * La dirección del sitio público, sin la barra del final. Sale de VITE_URL_SITIO, que se fija al compilar, y queda vacía
 * si no se configuró, como en pnpm dev sin .env.local.
 */
export function baseDelSitio() {
  return ((import.meta.env.VITE_URL_SITIO as string | undefined) ?? '').replace(/\/$/, '')
}
