import { useInfiniteQuery } from '@tanstack/react-query'
import {
  EstadoPublicacion,
  getListarPublicacionesQueryKey,
  listarPublicaciones,
  TipoPublicacion,
  type PublicacionResumen,
} from '@tato/api-client'
import { Eye, Pin } from 'lucide-react'
import { Link, useSearchParams } from 'react-router'
import { Button, buttonVariants } from '@/components/ui/button'
import { useSesion } from '@/features/sesion/sesion'
import { elegido } from '@/lib/elegido'
import { cn } from '@/lib/utils'
import { Opciones } from '@/components/Opciones'

const estados = [
  { nombre: 'Todas' },
  { valor: EstadoPublicacion.Borrador, nombre: 'Borradores' },
  { valor: EstadoPublicacion.Publicada, nombre: 'Publicadas' },
  { valor: EstadoPublicacion.Oculta, nombre: 'Ocultas' },
]

const tipos = [
  { nombre: 'Todos' },
  { valor: TipoPublicacion.Trabajo, nombre: 'Trabajos' },
  { valor: TipoPublicacion.Blog, nombre: 'Blog' },
]

const paginas = [{ nombre: 'Mi página' }, { valor: 'estudio', nombre: 'Estudio' }]

// shortcut: la hora de Argentina para todos (D-43); si hay estudios en otra zona, que yo traiga la del estudio.
const formatoNumero = new Intl.NumberFormat('es-AR')
const formatoFecha = new Intl.DateTimeFormat('es-AR', {
  timeZone: 'America/Argentina/Buenos_Aires',
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  hour: '2-digit',
  minute: '2-digit',
  hourCycle: 'h23',
})

/**
 * «Mis publicaciones» (doc 07, 8): las de una página, de la modificada más recientemente a la más vieja. La página y
 * los filtros van en la URL, así se conservan al volver de una publicación.
 */
export function Publicaciones() {
  const { data: usuario } = useSesion()
  const [busqueda, setBusqueda] = useSearchParams()

  // Un artista elige entre su página y la del estudio; los demás solo tienen la del estudio (D-51). Las opciones
  // salen de la sesión, no de las páginas creadas: se puede publicar en una página que todavía no existe.
  const tatuadorId = usuario?.tatuadorId
  const enElEstudio = !tatuadorId || busqueda.get('de') === 'estudio'
  const estado = elegido(busqueda.get('estado'), Object.values(EstadoPublicacion))
  const tipo = elegido(busqueda.get('tipo'), Object.values(TipoPublicacion))
  const filtro = { ...(enElEstudio || !tatuadorId ? { delEstudio: true } : { tatuadorId }), estado, tipo }

  const lista = useInfiniteQuery({
    queryKey: getListarPublicacionesQueryKey(filtro),
    queryFn: ({ pageParam, signal }) => listarPublicaciones({ ...filtro, pagina: pageParam }, { signal }),
    initialPageParam: 1,
    getNextPageParam: (ultima, todas) =>
      todas.reduce((cargadas, pagina) => cargadas + pagina.items.length, 0) < ultima.total
        ? ultima.numeroPagina + 1
        : undefined,
  })

  function elegir(parametro: string, valor?: string) {
    setBusqueda(
      (actual) => {
        const nueva = new URLSearchParams(actual)
        if (valor) nueva.set(parametro, valor)
        else nueva.delete(parametro)
        return nueva
      },
      { replace: true },
    )
  }

  const publicaciones = lista.data?.pages.flatMap((pagina) => pagina.items) ?? []
  // La publicación nueva va a la página elegida.
  const nueva = (tipoNueva: TipoPublicacion) =>
    `/publicaciones/nueva?tipo=${tipoNueva}${enElEstudio ? '&de=estudio' : ''}`

  return (
    <div className="flex flex-col gap-4 p-4">
      <div className="flex flex-col gap-4 md:flex-row md:items-center md:justify-between">
        <h1 className="text-xl font-semibold md:text-2xl">Publicaciones</h1>

        <div className="grid grid-cols-2 gap-2 md:flex">
          <Link className={cn(buttonVariants(), 'h-auto px-4 py-2 text-center whitespace-normal')} to={nueva(TipoPublicacion.Trabajo)}>
            Nuevo trabajo
          </Link>
          <Link className={cn(buttonVariants({ variant: 'outline' }), 'h-auto px-4 py-2 text-center whitespace-normal')} to={nueva(TipoPublicacion.Blog)}>
            Nueva entrada de blog
          </Link>
        </div>
      </div>

      {tatuadorId && (
        <Opciones
          nombre="Página"
          opciones={paginas}
          elegida={enElEstudio ? 'estudio' : undefined}
          alElegir={(valor) => elegir('de', valor)}
        />
      )}
      <div className="flex flex-col gap-4 md:flex-row md:justify-between">
        <Opciones nombre="Estado" opciones={estados} elegida={estado} alElegir={(valor) => elegir('estado', valor)} />
        <Opciones nombre="Tipo" opciones={tipos} elegida={tipo} alElegir={(valor) => elegir('tipo', valor)} />
      </div>

      {lista.isPending ? (
        <p>Cargando…</p>
      ) : lista.isError ? (
        <div className="flex flex-col items-start gap-3">
          <p>{lista.error.message}</p>
          <Button onClick={() => void lista.refetch()}>Reintentar</Button>
        </div>
      ) : publicaciones.length === 0 ? (
        <p className="text-muted-foreground">No hay publicaciones para mostrar.</p>
      ) : (
        <ul className="grid grid-cols-2 gap-3 sm:grid-cols-3 md:grid-cols-4 md:gap-4">
          {publicaciones.map((publicacion) => (
            <li key={publicacion.id} className="min-w-0">
              <Tarjeta publicacion={publicacion} />
            </li>
          ))}
        </ul>
      )}

      {lista.hasNextPage && (
        <Button variant="outline" disabled={lista.isFetchingNextPage} onClick={() => void lista.fetchNextPage()}>
          {lista.isFetchingNextPage ? 'Cargando…' : 'Ver más'}
        </Button>
      )}
    </div>
  )
}

