import { TamanioFoto, type EnlacePagina } from '@tato/api-client'
import { ChevronRight } from 'lucide-react'
import { Link } from 'react-router'
import { TextoConFormato } from '@/components/TextoConFormato'
import { urlFoto } from '@/lib/fotos'
import { Mapa } from './Mapa'
import { usePagina } from './usePagina'

/**
 * «Sobre mí» o «Sobre nosotros» (doc 07, 7.4): el texto, la foto, la ubicación con su mapa y los horarios (D-73). La del
 * estudio suma sus artistas; la de un artista que trabaja en un estudio, el link a la página del estudio.
 */
export function Sobre() {
  const { nombre, sobre, fotoSobre, ubicacion, horarios, mapa, estudio, artistas } = usePagina()
  const vacio = !sobre && !fotoSobre && !ubicacion && !horarios && !mapa && !estudio && artistas.length === 0

  if (vacio) return <p className="py-16 text-center text-muted-foreground">Todavía no hay nada para contar.</p>

  return (
    <div className="flex flex-col gap-4 p-4 sm:gap-10 sm:px-0 sm:py-8">
      <div className="flex flex-col gap-4 sm:flex-row sm:items-start sm:gap-10">
        {fotoSobre && (
          <img
            src={urlFoto(fotoSobre.id, TamanioFoto.Galeria)}
            alt={`Foto de ${nombre}`}
            className="aspect-4/5 w-full min-w-0 bg-muted object-cover sm:max-w-[420px] sm:flex-1"
          />
        )}

        <div className="flex min-w-0 flex-col gap-4 sm:max-w-[460px] sm:flex-1 sm:gap-6">
          {sobre && (
            <p className="break-words whitespace-pre-line">
              <TextoConFormato texto={sobre} />
            </p>
          )}
          <Dato titulo="Ubicación" texto={ubicacion} />
          {mapa && <Mapa mapa={mapa} nombre={nombre} />}
          <Dato titulo="Horarios" texto={horarios} conFormato />
        </div>
      </div>

      {estudio && <Tarjetas titulo="Estudio" paginas={[estudio]} />}
      {artistas.length > 0 && <Tarjetas titulo="Artistas" paginas={artistas} />}
    </div>
  )
}

/** La ubicación no lleva formato; los horarios, sí (D-72). */
function Dato({ titulo, texto, conFormato = false }: { titulo: string; texto: string | null; conFormato?: boolean }) {
  if (!texto) return null

  return (
    <div className="flex flex-col gap-1">
      <h2 className="text-sm font-semibold">{titulo}</h2>
      <p className="break-words whitespace-pre-line">{conFormato ? <TextoConFormato texto={texto} /> : texto}</p>
    </div>
  )
}

function Tarjetas({ titulo, paginas }: { titulo: string; paginas: EnlacePagina[] }) {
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
