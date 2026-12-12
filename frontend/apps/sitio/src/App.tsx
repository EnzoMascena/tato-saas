import type { RouteObject } from 'react-router'
import { NoExiste } from './components/NoExiste'
import { MarcoDePagina } from './features/pagina/MarcoDePagina'
import { Sobre } from './features/pagina/Sobre'
import { Blog } from './features/publicaciones/Blog'
import { Detalle } from './features/publicaciones/Detalle'
import { Trabajos } from './features/publicaciones/Trabajos'

export const rutas: RouteObject[] = [
  {
    path: '/:direccion',
    element: <MarcoDePagina />,
    children: [
      { index: true, element: <Trabajos /> },
      { path: 'blog', element: <Blog /> },
      { path: 'sobre', element: <Sobre /> },
    ],
  },
  { path: '/:direccion/publicaciones/:id', element: <Detalle /> },
  { path: '*', element: <NoExiste /> },
]
