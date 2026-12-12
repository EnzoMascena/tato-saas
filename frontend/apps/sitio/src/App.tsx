import type { RouteObject } from 'react-router'
import { NoExiste } from './components/NoExiste'
import { MarcoDePagina } from './features/pagina/MarcoDePagina'
import { Trabajos } from './features/publicaciones/Trabajos'

export const rutas: RouteObject[] = [
  { path: '/:direccion', element: <MarcoDePagina />, children: [{ index: true, element: <Trabajos /> }] },
  { path: '*', element: <NoExiste /> },
]
