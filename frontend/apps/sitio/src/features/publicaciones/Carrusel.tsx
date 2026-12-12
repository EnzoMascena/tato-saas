import { TamanioFoto, type FotoConMedidas } from '@tato/api-client'
import { ChevronLeft, ChevronRight } from 'lucide-react'
import { useRef, useState } from 'react'
import { Button } from '@/components/ui/button'
import { urlFoto } from '@/lib/fotos'

const flecha = 'absolute top-1/2 hidden -translate-y-1/2 rounded-full bg-background sm:inline-flex'

/**
 * Las fotos, una al lado de la otra con scroll-snap: en el celular se deslizan; en la computadora, donde no se desliza,
 * se pasan con las flechas.
 */
export function Carrusel({ fotos, titulo }: { fotos: FotoConMedidas[]; titulo: string }) {
  const tira = useRef<HTMLDivElement>(null)
  const [actual, setActual] = useState(0)
  const varias = fotos.length > 1

  const irA = (indice: number) => {
    setActual(indice)
    tira.current?.scrollTo?.({ left: indice * tira.current.clientWidth, behavior: 'smooth' })
  }

  return (
    <div className="flex flex-col gap-3">
      <div className="relative">
        <div
          ref={tira}
          onScroll={(e) => setActual(Math.round(e.currentTarget.scrollLeft / e.currentTarget.clientWidth) || 0)}
          className="flex aspect-4/5 snap-x snap-mandatory overflow-x-auto bg-muted [scrollbar-width:none]"
        >
          {fotos.map((foto, i) => (
            <img
              key={foto.id}
              src={urlFoto(foto.id, TamanioFoto.Detalle)}
              alt={varias ? `${titulo}, foto ${i + 1} de ${fotos.length}` : titulo}
              loading={i === 0 ? 'eager' : 'lazy'}
              className="size-full shrink-0 snap-center object-contain"
            />
          ))}
        </div>

        {varias && (
          <>
            <span className="absolute top-3 right-3 rounded-full bg-background px-2.5 py-1 text-xs font-semibold">
              {actual + 1}/{fotos.length}
            </span>
            {actual > 0 && (
              <Button variant="outline" aria-label="Foto anterior" className={`${flecha} left-3`} onClick={() => irA(actual - 1)}>
                <ChevronLeft />
              </Button>
            )}
            {actual < fotos.length - 1 && (
              <Button variant="outline" aria-label="Foto siguiente" className={`${flecha} right-3`} onClick={() => irA(actual + 1)}>
                <ChevronRight />
              </Button>
            )}
          </>
        )}
      </div>

      {varias && (
        <div aria-hidden className="flex justify-center gap-1.5 sm:hidden">
          {fotos.map((foto, i) => (
            <span key={foto.id} className={`size-2 rounded-full ${i === actual ? 'bg-foreground' : 'bg-border'}`} />
          ))}
        </div>
      )}
    </div>
  )
}
