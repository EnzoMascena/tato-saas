import { TamanioFoto, TipoPublicacion } from '@tato/api-client'
import { Pin } from 'lucide-react'
import { Link } from 'react-router'
import { Visitas } from '@/components/Visitas'
import { fecha } from '@/lib/fechas'
import { urlFoto } from '@/lib/fotos'
import { Listado } from './Listado'

/** La lista de entradas: portada, título, fecha y el comienzo del texto (doc 07, 7.2). */
export function Blog() {
  return (
    <Listado tipo={TipoPublicacion.Blog} vacio="Todavía no hay entradas en el blog.">
      {(entradas) => (
        <ul>
          {entradas.map((entrada) => (
            <li key={entrada.id} className="border-b">
              <Link to={`../publicaciones/${entrada.id}`} relative="path" className="flex gap-3 px-4 py-3.5 sm:gap-6 sm:px-0 sm:py-5">
                <img
                  src={urlFoto(entrada.portada.id, TamanioFoto.Miniatura)}
                  alt=""
                  loading="lazy"
                  className="h-[110px] w-22 shrink-0 bg-muted object-cover sm:h-[180px] sm:w-36"
                />
                <div className="flex max-w-[600px] min-w-0 flex-col gap-1.5 sm:gap-2">
                  {entrada.destacada && (
                    <span className="inline-flex items-center gap-1 text-xs font-semibold text-muted-foreground">
                      <Pin aria-hidden className="size-3.5" />
                      Fijada
                    </span>
                  )}
                  <h2 className="font-semibold break-words sm:text-xl">{entrada.titulo}</h2>
                  <p className="flex items-center gap-3 text-sm text-muted-foreground">
                    <span>{fecha(entrada.publicadaEn)}</span>
                    <Visitas cantidad={entrada.visitas} />
                  </p>
                  {entrada.extracto && <p className="text-sm break-words">{entrada.extracto}</p>}
                </div>
              </Link>
            </li>
          ))}
        </ul>
      )}
    </Listado>
  )
}
