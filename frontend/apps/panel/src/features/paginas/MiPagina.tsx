import { useQueryClient } from '@tanstack/react-query'
import { crearPagina, getListarPaginasQueryKey } from '@tato/api-client'
import { useState } from 'react'
import { AvisoDeError } from '@/components/AvisoDeError'
import { AvisoDeSalida } from '@/components/AvisoDeSalida'
import { useAvisos } from '@/components/useAvisos'
import { useSesion } from '@/features/sesion/sesion'
import { datosDe, valoresDe } from './datosPagina'
import { EdicionPagina } from './EdicionPagina'
import { FormularioPagina, type ValoresPagina } from './FormularioPagina'
import { usePaginas } from './usePaginas'

/**
 * «Mi página» (doc 07, 8): la del estudio o la del tatuador, según la cuenta (D-79). La gestiona un Dueño, y un tatuador es
 * el Dueño de la suya. Si todavía no existe, se crea acá.
 */
export function MiPagina() {
  const { data: usuario } = useSesion()
  const esDuenio = usuario?.roles.includes('Duenio') ?? false
  const paginas = usePaginas(esDuenio)

  if (!esDuenio)
    return (
      <div className="mx-auto flex w-full max-w-2xl flex-col gap-4 p-4">
        <h1 className="text-xl font-semibold">Mi página</h1>
        <p>No gestionás ninguna página: la del estudio la edita un Dueño.</p>
      </div>
    )

  const pagina = paginas.data?.[0]

  return (
    <div className="mx-auto flex w-full max-w-2xl flex-col gap-4 p-4">
      <h1 className="text-xl font-semibold">Mi página</h1>

      {paginas.isPending ? (
        <p>Cargando…</p>
      ) : paginas.isError ? (
        <p>{paginas.error.message}</p>
      ) : pagina ? (
        <EdicionPagina key={pagina.id} pagina={pagina} recargar={async () => (await paginas.refetch()).data} />
      ) : (
        <Creacion delEstudio={!usuario?.esTatuador} />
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
    const creada = await intentar(() => crearPagina(datosDe(valores)))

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
