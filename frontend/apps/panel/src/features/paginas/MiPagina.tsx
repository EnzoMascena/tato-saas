import { useQueryClient } from '@tanstack/react-query'
import { crearPagina, getListarPaginasQueryKey, type PaginaDetalle } from '@tato/api-client'
import { useState } from 'react'
import { useSearchParams } from 'react-router'
import { AvisoDeError } from '@/components/AvisoDeError'
import { AvisoDeSalida } from '@/components/AvisoDeSalida'
import { Opciones } from '@/components/Opciones'
import { useAvisos } from '@/components/useAvisos'
import { useSesion } from '@/features/sesion/sesion'
import { datosDe, valoresDe } from './datosPagina'
import { FormularioPagina, type ValoresPagina } from './FormularioPagina'
import { usePaginas } from './usePaginas'

/**
 * «Mi página» (doc 07, 8). Cada artista gestiona la suya, y un Dueño, además, la del estudio (D-51). Quien puede las dos
 * elige cuál con ?de=estudio, como en «Mis publicaciones». Si la página todavía no existe, se crea acá.
 */
export function MiPagina() {
  const { data: usuario } = useSesion()
  const [busqueda, setBusqueda] = useSearchParams()

  const puedeLaPropia = Boolean(usuario?.tatuadorId)
  const puedeLaDelEstudio = usuario?.roles.includes('Duenio') ?? false
  const paginas = usePaginas(puedeLaPropia || puedeLaDelEstudio)

  if (!puedeLaPropia && !puedeLaDelEstudio)
    return (
      <div className="flex flex-col gap-4 p-4">
        <h1 className="text-xl font-semibold">Mi página</h1>
        <p>No gestionás ninguna página: la del estudio la edita un Dueño, y cada artista la suya.</p>
      </div>
    )

  const delEstudio = !puedeLaPropia || (puedeLaDelEstudio && busqueda.get('de') === 'estudio')
  const pagina = paginas.data?.find((p) => (delEstudio ? p.esDelEstudio : p.tatuadorId === usuario?.tatuadorId))

  return (
    <div className="flex flex-col gap-4 p-4">
      <h1 className="text-xl font-semibold">Mi página</h1>

      {puedeLaPropia && puedeLaDelEstudio && (
        <Opciones
          nombre="Página"
          opciones={[
            { valor: 'mia', nombre: 'Mi página' },
            { valor: 'estudio', nombre: 'Estudio' },
          ]}
          elegida={delEstudio ? 'estudio' : 'mia'}
          alElegir={(valor) => setBusqueda(valor === 'estudio' ? { de: 'estudio' } : {}, { replace: true })}
        />
      )}

      {paginas.isPending ? (
        <p>Cargando…</p>
      ) : paginas.isError ? (
        <p>{paginas.error.message}</p>
      ) : pagina ? (
        <Pagina key={pagina.id} pagina={pagina} />
      ) : (
        <Creacion key={String(delEstudio)} delEstudio={delEstudio} />
      )}
    </div>
  )
}

/**
 * Una página que todavía no existe. Hace falta el nombre, porque de él sale la dirección (RN-BLG-07). Al crearla se
 * vuelven a pedir las páginas, y la pantalla pasa a mostrarla.
 */
function Creacion({ delEstudio }: { delEstudio: boolean }) {
  const cliente = useQueryClient()
  const { aviso, intentar } = useAvisos()
  const [sucio, setSucio] = useState(false)

  async function crear(valores: ValoresPagina) {
    const creada = await intentar(() => crearPagina({ delEstudio, ...datosDe(valores) }))

    if (!creada) return false

    await cliente.invalidateQueries({ queryKey: getListarPaginasQueryKey() })
    return true
  }

  return (
    <>
      <p>
        {delEstudio ? 'El estudio todavía no tiene su página.' : 'Todavía no tenés tu página.'} La dirección sale del
        nombre, y la página nace oculta: no aparece en el sitio hasta que la muestres.
      </p>

      <AvisoDeSalida hayCambios={sucio} mensaje="Tenés cambios sin guardar. Si salís, se pierden." />
      {aviso && <AvisoDeError aviso={aviso} que="esta página" recargar={() => undefined} />}

      <FormularioPagina
        delEstudio={delEstudio}
        valores={valoresDe()}
        etiquetaGuardar={delEstudio ? 'Crear la página del estudio' : 'Crear mi página'}
        ocupado={false}
        alGuardar={crear}
        alCambiarSucio={setSucio}
      />
    </>
  )
}

/**
 * Una página que ya existe.
 */
function Pagina({ pagina }: { pagina: PaginaDetalle }) {
  return (
    <section aria-labelledby="pagina-nombre" className="flex flex-col gap-2">
      <h2 id="pagina-nombre" className="text-lg font-semibold">
        {pagina.nombre}
      </h2>
      <p className="text-sm text-muted-foreground">
        {pagina.visible ? 'Visible en el sitio' : 'Oculta: todavía no aparece en el sitio'}
      </p>
    </section>
  )
}
