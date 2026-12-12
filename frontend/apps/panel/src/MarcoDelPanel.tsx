import { CircleUser, Images } from 'lucide-react'
import { NavLink, Outlet } from 'react-router'
import { CerrarSesion } from '@/features/sesion/CerrarSesion'
import { useSesion } from '@/features/sesion/sesion'

const secciones = [
  { ruta: '/publicaciones', nombre: 'Publicaciones', Icono: Images },
  { ruta: '/mi-pagina', nombre: 'Mi página', Icono: CircleUser },
]

/**
 * El marco de las pantallas con sesión. En el celular, las secciones van abajo, al alcance del pulgar; en la
 * computadora, arriba, y el contenido en una columna centrada como la del sitio.
 */
export function MarcoDelPanel() {
  const { data: usuario } = useSesion()

  return (
    <div className="min-h-dvh pb-16 md:pb-0">
      <header className="border-b">
        <div className="mx-auto flex min-h-14 max-w-[960px] items-center gap-6 px-4">
          <span className="text-lg font-bold">Tato</span>

          <nav
            aria-label="Secciones"
            className="fixed inset-x-0 bottom-0 z-10 grid grid-cols-2 border-t bg-background md:static md:flex md:gap-2 md:border-0"
          >
            {secciones.map(({ ruta, nombre, Icono }) => (
              <NavLink
                key={ruta}
                to={ruta}
                className={({ isActive }) =>
                  `flex min-h-16 flex-col items-center justify-center gap-1 text-xs md:min-h-11 md:flex-row md:gap-2 md:rounded-lg md:px-4 md:text-sm ${isActive ? 'font-semibold text-foreground md:bg-muted' : 'text-muted-foreground'}`
                }
              >
                <Icono aria-hidden className="size-5 md:size-4" />
                {nombre}
              </NavLink>
            ))}
          </nav>

          <div className="ml-auto flex min-w-0 items-center gap-2">
            <span className="truncate text-sm text-muted-foreground">{usuario?.nombre}</span>
            <CerrarSesion />
          </div>
        </div>
      </header>

      <main className="mx-auto max-w-[960px]">
        <Outlet />
      </main>
    </div>
  )
}
