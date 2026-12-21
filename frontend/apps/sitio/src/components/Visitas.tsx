import { Eye } from 'lucide-react'
import { cn } from '@/lib/utils'

// «1,2 mil», como en Instagram: el español de Argentina lo abrevia «1,2 K».
const corto = new Intl.NumberFormat('es', { notation: 'compact', maximumFractionDigits: 1 })
const entero = new Intl.NumberFormat('es-AR')

/** El ojito con cuántas veces se vio una publicación (D-74). Aparece desde la primera visita (D-77). */
export function Visitas({ cantidad, className }: { cantidad: number; className?: string }) {
  if (cantidad === 0) return null

  return (
    <span className={cn('inline-flex items-center gap-1', className)}>
      <Eye aria-hidden className="size-3.5" />
      <span aria-hidden>{corto.format(cantidad)}</span>
      <span className="sr-only">
        {entero.format(cantidad)} {cantidad === 1 ? 'visita' : 'visitas'}
      </span>
    </span>
  )
}
