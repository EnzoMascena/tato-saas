import { Button } from '@/components/ui/button'
import { envolver, type Marca } from '@/lib/formato'

/**
 * Los botones Negrita y Cursiva de un texto largo, como en WhatsApp (D-72). Cambian el texto con alCambiar, como si se
 * hubiera escrito, y vuelven al campo con el texto elegido para seguir escribiendo.
 */
export function BotonesFormato({
  idCampo,
  etiqueta,
  alCambiar,
}: {
  idCampo: string
  etiqueta: string
  alCambiar: (texto: string) => void
}) {
  function aplicar(marca: Marca) {
    const campo = document.getElementById(idCampo)
    if (!(campo instanceof HTMLTextAreaElement)) return

    const cambio = envolver(campo.value, campo.selectionStart, campo.selectionEnd, marca)
    alCambiar(cambio.texto)
    campo.focus()
    campo.setSelectionRange(cambio.inicio, cambio.fin)
  }

  return (
    <div role="group" aria-label={`Formato de ${etiqueta}`} className="flex gap-2">
      <Button type="button" variant="outline" aria-controls={idCampo} className="font-bold" onClick={() => aplicar('*')}>
        Negrita
      </Button>
      <Button type="button" variant="outline" aria-controls={idCampo} className="italic" onClick={() => aplicar('_')}>
        Cursiva
      </Button>
    </div>
  )
}
