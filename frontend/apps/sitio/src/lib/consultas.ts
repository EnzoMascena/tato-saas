import { QueryClient } from '@tanstack/react-query'
import { ErrorApi } from '@tato/api-client'

/** Un 404 es una respuesta, no una falla: reintentarlo solo demora el «no existe». */
export function crearClienteQuery() {
  return new QueryClient({
    defaultOptions: {
      queries: {
        retry: (intentos, error) => !(error instanceof ErrorApi && error.status === 404) && intentos < 2,
      },
    },
  })
}
