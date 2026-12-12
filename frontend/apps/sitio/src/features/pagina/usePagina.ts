import type { PaginaDelSitio } from '@tato/api-client'
import { useOutletContext } from 'react-router'

/** La página que ya cargó el marco, para la pestaña abierta. */
export const usePagina = () => useOutletContext<PaginaDelSitio>()
