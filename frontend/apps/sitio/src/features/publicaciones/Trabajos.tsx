import { TamanioFoto, TipoPublicacion } from '@tato/api-client'
import { Pin } from 'lucide-react'
import { Link } from 'react-router'
import { urlFoto } from '@/lib/fotos'
import { Listado } from './Listado'

/** La grilla de tres columnas, en 4:5 para no recortar las fotos. Cada una abre su detalle. */
export function Trabajos() {
  return (
    <Listado tipo={TipoPublicacion.Trabajo} vacio="Todavía no hay trabajos publicados.">
      {(trabajos) => (
        <ul className="grid grid-cols-3 gap-0.5 pt-0.5 sm:gap-2 sm:pt-2">
          {trabajos.map((trabajo) => (
            <li key={trabajo.id}>
              <Link to={`publicaciones/${trabajo.id}`} className="relative block aspect-4/5 bg-muted">
                <img
                  src={urlFoto(trabajo.portada.id, TamanioFoto.Miniatura)}
                  alt={trabajo.titulo}
                  loading="lazy"
                  className="size-full object-cover"
                />
                {trabajo.destacada && (
                  <span
                    role="img"
                    aria-label="Fijado"
                    className="absolute top-2 right-2 flex size-7 items-center justify-center rounded-full bg-background"
                  >
                    <Pin className="size-4" />
                  </span>
                )}
              </Link>
            </li>
          ))}
        </ul>
      )}
    </Listado>
  )
}
