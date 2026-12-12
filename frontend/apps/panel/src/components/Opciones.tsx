import { Button } from '@/components/ui/button'

/**
 * Un grupo de botones para elegir una opción, como un filtro. Botones y no una lista desplegable: se tocan con el
 * pulgar y se ve cuál está elegida. En el celular ocupan todo el ancho, en partes iguales.
 */
export function Opciones({
  nombre,
  opciones,
  elegida,
  alElegir,
}: {
  nombre: string
  opciones: { valor?: string; nombre: string }[]
  elegida?: string
  alElegir: (valor?: string) => void
}) {
  return (
    <div role="group" aria-label={nombre} className="grid auto-cols-fr grid-flow-col gap-2 md:flex md:flex-wrap">
      {opciones.map((opcion) => (
        <Button
          key={opcion.nombre}
          type="button"
          size="sm"
          className="min-w-0 px-1 md:px-2.5"
          variant={opcion.valor === elegida ? 'default' : 'outline'}
          aria-pressed={opcion.valor === elegida}
          onClick={() => alElegir(opcion.valor)}
        >
          {opcion.nombre}
        </Button>
      ))}
    </div>
  )
}
