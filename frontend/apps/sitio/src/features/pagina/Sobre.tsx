import { TamanioFoto } from '@tato/api-client'
import { Tarjetas } from '@/components/Tarjetas'
import { TextoConFormato } from '@/components/TextoConFormato'
import { urlFoto } from '@/lib/fotos'
import { Mapa } from './Mapa'
import { usePagina } from './usePagina'

/**
 * «Sobre mí» o «Sobre nosotros» (doc 07, 7.4): el texto, la foto, la ubicación con su mapa y los horarios (D-73). La del
 * estudio suma sus artistas; la de un artista, los estudios donde trabaja. Son los que tienen su página visible (D-82).
 */
export function Sobre() {
  const { nombre, sobre, fotoSobre, ubicacion, horarios, mapa, estudios, artistas } = usePagina()
  const vacio = !sobre && !fotoSobre && !ubicacion && !horarios && !mapa && estudios.length + artistas.length === 0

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

      <Tarjetas titulo="Trabaja en" paginas={estudios} />
      <Tarjetas titulo="Artistas" paginas={artistas} />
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
