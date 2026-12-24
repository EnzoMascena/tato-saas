import { TamanioFoto, type EnlacePagina } from '@tato/api-client'
import { ChevronRight } from 'lucide-react'
import { Link } from 'react-router'
import { urlFoto } from '@/lib/fotos'

/** Links a otras páginas, con su foto y su nombre: en «Sobre» y en el crédito de un trabajo. Sin páginas, nada. */
export function Tarjetas({ titulo, paginas }: { titulo: string; paginas: EnlacePagina[] }) {
  if (paginas.length === 0) return null

  return (
    <section className="flex flex-col gap-2 sm:gap-3">
      <h2 className="text-sm font-semibold">{titulo}</h2>
      <ul className="flex flex-col gap-2 sm:flex-row sm:flex-wrap sm:gap-4">
        {paginas.map((pagina) => (
          <li key={pagina.direccion} className="min-w-0 sm:flex-[1_1_280px]">
            <Link to={`/${pagina.direccion}`} className="flex items-center gap-3 rounded-xl border p-3">
              <span className="size-12 shrink-0 overflow-hidden rounded-full bg-muted sm:size-14">
                {pagina.foto && (
                  <img src={urlFoto(pagina.foto.id, TamanioFoto.Miniatura)} alt="" className="size-full object-cover" />
                )}
              </span>
              <span className="min-w-0 flex-1 font-semibold break-words">{pagina.nombre}</span>
              <ChevronRight aria-hidden className="size-5" />
            </Link>
          </li>
        ))}
      </ul>
    </section>
  )
}
