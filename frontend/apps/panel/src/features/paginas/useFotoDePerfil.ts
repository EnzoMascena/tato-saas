import { useQuery } from '@tanstack/react-query'
import { listarPaginas } from '@tato/api-client'
import { useSesion } from '@/features/sesion/sesion'

/**
 * Su propia clave, y no la de «Mi página»: si la barra usara esa consulta, la mantendría viva y «Mi página» dejaría de
 * pedir la versión fresca al entrar (usePaginas). Cambiar la foto la invalida (FotosPagina).
 */
export const claveFotoDePerfil = ['foto-de-perfil']

/**
 * La foto o logo para la barra: la de su página si es artista; si no, la del estudio, si es Dueño (D-51). Quien no
 * gestiona ninguna página no la pide.
 */
export function useFotoDePerfil() {
  const { data: usuario } = useSesion()
  const tatuadorId = usuario?.tatuadorId
  const esDuenio = usuario?.roles.includes('Duenio') ?? false

  const { data } = useQuery({
    queryKey: claveFotoDePerfil,
    queryFn: ({ signal }) => listarPaginas({ signal }),
    enabled: Boolean(tatuadorId) || esDuenio,
    select: (paginas) =>
      paginas.find((p) => (tatuadorId ? p.tatuadorId === tatuadorId : p.esDelEstudio))?.foto ?? null,
  })

  return data ?? null
}
