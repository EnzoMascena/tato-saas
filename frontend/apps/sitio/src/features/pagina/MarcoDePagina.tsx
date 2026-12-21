import { ErrorApi, useObtenerPaginaDelSitio } from '@tato/api-client'
import { useEffect, useRef, useState, type ReactNode } from 'react'
import { NavLink, Outlet, useLocation, useNavigate, useParams } from 'react-router'
import { NoExiste } from '@/components/NoExiste'
import { NoSePudoCargar } from '@/components/NoSePudoCargar'
import { useVisita } from '@/lib/visitas'
import { Encabezado } from './Encabezado'
import { useDeslizar } from './useDeslizar'

/**
 * El encabezado y las pestañas, iguales en la página del estudio y en la de cada artista (doc 07, 7). En el celular,
 * también se pasa de una pestaña a otra deslizando el dedo.
 */
export function MarcoDePagina() {
  const { direccion } = useParams()
  const { data: pagina, error, refetch } = useObtenerPaginaDelSitio(direccion!)
  const navegar = useNavigate()
  const { pathname } = useLocation()
  useVisita(direccion!, null, pagina !== undefined)

  const rutas = [`/${direccion}`, `/${direccion}/blog`, `/${direccion}/sobre`]
  const actual = rutas.indexOf(pathname.replace(/\/$/, ''))

  // De qué lado entra la pestaña nueva: se guarda con la pestaña, así otro render no le cambia la animación.
  const [cambio, setCambio] = useState({ actual, sentido: 0 })
  if (cambio.actual !== actual) setCambio({ actual, sentido: Math.sign(actual - cambio.actual) })

  const pestaniasRef = useRef<HTMLElement>(null)
  useDeslizar(pestaniasRef, (sentido) => {
    const destino = rutas[actual + sentido]
    if (actual >= 0 && destino) void navegar(destino)
  })

  useEffect(() => {
    if (pagina) document.title = pagina.nombre
  }, [pagina])

  if (error instanceof ErrorApi && error.status === 404) return <NoExiste />
  if (error && !pagina) return <NoSePudoCargar reintentar={() => void refetch()} />
  if (!pagina) return <p className="py-16 text-center text-muted-foreground">Cargando…</p>

  const nombres = ['Trabajos', 'Blog', pagina.esDelEstudio ? 'Sobre nosotros' : 'Sobre mí']
  const pestanias = rutas.map((ruta, i) => ({ ruta, nombre: nombres[i] }))

  return (
    // pan-y: los movimientos horizontales los maneja la página, así el navegador no los toma para sí y no corta el gesto.
    <div className="mx-auto max-w-[960px] touch-pan-y touch-pinch-zoom sm:px-6">
      <Encabezado pagina={pagina} />

      <nav ref={pestaniasRef} aria-label="Pestañas" className="grid grid-cols-3 border-y sm:flex sm:justify-center sm:gap-14">
        {pestanias.map(({ ruta, nombre }) => (
          <NavLink
            key={ruta}
            to={ruta}
            end
            className={({ isActive }) =>
              `-mb-px flex min-h-12 items-center justify-center border-b-2 px-1 text-sm ${isActive ? 'border-foreground font-semibold' : 'border-transparent font-medium text-muted-foreground'}`
            }
          >
            {nombre}
          </NavLink>
        ))}
      </nav>

      <main>
        <Entrada key={pathname} sentido={cambio.sentido}>
          <Outlet context={pagina} />
        </Entrada>
      </main>
    </div>
  )
}

/**
 * La pestaña que se abre entra desde el costado hacia el que se movió: desde la derecha si es la siguiente. Si el
 * celular pide reducir el movimiento, entra sin animación.
 */
function Entrada({ sentido, children }: { sentido: number; children: ReactNode }) {
  const [clase] = useState(() =>
    sentido === 0
      ? ''
      : `animate-in fade-in-0 duration-200 motion-reduce:animate-none ${sentido > 0 ? 'slide-in-from-right-8' : 'slide-in-from-left-8'}`,
  )

  return <div className={clase}>{children}</div>
}
