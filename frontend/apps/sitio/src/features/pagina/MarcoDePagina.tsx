import { ErrorApi, useObtenerPaginaDelSitio } from '@tato/api-client'
import { useEffect } from 'react'
import { NavLink, Outlet, useParams } from 'react-router'
import { NoExiste } from '@/components/NoExiste'
import { NoSePudoCargar } from '@/components/NoSePudoCargar'
import { Encabezado } from './Encabezado'

/** El encabezado y las pestañas, iguales en la página del estudio y en la de cada artista (doc 07, 7). */
export function MarcoDePagina() {
  const { direccion } = useParams()
  const { data: pagina, error, refetch } = useObtenerPaginaDelSitio(direccion!)

  useEffect(() => {
    if (pagina) document.title = pagina.nombre
  }, [pagina])

  if (error instanceof ErrorApi && error.status === 404) return <NoExiste />
  if (error && !pagina) return <NoSePudoCargar reintentar={() => void refetch()} />
  if (!pagina) return <p className="py-16 text-center text-muted-foreground">Cargando…</p>

  const pestanias = [
    { ruta: `/${direccion}`, nombre: 'Trabajos' },
    { ruta: `/${direccion}/blog`, nombre: 'Blog' },
    { ruta: `/${direccion}/sobre`, nombre: pagina.esDelEstudio ? 'Sobre nosotros' : 'Sobre mí' },
  ]

  return (
    <div className="mx-auto max-w-[960px] sm:px-6">
      <Encabezado pagina={pagina} />

      <nav aria-label="Pestañas" className="grid grid-cols-3 border-y sm:flex sm:justify-center sm:gap-14">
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
        <Outlet context={pagina} />
      </main>
    </div>
  )
}
