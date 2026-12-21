import type { MapaDelSitio } from '@tato/api-client'
import { buttonVariants } from '@/components/ui/button'
import { cn } from '@/lib/utils'

/**
 * El mapa chico del lugar, con el botón para abrir el link en Google Maps (D-73). Es el mapa de Google para incrustar,
 * sin clave. Trae contenido de Google a la página (lo permite la CSP del sitio), así que se carga recién cuando se ve,
 * y en un iframe que no puede cambiar la página del sitio.
 */
export function Mapa({ mapa, nombre }: { mapa: MapaDelSitio; nombre: string }) {
  const { link, latitud, longitud, zoom } = mapa

  return (
    <div className="flex flex-col gap-2">
      <iframe
        title={`Mapa de ${nombre}`}
        src={`https://maps.google.com/maps?q=${latitud},${longitud}&z=${zoom}&output=embed`}
        loading="lazy"
        sandbox="allow-scripts allow-same-origin allow-popups allow-popups-to-escape-sandbox"
        className="aspect-video w-full rounded-lg border-0 bg-muted"
      />
      <a href={link} target="_blank" rel="noopener noreferrer" className={cn(buttonVariants({ variant: 'outline' }))}>
        Abrir en Google Maps
      </a>
    </div>
  )
}
