import {
  LugarFotoPagina,
  quitarFotoPagina,
  subirFotoPagina,
  type FotoConMedidas,
  type PaginaDetalle,
} from '@tato/api-client'
import { useQueryClient } from '@tanstack/react-query'
import { useRef, useState } from 'react'
import { Button } from '@/components/ui/button'
import { achicarFoto } from '@/lib/achicarFoto'
import { clavePaginaDeLaCuenta } from './usePaginaDeLaCuenta'
import type { CacheDePagina } from './usePaginas'

type Trabajar = <T>(accion: () => Promise<T>) => Promise<T | undefined>

/**
 * Las dos fotos de la página (R-16): la foto o logo del encabezado y la de «Sobre». Subir otra la reemplaza, y quitar
 * borra sus archivos, así que pide confirmar. Se achican en el navegador antes de subirlas, como las de las
 * publicaciones (D-59). ocupado: hay otro cambio en marcha, y empezar uno usaría la misma versión.
 */
export function FotosPagina({
  pagina,
  cache,
  ocupado,
  trabajar,
}: {
  pagina: PaginaDetalle
  cache: CacheDePagina
  ocupado: boolean
  trabajar: Trabajar
}) {
  return (
    <section aria-labelledby="fotos-pagina" className="flex flex-col gap-4">
      <h3 id="fotos-pagina" className="text-lg font-semibold">
        Fotos
      </h3>
      <FotoDeLugar
        lugar={LugarFotoPagina.Encabezado}
        nombre="foto o logo"
        foto={pagina.foto}
        cache={cache}
        ocupado={ocupado}
        trabajar={trabajar}
      />
      <FotoDeLugar
        lugar={LugarFotoPagina.Sobre}
        nombre={`foto de «${pagina.esDelEstudio ? 'Sobre nosotros' : 'Sobre mí'}»`}
        foto={pagina.fotoSobre}
        cache={cache}
        ocupado={ocupado}
        trabajar={trabajar}
      />
    </section>
  )
}

function FotoDeLugar({
  lugar,
  nombre,
  foto,
  cache,
  ocupado,
  trabajar,
}: {
  lugar: LugarFotoPagina
  nombre: string
  foto: FotoConMedidas | null
  cache: CacheDePagina
  ocupado: boolean
  trabajar: Trabajar
}) {
  const cliente = useQueryClient()
  const entrada = useRef<HTMLInputElement>(null)
  const [subiendo, setSubiendo] = useState(false)
  const [porQuitar, setPorQuitar] = useState(false)

  const conFoto = (nueva: FotoConMedidas | null) => (lugar === LugarFotoPagina.Encabezado ? { foto: nueva } : { fotoSobre: nueva })

  async function subir(archivo: File) {
    setSubiendo(true)

    try {
      await trabajar(async () => {
        const achicada = await achicarFoto(archivo)
        const { id, version } = cache.actual()
        const subida = await subirFotoPagina(id, lugar, { archivo: achicada, version })
        cache.parchear(() => ({ ...conFoto(subida.foto), version: subida.version }))
        void cliente.invalidateQueries({ queryKey: clavePaginaDeLaCuenta })
      })
    } finally {
      setSubiendo(false)
    }
  }

  function quitar() {
    setPorQuitar(false)

    return trabajar(async () => {
      const { id, version } = cache.actual()
      const respuesta = await quitarFotoPagina(id, lugar, { version })
      cache.parchear(() => ({ ...conFoto(null), version: respuesta.version }))
      void cliente.invalidateQueries({ queryKey: clavePaginaDeLaCuenta })
    })
  }

  const titulo = nombre.charAt(0).toUpperCase() + nombre.slice(1)

  return (
    <div className="flex flex-col gap-2">
      <p className="font-medium">{titulo}</p>

      {foto ? (
        <img
          src={`/api/fotos/${foto.id}/miniatura`}
          alt={titulo}
          className="aspect-square w-24 rounded-md bg-muted object-cover"
        />
      ) : (
        <p className="text-sm text-muted-foreground">Todavía no hay.</p>
      )}

      {/* Sin capture: así el celular ofrece sacar una foto o elegirla de la galería. */}
      <input
        ref={entrada}
        type="file"
        accept="image/*"
        hidden
        aria-label={`Elegir la ${nombre}`}
        onChange={(evento) => {
          const archivo = evento.target.files?.[0]
          // Para poder elegir de nuevo la misma foto.
          evento.target.value = ''
          if (archivo) void subir(archivo)
        }}
      />

      {subiendo && (
        <p role="status" className="text-sm">
          Subiendo…
        </p>
      )}

      <div className="flex flex-wrap gap-2">
        <Button type="button" variant="outline" disabled={ocupado} onClick={() => entrada.current?.click()}>
          {foto ? `Cambiar la ${nombre}` : `Subir la ${nombre}`}
        </Button>

        {foto &&
          (porQuitar ? (
            <>
              <Button type="button" variant="destructive" disabled={ocupado} onClick={() => void quitar()}>
                Sí, quitar la {nombre}
              </Button>
              <Button type="button" variant="outline" onClick={() => setPorQuitar(false)}>
                Cancelar
              </Button>
            </>
          ) : (
            <Button type="button" variant="outline" disabled={ocupado} onClick={() => setPorQuitar(true)}>
              Quitar la {nombre}
            </Button>
          ))}
      </div>
    </div>
  )
}
