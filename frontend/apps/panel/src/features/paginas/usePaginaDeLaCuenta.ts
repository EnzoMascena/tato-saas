import { useQuery } from '@tanstack/react-query'
import { listarPaginas } from '@tato/api-client'
import { useSesion } from '@/features/sesion/sesion'

/**
 * Su propia clave, y no la de «Mi página»: si la barra usara esa consulta, la mantendría viva y «Mi página» dejaría de
 * pedir la versión fresca al entrar (usePaginas). La invalida lo que cambia la barra o los links al sitio: la foto
 * (FotosPagina), mostrarla u ocultarla (EdicionPagina) y la dirección (DireccionPagina).
 */
export const clavePaginaDeLaCuenta = ['pagina-de-la-cuenta']

/**
 * La página de la cuenta, para usarla fuera de «Mi página»: la foto de la barra y los links al sitio (D-80). Null si
 * todavía no existe. Un Administrativo no gestiona la página del estudio, y no la pide (D-51).
 */
export function usePaginaDeLaCuenta() {
  const { data: usuario } = useSesion()
  const esDuenio = usuario?.roles.includes('Duenio') ?? false

  const { data } = useQuery({
    queryKey: clavePaginaDeLaCuenta,
    queryFn: ({ signal }) => listarPaginas({ signal }),
    enabled: esDuenio,
    select: (paginas) => paginas[0] ?? null,
  })

  return data ?? null
}
