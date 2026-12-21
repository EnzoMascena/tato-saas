import { TamanioFoto, type PaginaDelSitio } from '@tato/api-client'
import { TextoConFormato } from '@/components/TextoConFormato'
import { buttonVariants } from '@/components/ui/button'
import { urlFoto } from '@/lib/fotos'
import { cn } from '@/lib/utils'

const boton = 'min-w-40 rounded-lg px-6 font-semibold'

/** Como un perfil de Instagram (doc 07, 7.1): foto o logo, nombre, bio y los links de contacto (D-53). */
export function Encabezado({ pagina }: { pagina: PaginaDelSitio }) {
  const { nombre, bio, foto, instagram, whatsApp } = pagina

  return (
    <header className="grid grid-cols-[auto_1fr] items-center gap-x-4 gap-y-3.5 px-4 pt-6 pb-4 sm:gap-x-12 sm:px-0 sm:pt-12 sm:pb-8">
      <div className="size-22 overflow-hidden rounded-full border bg-muted sm:row-span-3 sm:size-40">
        {foto && <img src={urlFoto(foto.id, TamanioFoto.Miniatura)} alt={nombre} className="size-full object-cover" />}
      </div>

      <div className="min-w-0">
        <h1 className="text-[22px] font-bold break-words sm:text-3xl">{nombre}</h1>
        {instagram && <p className="text-sm text-muted-foreground sm:text-base">@{instagram}</p>}
      </div>

      {bio && (
        <p className="col-span-2 max-w-xl whitespace-pre-line sm:col-span-1">
          <TextoConFormato texto={bio} />
        </p>
      )}

      {(instagram || whatsApp) && (
        <div className="col-span-2 flex gap-2 sm:col-span-1 sm:gap-3">
          {instagram && (
            <a
              href={`https://www.instagram.com/${instagram}/`}
              className={cn(buttonVariants({ variant: 'outline' }), boton, 'flex-1 sm:flex-none')}
            >
              Instagram
            </a>
          )}
          {whatsApp && (
            <a
              href={`https://wa.me/${whatsApp.replace(/\D/g, '')}`}
              className={cn(buttonVariants(), boton, 'flex-1 sm:flex-none')}
            >
              WhatsApp
            </a>
          )}
        </div>
      )}
    </header>
  )
}
