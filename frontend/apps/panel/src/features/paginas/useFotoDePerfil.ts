import { useQuery } from '@tanstack/react-query'
import { listarPaginas } from '@tato/api-client'
import { useSesion } from '@/features/sesion/sesion'

/**
 * Su propia clave, y no la de «Mi página»: si la barra usara esa consulta, la mantendría viva y «Mi página» dejaría de
 * pedir la versión fresca al entrar (usePaginas). Cambiar la foto la invalida (FotosPagina).
 */
export const claveFotoDePerfil = ['foto-de-perfil']

/**
 * La foto o logo de su página, para la barra. Un Administrativo no gestiona la página del estudio, y no la pide (D-51).
 */
export function useFotoDePerfil() {
  const { data: usuario } = useSesion()
  const esDuenio = usuario?.roles.includes('Duenio') ?? false

  const { data } = useQuery({
    queryKey: claveFotoDePerfil,
    queryFn: ({ signal }) => listarPaginas({ signal }),
    enabled: esDuenio,
    select: (paginas) => paginas[0]?.foto ?? null,
  })

  return data ?? null
}
