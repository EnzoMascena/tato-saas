import { invitarTatuador, sacarTatuador, useListarTatuadores, type InvitacionGenerada } from '@tato/api-client'
import { useState } from 'react'
import { AvisoDeError } from '@/components/AvisoDeError'
import { useAvisos } from '@/components/useAvisos'
import { Button } from '@/components/ui/button'
import { useSesion } from '@/features/sesion/sesion'
import { fecha, fechaYHora } from '@/lib/fechas'

/**
 * «Tatuadores del estudio» (doc 07, 8; D-78), para un Dueño: invitar con un link, ver quiénes están y sacar a uno.
 * Sacarlo no lo borra: queda cuándo se fue, y para volver necesita otra invitación (RN-BLG-16).
 */
export function Tatuadores() {
  const { data: usuario } = useSesion()
  const esDuenio = usuario?.roles.includes('Duenio') ?? false
  const tatuadores = useListarTatuadores({ query: { enabled: esDuenio } })
  const { aviso, intentar } = useAvisos()
  const [ocupado, setOcupado] = useState(false)
  const [invitacion, setInvitacion] = useState<InvitacionGenerada>()
  const [porSacar, setPorSacar] = useState<string>()

  async function trabajar(accion: () => Promise<void>) {
    setOcupado(true)

    try {
      await accion()
    } finally {
      setOcupado(false)
    }
  }

  const invitar = () =>
    trabajar(async () => {
      const generada = await intentar(() => invitarTatuador())
      if (generada) setInvitacion(generada)
    })

  const sacar = (usuarioId: string) =>
    trabajar(async () => {
      setPorSacar(undefined)
      const sacado = await intentar(async () => {
        await sacarTatuador(usuarioId)
        return true
      })
      if (sacado) await tatuadores.refetch()
    })

  return (
    <div className="mx-auto flex w-full max-w-2xl flex-col gap-4 p-4">
      <h1 className="text-xl font-semibold">Tatuadores</h1>

      {!esDuenio ? (
        <p>Los tatuadores del estudio los gestiona un Dueño.</p>
      ) : (
        <>
          <p className="text-sm text-muted-foreground">
            Para sumar un tatuador, mandale un link de invitación. Lo acepta con su cuenta de Tato, sirve una sola vez y
            vence a los 7 días.
          </p>

          <Button type="button" className="self-start" disabled={ocupado} onClick={() => void invitar()}>
            Invitar a un tatuador
          </Button>

          {/* Uno por tatuador: el link sirve una sola vez. */}
          {invitacion && <LinkDeInvitacion key={invitacion.codigo} invitacion={invitacion} />}

          {aviso && <AvisoDeError aviso={aviso} que="los tatuadores" recargar={() => void tatuadores.refetch()} />}

          {tatuadores.isPending ? (
            <p>Cargando…</p>
          ) : tatuadores.isError ? (
            <p>{tatuadores.error.message}</p>
          ) : tatuadores.data.length === 0 ? (
            <p>Todavía no hay tatuadores en el estudio.</p>
          ) : (
            <ul className="flex flex-col gap-3">
              {tatuadores.data.map((tatuador) => (
                <li key={tatuador.usuarioId} className="flex flex-col gap-3 rounded-xl border p-4">
                  <div>
                    <p className="font-medium">{tatuador.nombre}</p>
                    <p className="text-sm text-muted-foreground">Desde el {fecha(tatuador.seSumoEn)}</p>
                  </div>

                  {porSacar === tatuador.usuarioId ? (
                    <div className="flex flex-col items-start gap-2">
                      <p className="text-sm">Deja de estar en el estudio. Para volver, necesita otra invitación.</p>
                      <div className="flex flex-wrap gap-2">
                        <Button
                          type="button"
                          variant="destructive"
                          disabled={ocupado}
                          onClick={() => void sacar(tatuador.usuarioId)}
                        >
                          Sí, sacar del estudio
                        </Button>
                        <Button type="button" variant="outline" onClick={() => setPorSacar(undefined)}>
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
                      aria-label={`Sacar del estudio a ${tatuador.nombre}`}
                      onClick={() => setPorSacar(tatuador.usuarioId)}
                    >
                      Sacar del estudio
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

/**
 * El link recién generado. Se ve esta única vez: en la base queda solo su huella (D-81). Se comparte con el menú del
 * celular, o se copia donde no lo hay.
 */
function LinkDeInvitacion({ invitacion }: { invitacion: InvitacionGenerada }) {
  const link = `${window.location.origin}/invitacion/${invitacion.codigo}`
  const [aviso, setAviso] = useState<string>()

  async function compartir() {
    try {
      if (navigator.share) await navigator.share({ title: 'Invitación al estudio en Tato', url: link })
      else {
        await navigator.clipboard.writeText(link)
        setAviso('Link copiado')
      }
    } catch (error) {
      // Cerrar el menú de compartir sin elegir nada no es una falla.
      if (!(error instanceof DOMException && error.name === 'AbortError')) setAviso('No se pudo compartir')
    }
  }

  return (
    <section aria-labelledby="invitacion-titulo" className="flex flex-col gap-2 rounded-xl border p-4">
      <h2 id="invitacion-titulo" className="font-medium">
        Link de invitación
      </h2>
      <p className="font-mono text-sm break-all">{link}</p>
      <p className="text-sm text-muted-foreground">
        Vence el {fechaYHora(invitacion.venceEn)}. Se ve solo ahora: si lo perdés, generá otro.
      </p>
      <Button type="button" className="self-start" onClick={() => void compartir()}>
        Compartir el link
      </Button>
      <p role="status" className="text-sm text-muted-foreground">
        {aviso}
      </p>
    </section>
  )
}
