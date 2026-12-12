import { useQuery, useQueryClient } from '@tanstack/react-query'
import { getListarPaginasQueryKey, listarPaginas, type PaginaDetalle } from '@tato/api-client'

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

/**
 * Lee y cambia una página guardada en la caché. Cada cambio que acepta la API devuelve la versión nueva: se guarda acá,
 * y el siguiente pedido la usa para seguir editando sin recargar.
 */
export function useCacheDePagina(id: string) {
  const cliente = useQueryClient()
  const clave = getListarPaginasQueryKey()

  return {
    actual: () => cliente.getQueryData<PaginaDetalle[]>(clave)!.find((pagina) => pagina.id === id)!,
    parchear: (cambios: (pagina: PaginaDetalle) => Partial<PaginaDetalle>) =>
      cliente.setQueryData<PaginaDetalle[]>(clave, (paginas) =>
        paginas?.map((pagina) => (pagina.id === id ? { ...pagina, ...cambios(pagina) } : pagina)),
      ),
  }
}

export type CacheDePagina = ReturnType<typeof useCacheDePagina>
