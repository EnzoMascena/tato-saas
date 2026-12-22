import { Navigate, Outlet, useLocation } from 'react-router'
import { useSesion } from './sesion'
import { SinConexion } from './SinConexion'

/**
 * Las rutas que exigen sesión: sin sesión, al inicio de sesión, que después vuelve a la ruta pedida. Así, el link de
 * una invitación abierto sin sesión termina en la invitación (D-78).
 */
export function RutaProtegida() {
  const sesion = useSesion()
  const ruta = useLocation()

  if (sesion.isPending) return <p className="p-4">Cargando…</p>

  if (sesion.isError) return <SinConexion reintentar={() => void sesion.refetch()} />

  return sesion.data ? <Outlet /> : <Navigate to="/ingresar" replace state={{ volverA: ruta.pathname + ruta.search }} />
}
