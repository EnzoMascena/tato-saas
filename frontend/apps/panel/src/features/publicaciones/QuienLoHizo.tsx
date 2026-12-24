import { TipoPublicacion, useListarTatuadores, type TatuadorDelTrabajo } from '@tato/api-client'
import { useSesion } from '@/features/sesion/sesion'

/**
 * El crédito de un trabajo del estudio (RN-BLG-15): una casilla por cada tatuador que está hoy en él. Es opcional. El que
 * ya lo tenía y dejó el estudio sigue en la lista: su crédito se mantiene hasta que alguien lo saque (D-78). No va en el
 * blog, ni en la cuenta de un tatuador, que hace todo lo de su página (D-79).
 */
export function QuienLoHizo({
  tipo,
  acreditados,
  elegidos,
  alCambiar,
}: {
  tipo: TipoPublicacion
  acreditados: TatuadorDelTrabajo[]
  elegidos: string[]
  alCambiar: (elegidos: string[]) => void
}) {
  const { data: usuario } = useSesion()
  const corresponde = tipo === TipoPublicacion.Trabajo && usuario?.esTatuador === false
  const { data: delEstudio, isError } = useListarTatuadores({ query: { enabled: corresponde } })

  if (!corresponde) return null
  // Lo ya elegido sigue en el formulario: guardar no lo borra.
  if (!delEstudio)
    return isError ? <p className="text-sm">No se pudieron cargar los tatuadores del estudio.</p> : null

  const seFueron = acreditados.filter((a) => delEstudio.every((t) => t.usuarioId !== a.usuarioId))
  const opciones = [
    ...delEstudio.map((t) => ({ id: t.usuarioId, nombre: t.nombre })),
    ...seFueron.map((t) => ({ id: t.usuarioId, nombre: `${t.nombre} (ya no está en el estudio)` })),
  ]

  if (opciones.length === 0) return null

  return (
    <fieldset aria-describedby="quien-lo-hizo-ayuda" className="flex flex-col">
      <legend className="text-sm font-medium">¿Quién lo hizo? (opcional)</legend>
      {opciones.map(({ id, nombre }) => (
        <label key={id} className="flex min-h-11 items-center gap-3">
          <input
            type="checkbox"
            className="size-6 shrink-0"
            checked={elegidos.includes(id)}
            onChange={(e) => alCambiar(e.target.checked ? [...elegidos, id].sort() : elegidos.filter((otro) => otro !== id))}
          />
          <span className="min-w-0 break-words">{nombre}</span>
        </label>
      ))}
      <p id="quien-lo-hizo-ayuda" className="text-sm text-muted-foreground">
        En el sitio aparecen los que tienen su página visible.
      </p>
    </fieldset>
  )
}
