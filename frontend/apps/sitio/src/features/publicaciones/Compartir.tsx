import { Share2 } from 'lucide-react'
import { useState } from 'react'
import { Button } from '@/components/ui/button'

/** El menú de compartir del celular; donde no está, copia el link. */
export function Compartir({ titulo, className }: { titulo: string; className?: string }) {
  const [aviso, setAviso] = useState<string>()

  async function compartir() {
    const url = window.location.href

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
