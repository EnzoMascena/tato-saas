import { Button } from '@/components/ui/button'

export function NoSePudoCargar({ reintentar }: { reintentar: () => void }) {
  return (
    <div role="alert" className="flex flex-col items-center gap-3 px-6 py-16 text-center">
      <p>No pudimos cargar esto. Revisá tu conexión.</p>
      <Button variant="outline" onClick={reintentar}>
        Reintentar
      </Button>
    </div>
  )
}
