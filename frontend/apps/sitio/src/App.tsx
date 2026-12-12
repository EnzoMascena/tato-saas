import type { RouteObject } from 'react-router'
import { NoExiste } from './components/NoExiste'
import { MarcoDePagina } from './features/pagina/MarcoDePagina'

export const rutas: RouteObject[] = [
  { path: '/:direccion', element: <MarcoDePagina />, children: [{ index: true, element: null }] },
  { path: '*', element: <NoExiste /> },
]