/**
 * Una publicación de la grilla. La portada va en 4:5, como en la grilla del sitio (docs/wireframes/sitio).
 */
function Tarjeta({ publicacion }: { publicacion: PublicacionResumen }) {
  return (
    <Link
      to={`/publicaciones/${publicacion.id}`}
      className="flex h-full flex-col overflow-hidden rounded-xl border focus-visible:ring-3 focus-visible:ring-ring/50"
    >
      <span className="relative block aspect-4/5 bg-muted">
        {publicacion.portadaFotoId ? (
          <img
            src={`/api/fotos/${publicacion.portadaFotoId}/miniatura`}
            alt=""
            loading="lazy"
            className="size-full object-cover"
          />
        ) : (
          <span className="flex size-full items-center justify-center text-sm text-muted-foreground">Sin fotos</span>
        )}
        {publicacion.destacada && (
          <span className="absolute top-2 right-2 flex items-center gap-1 rounded-full bg-background px-2.5 py-1 text-xs font-medium">
            <Pin aria-hidden className="size-3.5" />
            Fijada
          </span>
        )}
        {/* Siempre, también el 0 (D-77). En el sitio aparece desde la primera visita. */}
        <span className="absolute bottom-2 left-2 flex items-center gap-1 rounded-full bg-background px-2.5 py-1 text-xs font-medium">
          <Eye aria-hidden className="size-3.5" />
          {formatoNumero.format(publicacion.visitas)}
          <span className="sr-only">{publicacion.visitas === 1 ? 'visita' : 'visitas'}</span>
        </span>
      </span>

      <span className="flex min-w-0 flex-col gap-1 p-3">
        <span className="truncate font-medium">{publicacion.titulo}</span>
        <span className="text-sm text-muted-foreground">
          {publicacion.tipo} · {publicacion.estado}
        </span>
        <span className="text-xs text-muted-foreground">
          Modificada el {formatoFecha.format(new Date(publicacion.actualizadaEn)).replace(',', '')}
        </span>
      </span>
    </Link>
  )
}
