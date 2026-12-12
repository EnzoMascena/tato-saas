import { useInfiniteQuery } from '@tanstack/react-query'
import { listarPublicacionesDelSitio, type TipoPublicacion } from '@tato/api-client'

/** Las publicaciones de un tipo, de a tandas para el «Ver más». El tamaño de la tanda es el de la API. */
export function usePublicaciones(direccion: string, tipo: TipoPublicacion) {
  const consulta = useInfiniteQuery({
    queryKey: ['publicaciones', direccion, tipo],
    queryFn: ({ pageParam, signal }) => listarPublicacionesDelSitio(direccion, { tipo, pagina: pageParam }, { signal }),
    initialPageParam: 1,
    getNextPageParam: (ultima) =>
      ultima.numeroPagina * ultima.tamanioPagina < ultima.total ? ultima.numeroPagina + 1 : undefined,
  })

  return { ...consulta, publicaciones: consulta.data?.pages.flatMap((p) => p.items) }
}
