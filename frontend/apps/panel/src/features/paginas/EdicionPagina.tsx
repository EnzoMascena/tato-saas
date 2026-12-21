import { useQueryClient } from '@tanstack/react-query'
import { editarPagina, mostrarPagina, ocultarPagina, type PaginaDetalle } from '@tato/api-client'
import { useState } from 'react'
import { AvisoDeError } from '@/components/AvisoDeError'
import { AvisoDeSalida } from '@/components/AvisoDeSalida'
import { Button } from '@/components/ui/button'
import { useAvisos } from '@/components/useAvisos'
import { datosDe, valoresDe } from './datosPagina'
import { DireccionPagina } from './DireccionPagina'
import { FormularioPagina, type ValoresPagina } from './FormularioPagina'
import { FotosPagina } from './FotosPagina'
import { clavePaginaDeLaCuenta } from './usePaginaDeLaCuenta'
import { useCacheDePagina } from './usePaginas'

/**
 * Una página que ya existe. Cada cambio que acepta la API trae la versión nueva, que se guarda en la caché para el
 * siguiente. Mientras algo se está guardando (trabajando), no se puede empezar otro cambio: usarían la misma versión y
 * el segundo chocaría con el primero.
 *
 * recargar: vuelve a pedir las páginas, para el botón Recargar del conflicto (409).
 */
export function EdicionPagina({
  pagina,
  recargar,
}: {
  pagina: PaginaDetalle
  recargar: () => Promise<PaginaDetalle[] | undefined>
}) {
  const cache = useCacheDePagina(pagina.id)
  const cliente = useQueryClient()
  const { aviso, intentar, limpiar } = useAvisos()
  const [trabajando, setTrabajando] = useState(0)
  // Con qué arranca el formulario: lo que se abrió, o lo que trajo Recargar.
  const [base, setBase] = useState(pagina)
  const [carga, setCarga] = useState(0)
  const [sucio, setSucio] = useState(false)

  async function trabajar<T>(accion: () => Promise<T>) {
    setTrabajando((n) => n + 1)

    try {
      return await intentar(accion)
    } finally {
      setTrabajando((n) => n - 1)
    }
  }

  async function guardar(valores: ValoresPagina) {
    const { id, version } = cache.actual()
    const datos = { ...datosDe(valores), linkMapa: valores.linkMapa.trim() || null }
    const respuesta = await trabajar(() => editarPagina(id, { ...datos, version }))

    if (!respuesta) return false

    cache.parchear(() => ({ ...datos, version: respuesta.version }))
    return true
  }

  // Mostrarla o sacarla del sitio no borra nada: solo cambia si se ve.
  function cambiarVisibilidad() {
    return trabajar(async () => {
      const { id, version, visible } = cache.actual()
      const respuesta = visible ? await ocultarPagina(id, { version }) : await mostrarPagina(id, { version })
      cache.parchear(() => ({ visible: !visible, version: respuesta.version }))
      void cliente.invalidateQueries({ queryKey: clavePaginaDeLaCuenta })
    })
  }

  async function recargarTodo() {
    const nueva = (await recargar())?.find((otra) => otra.id === pagina.id)

    if (!nueva) return

    limpiar()
    // Con otra key, el formulario arranca de nuevo con lo que trajo la API.
    setBase(nueva)
    setCarga((n) => n + 1)
  }

  return (
    <section aria-labelledby="pagina-nombre" className="flex flex-col gap-4">
      <div className="flex flex-col gap-3 rounded-xl border p-4 sm:flex-row sm:items-center sm:justify-between">
      <div className="flex min-w-0 flex-col gap-1">
        <h2 id="pagina-nombre" className="text-lg font-semibold">
          {pagina.nombre}
        </h2>
        <p className="text-sm text-muted-foreground">
          {pagina.visible ? 'Visible en el sitio' : 'Oculta: todavía no aparece en el sitio'}
        </p>
      </div>

      <Button
        type="button"
        variant={pagina.visible ? 'outline' : 'default'}
        disabled={trabajando > 0}
        onClick={() => void cambiarVisibilidad()}
      >
        {pagina.visible ? 'Ocultar' : 'Mostrar en el sitio'}
      </Button>
      </div>

      <DireccionPagina direccion={pagina.direccion} cache={cache} ocupado={trabajando > 0} trabajar={trabajar} />

      <AvisoDeSalida
        hayCambios={sucio || trabajando > 0}
        mensaje={
          trabajando > 0
            ? 'Todavía se están guardando cambios o subiendo una foto. Si salís ahora, se cortan.'
            : 'Tenés cambios sin guardar. Si salís, se pierden.'
        }
      />
      {aviso && <AvisoDeError aviso={aviso} que="esta página" recargar={() => void recargarTodo()} />}

      <FormularioPagina
        key={carga}
        delEstudio={pagina.esDelEstudio}
        conMapa
        valores={valoresDe(base)}
        etiquetaGuardar="Guardar cambios"
        ocupado={trabajando > 0}
        alGuardar={guardar}
        alCambiarSucio={setSucio}
      />

      <FotosPagina pagina={pagina} cache={cache} ocupado={trabajando > 0} trabajar={trabajar} />
    </section>
  )
}
