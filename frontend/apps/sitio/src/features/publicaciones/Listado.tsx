import type { PublicacionDelSitio, TipoPublicacion } from '@tato/api-client'
import type { ReactNode } from 'react'
import { NoSePudoCargar } from '@/components/NoSePudoCargar'
import { Button } from '@/components/ui/button'
import { usePagina } from '@/features/pagina/usePagina'
import { usePublicaciones } from './usePublicaciones'

/** Lo común a Trabajos y Blog: cargando, sin publicaciones, error y «Ver más» (doc 07, 7.2). */
export function Listado({
  tipo,
  vacio,
  children,
}: {
  tipo: TipoPublicacion
  vacio: string
  children: (publicaciones: PublicacionDelSitio[]) => ReactNode
}) {
  const { direccion } = usePagina()
  const { publicaciones, isError, refetch, hasNextPage, fetchNextPage, isFetchingNextPage } = usePublicaciones(
    direccion,
    tipo,
  )

  if (!publicaciones)
    return isError ? (
      <NoSePudoCargar reintentar={() => void refetch()} />
    ) : (
      <p className="py-16 text-center text-muted-foreground">Cargando…</p>
    )

  if (publicaciones.length === 0) return <p className="py-16 text-center text-muted-foreground">{vacio}</p>

  return (
    <>
      {children(publicaciones)}

      {hasNextPage && (
        <div className="flex justify-center py-8">
          <Button variant="outline" className="min-w-56" disabled={isFetchingNextPage} onClick={() => void fetchNextPage()}>
            {isFetchingNextPage ? 'Cargando…' : 'Ver más'}
          </Button>
        </div>
      )}
    </>
  )
}
