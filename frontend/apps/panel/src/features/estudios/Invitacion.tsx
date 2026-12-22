import { useQuery } from '@tanstack/react-query'
import { aceptarInvitacion, verInvitacion } from '@tato/api-client'
import { useState } from 'react'
import { useNavigate, useParams } from 'react-router'
import { AvisoDeError } from '@/components/AvisoDeError'
import { useAvisos } from '@/components/useAvisos'
import { Button } from '@/components/ui/button'
import { fechaYHora } from '@/lib/fechas'

/**
 * El link de invitación de un estudio (D-78, RN-BLG-16), abierto con la sesión iniciada. Muestra de qué estudio es y
 * hasta cuándo sirve, sin usarlo, y con «Sumarme» la cuenta del tatuador pasa a estar en el estudio. Si el link ya no
 * sirve, o la cuenta es de un estudio, muestra el motivo de la API.
 */
export function Invitacion() {
  const { codigo = '' } = useParams()
  const navegar = useNavigate()
  const { aviso, intentar } = useAvisos()
  const [ocupado, setOcupado] = useState(false)
  // El código va en el cuerpo del pedido, no en la ruta de la API (D-81).
  const invitacion = useQuery({ queryKey: ['invitacion', codigo], queryFn: () => verInvitacion({ codigo }) })

  async function sumarme() {
    setOcupado(true)

    try {
      const sumado = await intentar(async () => {
        await aceptarInvitacion({ codigo })
        return true
      })
      if (sumado) await navegar('/estudios', { replace: true })
    } finally {
      setOcupado(false)
    }
  }

  return (
    <div className="mx-auto flex w-full max-w-2xl flex-col gap-4 p-4">
      <h1 className="text-xl font-semibold">Invitación</h1>

      {invitacion.isPending ? (
        <p>Cargando…</p>
      ) : invitacion.isError ? (
        <p>{invitacion.error.message}</p>
      ) : (
        <>
          <p>
            <strong>{invitacion.data.estudio}</strong> te invitó a sumarte como tatuador.
          </p>
          <p className="text-sm text-muted-foreground">
            Vence el {fechaYHora(invitacion.data.venceEn)}. Te podés ir cuando quieras, desde «Estudios».
          </p>

          {aviso && <AvisoDeError aviso={aviso} que="la invitación" recargar={() => void invitacion.refetch()} />}

          <Button type="button" className="self-start" disabled={ocupado} onClick={() => void sumarme()}>
            Sumarme a {invitacion.data.estudio}
          </Button>
        </>
      )}
    </div>
  )
}
