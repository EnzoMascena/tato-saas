import { useQueryClient } from '@tanstack/react-query'
import { cambiarDireccion } from '@tato/api-client'
import { useState, type FormEvent } from 'react'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { baseDelSitio } from '@/lib/sitio'
import { clavePaginaDeLaCuenta } from './usePaginaDeLaCuenta'
import type { CacheDePagina } from './usePaginas'

/**
 * La dirección de la página (RN-BLG-07). Se muestra cómo queda el link, y se cambia solo a propósito, avisando que los
 * links que ya se compartieron dejan de andar. El formato y que esté libre los controla la API, que dice qué no sirve.
 *
 * La base del link sale de VITE_URL_SITIO. Sin ella (todavía no hay sitio online, D-61), se muestra solo la ruta.
 */
export function DireccionPagina({
  direccion,
  cache,
  ocupado,
  trabajar,
}: {
  direccion: string
  cache: CacheDePagina
  ocupado: boolean
  trabajar: <T>(accion: () => Promise<T>) => Promise<T | undefined>
}) {
  const cliente = useQueryClient()
  const [cambiando, setCambiando] = useState(false)
  const [nueva, setNueva] = useState(direccion)
  const base = baseDelSitio()

  async function cambiar(evento: FormEvent) {
    evento.preventDefault()
    const valor = nueva.trim()

    const respuesta = await trabajar(() => {
      const { id, version } = cache.actual()
      return cambiarDireccion(id, { direccion: valor, version })
    })

    if (!respuesta) return

    cache.parchear(() => ({ direccion: valor, version: respuesta.version }))
    void cliente.invalidateQueries({ queryKey: clavePaginaDeLaCuenta })
    setCambiando(false)
  }

  return (
    <section aria-labelledby="direccion-titulo" className="flex flex-col gap-2">
      <h3 id="direccion-titulo" className="font-medium">
        Dirección
      </h3>
      <p className="font-mono text-sm break-all">
        {base}/{direccion}
      </p>

      {cambiando ? (
        <form noValidate className="flex flex-col gap-2" onSubmit={(evento) => void cambiar(evento)}>
          <Label htmlFor="direccion">Nueva dirección</Label>
          <Input
            id="direccion"
            value={nueva}
            autoCapitalize="none"
            autoCorrect="off"
            spellCheck={false}
            aria-describedby="direccion-ayuda direccion-aviso"
            onChange={(evento) => setNueva(evento.target.value)}
          />
          <p id="direccion-ayuda" className="text-sm text-muted-foreground">
            Letras minúsculas sin tildes, números y guiones entre medio.
          </p>
          <p id="direccion-aviso" className="text-sm text-destructive">
            Los links que ya compartiste con la dirección actual dejan de andar.
          </p>
          <div className="flex flex-wrap gap-2">
            <Button type="submit" variant="destructive" disabled={ocupado || nueva.trim() === direccion}>
              Sí, cambiar la dirección
            </Button>
            <Button type="button" variant="outline" onClick={() => setCambiando(false)}>
              Cancelar
            </Button>
          </div>
        </form>
      ) : (
        <Button
          type="button"
          variant="outline"
          disabled={ocupado}
          onClick={() => {
            setNueva(direccion)
            setCambiando(true)
          }}
        >
          Cambiar la dirección
        </Button>
      )}
    </section>
  )
}
