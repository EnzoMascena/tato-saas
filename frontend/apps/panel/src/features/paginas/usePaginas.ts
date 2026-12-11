import { useQuery } from '@tanstack/react-query'
import { getListarPaginasQueryKey, listarPaginas } from '@tato/api-client'

/**
 * Las páginas que gestiona la persona (D-51): la suya de artista y, si es Dueño, la del estudio, cada una con su versión.
 * Como el detalle de una publicación, no se vuelven a pedir solas: la versión tiene que seguir siendo la que se abrió,
 * así un 409 avisa en lugar de pisar el cambio de otro. Al salir de la pantalla se descartan (gcTime).
 */
export function usePaginas(habilitada: boolean) {
  return useQuery({
    queryKey: getListarPaginasQueryKey(),
    queryFn: ({ signal }) => listarPaginas({ signal }),
    enabled: habilitada,
    staleTime: Infinity,
    gcTime: 0,
    refetchOnWindowFocus: false,
  })
}
