import { irmeDelEstudio, useListarMisEstudios } from '@tato/api-client'
import { useState } from 'react'
import { AvisoDeError } from '@/components/AvisoDeError'
import { useAvisos } from '@/components/useAvisos'
import { Button } from '@/components/ui/button'
import { useSesion } from '@/features/sesion/sesion'
import { fecha } from '@/lib/fechas'

/**
 * «Estudios» (D-78, RN-BLG-16): los estudios en los que está el tatuador, y para irse de uno cuando quiera. Irse no
 * borra nada: queda cuándo se fue, y para volver necesita otra invitación. La cuenta de un estudio no tiene (D-79).
 */
export function Estudios() {
  const { data: usuario } = useSesion()
  const esTatuador = usuario?.esTatuador ?? false
  const estudios = useListarMisEstudios({ query: { enabled: esTatuador } })
  const { aviso, intentar } = useAvisos()
  const [ocupado, setOcupado] = useState(false)
  const [porIrme, setPorIrme] = useState<string>()

  async function irme(estudioId: string) {
    setPorIrme(undefined)
    setOcupado(true)

    try {
      const fuera = await intentar(async () => {
        await irmeDelEstudio(estudioId)
        return true
      })
      if (fuera) await estudios.refetch()
    } finally {
      setOcupado(false)
    }
  }

  return (
    <div className="mx-auto flex w-full max-w-2xl flex-col gap-4 p-4">
      <h1 className="text-xl font-semibold">Estudios</h1>

      {!esTatuador ? (
        <p>Los estudios son de la cuenta de un tatuador.</p>
      ) : (
        <>
          {aviso && <AvisoDeError aviso={aviso} que="tus estudios" recargar={() => void estudios.refetch()} />}

          {estudios.isPending ? (
            <p>Cargando…</p>
          ) : estudios.isError ? (
            <p>{estudios.error.message}</p>
          ) : estudios.data.length === 0 ? (
            <p>Todavía no estás en ningún estudio. Para sumarte a uno, pedile al estudio el link de invitación.</p>
          ) : (
            <ul className="flex flex-col gap-3">
              {estudios.data.map((estudio) => (
                <li key={estudio.estudioId} className="flex flex-col gap-3 rounded-xl border p-4">
                  <div>
                    <p className="font-medium">{estudio.nombre}</p>
                    <p className="text-sm text-muted-foreground">Desde el {fecha(estudio.seSumoEn)}</p>
                  </div>

                  {porIrme === estudio.estudioId ? (
                    <div className="flex flex-col items-start gap-2">
                      <p className="text-sm">Dejás de estar en {estudio.nombre}. Para volver, necesitás otra invitación.</p>
                      <div className="flex flex-wrap gap-2">
                        <Button
                          type="button"
                          variant="destructive"
                          disabled={ocupado}
                          onClick={() => void irme(estudio.estudioId)}
                        >
                          Sí, irme del estudio
                        </Button>
                        <Button type="button" variant="outline" onClick={() => setPorIrme(undefined)}>
                          Cancelar
                        </Button>
                      </div>
                    </div>
                  ) : (
                    <Button
                      type="button"
                      variant="outline"
                      className="self-start"
                      disabled={ocupado}
                      onClick={() => setPorIrme(estudio.estudioId)}
                    >
                      Irme de {estudio.nombre}
                    </Button>
                  )}
                </li>
              ))}
            </ul>
          )}
        </>
      )}
    </div>
  )
}
