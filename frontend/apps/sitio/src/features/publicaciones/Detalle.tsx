import { ErrorApi, TipoPublicacion, useObtenerPublicacionDelSitio } from '@tato/api-client'
import { ChevronLeft } from 'lucide-react'
import { useEffect } from 'react'
import { useLocation, useNavigate, useParams } from 'react-router'
import { NoExiste } from '@/components/NoExiste'
import { NoSePudoCargar } from '@/components/NoSePudoCargar'
import { Tarjetas } from '@/components/Tarjetas'
import { TextoConFormato } from '@/components/TextoConFormato'
import { Visitas } from '@/components/Visitas'
import { Button } from '@/components/ui/button'
import { fecha } from '@/lib/fechas'
import { useVisita } from '@/lib/visitas'
import { Carrusel } from './Carrusel'
import { Compartir } from './Compartir'

/** El detalle de un trabajo o de una entrada del blog (doc 07, 7.3). En la computadora, en dos columnas. */
export function Detalle() {
  const { direccion, id } = useParams()
  const { data: publicacion, error, refetch } = useObtenerPublicacionDelSitio(direccion!, id!)
  const navegar = useNavigate()
  const { key } = useLocation()
  useVisita(direccion!, id!, publicacion !== undefined)

  useEffect(() => {
    if (publicacion) document.title = publicacion.titulo
  }, [publicacion])

  if (error instanceof ErrorApi && error.status === 404) return <NoExiste />
  if (error && !publicacion) return <NoSePudoCargar reintentar={() => void refetch()} />
  if (!publicacion) return <p className="py-16 text-center text-muted-foreground">Cargando…</p>

  // Volver lleva a donde estaba la persona. Si entró directo por el link («default»), a la pestaña de la página.
  const volver = () =>
    key === 'default'
      ? navegar(publicacion.tipo === TipoPublicacion.Blog ? `/${direccion}/blog` : `/${direccion}`)
      : navegar(-1)

  return (
    <main className="mx-auto max-w-[960px] sm:px-6 sm:pb-12">
      <div className="flex items-center justify-between border-b px-2 py-1.5 sm:border-0 sm:px-0 sm:py-6">
        <Button variant="ghost" className="gap-1 px-2 font-semibold sm:pl-0" onClick={() => void volver()}>
          <ChevronLeft />
          Volver
        </Button>
        <Compartir titulo={publicacion.titulo} className="sm:hidden" />
      </div>

      <article className="flex flex-col gap-4 pb-6 sm:flex-row sm:items-start sm:gap-10 sm:pb-0">
        <div className="min-w-0 sm:max-w-[540px] sm:flex-1">
          <Carrusel fotos={publicacion.fotos} titulo={publicacion.titulo} />
        </div>

        <div className="flex min-w-0 flex-col gap-2 px-4 sm:flex-1 sm:px-0">
          <h1 className="text-xl font-bold break-words sm:text-[26px]">{publicacion.titulo}</h1>
          <p className="flex items-center gap-3 text-sm text-muted-foreground">
            <span>{fecha(publicacion.publicadaEn)}</span>
            <Visitas cantidad={publicacion.visitas} />
          </p>
          {publicacion.descripcion && (
            <p className="break-words whitespace-pre-line">
              <TextoConFormato texto={publicacion.descripcion} />
            </p>
          )}
          <div className="pt-2 empty:hidden">
            <Tarjetas titulo="Hecho por" paginas={publicacion.tatuadores} />
          </div>
          <Compartir titulo={publicacion.titulo} className="hidden pt-2 sm:block" />
        </div>
      </article>
    </main>
  )
}
