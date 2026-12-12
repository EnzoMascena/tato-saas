import type { RouteObject } from 'react-router'
import { NoExiste } from './components/NoExiste'

export const rutas: RouteObject[] = [{ path: '*', element: <NoExiste /> }]
