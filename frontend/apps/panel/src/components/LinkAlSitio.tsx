import type { ReactNode } from 'react'
import { baseDelSitio } from '@/lib/sitio'

/**
 * Abre una ruta del sitio público en otra pestaña, así el panel queda como estaba. Al tocarlo, la abre con ?de=panel, y
 * el sitio no cuenta las visitas de ese navegador durante una hora (D-80). El href va sin la marca: si alguien lo copia
 * manteniéndolo apretado y lo comparte, esas visitas cuentan. Sin la dirección del sitio, no se muestra.
 */
export function LinkAlSitio({ ruta, className, children }: { ruta: string; className?: string; children: ReactNode }) {
  const base = baseDelSitio()

  if (!base) return null

  return (
    <a
      href={base + ruta}
      target="_blank"
      rel="noopener"
      className={className}
      onClick={(evento) => {
        evento.preventDefault()
        window.open(`${base}${ruta}?de=panel`, '_blank', 'noopener')
      }}
    >
      {children} <span className="sr-only">(se abre en otra pestaña)</span>
    </a>
  )
}
