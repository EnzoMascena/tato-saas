import { Share2 } from 'lucide-react'
import { useState } from 'react'
import { Button } from '@/components/ui/button'

/** El menú de compartir del celular; donde no está, copia el link. */
export function Compartir({ titulo, className }: { titulo: string; className?: string }) {
  const [aviso, setAviso] = useState<string>()

  async function compartir() {
    // Sin lo que sigue al «?»: la marca de cómo llegó esta persona (?de=ig) contaría mal a quien reciba el link (D-77).
    const url = window.location.origin + window.location.pathname

    try {
      if (navigator.share) await navigator.share({ title: titulo, url })
      else {
        await navigator.clipboard.writeText(url)
        setAviso('Link copiado')
      }
    } catch (error) {
      // Cerrar el menú de compartir sin elegir nada no es una falla.
      if (!(error instanceof DOMException && error.name === 'AbortError')) setAviso('No se pudo compartir')
    }
  }

  return (
    <div className={className}>
      <Button variant="outline" className="gap-2 px-4" onClick={() => void compartir()}>
        <Share2 />
        Compartir
      </Button>
      <span role="status" className="ml-2 text-sm text-muted-foreground">
        {aviso}
      </span>
    </div>
  )
}
