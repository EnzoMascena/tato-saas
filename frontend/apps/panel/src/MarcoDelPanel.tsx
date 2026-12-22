import { Building2, CircleUser, ExternalLink, Images, Users } from 'lucide-react'
import { NavLink, Outlet } from 'react-router'
import { LinkAlSitio } from '@/components/LinkAlSitio'
import { usePaginaDeLaCuenta } from '@/features/paginas/usePaginaDeLaCuenta'
import { CerrarSesion } from '@/features/sesion/CerrarSesion'
import { useSesion } from '@/features/sesion/sesion'

const secciones = [
  { ruta: '/publicaciones', nombre: 'Publicaciones', Icono: Images },
  { ruta: '/mi-pagina', nombre: 'Mi página', Icono: CircleUser },
]

// Invitar y sacar tatuadores es de los Dueños de un estudio (doc 07, 5); los estudios a los que se suma son de la cuenta
// de un tatuador (D-79).
const tatuadores = { ruta: '/tatuadores', nombre: 'Tatuadores', Icono: Users }
const estudios = { ruta: '/estudios', nombre: 'Estudios', Icono: Building2 }

const claseSeccion =
  'flex min-h-16 flex-col items-center justify-center gap-1 text-xs md:min-h-11 md:flex-row md:gap-2 md:rounded-lg md:px-4 md:text-sm'

/**
 * El marco de las pantallas con sesión. La barra de arriba queda fija al bajar, con la foto y el nombre de quien entró.
 * En el celular, las secciones van abajo, al alcance del pulgar; en la computadora, en la barra, y el contenido en una
 * columna centrada como la del sitio.
 */
export function MarcoDelPanel() {
  const { data: usuario } = useSesion()
  const pagina = usePaginaDeLaCuenta()
  const deLaCuenta = usuario?.esTatuador
    ? [...secciones, estudios]
    : usuario?.roles.includes('Duenio')
      ? [...secciones, tatuadores]
      : secciones

  return (
    <div className="min-h-dvh pb-16 md:pb-0">
      <header className="sticky top-0 z-20 border-b bg-background">
        <div className="mx-auto flex min-h-14 max-w-[960px] items-center gap-4 px-4 md:gap-6">
          <div className="flex min-w-0 items-center gap-2">
            <FotoDePerfil />
            <span className="truncate font-semibold">{usuario?.nombre}</span>
          </div>

          <nav
            aria-label="Secciones"
            className="fixed inset-x-0 bottom-0 z-10 grid auto-cols-fr grid-flow-col border-t bg-background md:static md:flex md:gap-2 md:border-0"
          >
            {deLaCuenta.map(({ ruta, nombre, Icono }) => (
              <NavLink
                key={ruta}
                to={ruta}
                className={({ isActive }) =>
                  `${claseSeccion} ${isActive ? 'font-semibold text-foreground md:bg-muted' : 'text-muted-foreground'}`
                }
              >
                <Icono aria-hidden className="size-5 md:size-4" />
                {nombre}
              </NavLink>
            ))}

            {/* Solo si la página ya se ve: si no, el sitio diría que no existe (D-80). */}
            {pagina?.visible && (
              <LinkAlSitio ruta={`/${pagina.direccion}`} className={`${claseSeccion} text-muted-foreground`}>
                <ExternalLink aria-hidden className="size-5 md:size-4" />
                Ver página
              </LinkAlSitio>
            )}
          </nav>

          <div className="ml-auto shrink-0">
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

/**
 * La foto o logo de su página, redonda. Es decorativa: el nombre va al lado. Sin foto, un ícono.
 */
function FotoDePerfil() {
  const foto = usePaginaDeLaCuenta()?.foto

  return (
    <span className="flex size-9 shrink-0 items-center justify-center overflow-hidden rounded-full border bg-muted">
      {foto ? (
        <img src={`/api/fotos/${foto.id}/miniatura`} alt="" className="size-full object-cover" />
      ) : (
        <CircleUser aria-hidden className="size-5 text-muted-foreground" />
      )}
    </span>
  )
}
