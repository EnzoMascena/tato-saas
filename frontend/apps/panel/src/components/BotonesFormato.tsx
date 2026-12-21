import type { Marca } from '@tato/formato'
import { useRef } from 'react'
import { Button } from '@/components/ui/button'
import { marcar } from '@/lib/formato'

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
  // Las marcas puestas para escribir en el medio, mientras siguen vacías: el texto de antes, el de ahora y dónde empiezan.
  const vacias = useRef<{ antes: string; ahora: string; desde: number } | undefined>(undefined)

  function aplicar(marca: Marca) {
    const campo = document.getElementById(idCampo)
    if (!(campo instanceof HTMLTextAreaElement)) return

    let { value: texto, selectionStart: inicio, selectionEnd: fin } = campo
    const puestas = vacias.current?.ahora === texto ? vacias.current : undefined
    const largo = puestas ? puestas.ahora.length - puestas.antes.length : 0
    const adentro = puestas !== undefined && inicio === fin && inicio > puestas.desde && inicio < puestas.desde + largo

    // Tocó el botón sin elegir nada, y después eligió el texto: las marcas vacías de la primera vez se van.
    if (puestas && !adentro) {
      const mover = (lugar: number) => (lugar <= puestas.desde ? lugar : Math.max(puestas.desde, lugar - largo))
      texto = puestas.antes
      inicio = mover(inicio)
      fin = mover(fin)
    }

    const cambio = marcar(texto, inicio, fin, marca)
    alCambiar(cambio.texto)
    campo.focus()
    campo.setSelectionRange(cambio.inicio, cambio.fin)

    if (puestas && adentro) vacias.current = { ...puestas, ahora: cambio.texto }
    else vacias.current = cambio.vacias ? { antes: texto, ahora: cambio.texto, desde: cambio.inicio - 1 } : undefined

    if (!vacias.current) return

    // Si no se escribió nada adentro, se van al salir del campo o al guardar: así no quedan sueltas en el sitio.
    const sacarVacias = () => {
      if (vacias.current?.ahora === campo.value) alCambiar(vacias.current.antes)
      vacias.current = undefined
    }
    campo.addEventListener('blur', sacarVacias, { once: true })
    campo.form?.addEventListener('submit', sacarVacias, { once: true, capture: true })
  }

  return (
    // Sin sacarle el foco al campo: si no, tocar los dos botones seguidos contaría como salir.
    <div
      role="group"
      aria-label={`Formato de ${etiqueta}`}
      className="flex gap-2"
      onMouseDown={(evento) => evento.preventDefault()}
    >
      <Button type="button" variant="outline" aria-controls={idCampo} className="font-bold" onClick={() => aplicar('*')}>
        Negrita
      </Button>
      <Button type="button" variant="outline" aria-controls={idCampo} className="italic" onClick={() => aplicar('_')}>
        Cursiva
      </Button>
    </div>
  )
}
