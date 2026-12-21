import { zodResolver } from '@hookform/resolvers/zod'
import { useEffect, type ReactNode } from 'react'
import { useForm, useWatch } from 'react-hook-form'
import { z } from 'zod'
import { BotonesFormato } from '@/components/BotonesFormato'
import { Button } from '@/components/ui/button'
import { Input } from '@/components/ui/input'
import { Label } from '@/components/ui/label'
import { Textarea } from '@/components/ui/textarea'

// Los mismos límites que el dominio (PaginaPublica). Instagram y WhatsApp los valida y normaliza la API, que acepta el
// usuario con o sin @ y el número con espacios o guiones: si algo no sirve, se muestra su mensaje.
const MAX_NOMBRE = 100
const MAX_BIO = 150
const MAX_SOBRE = 2200
const MAX_UBICACION = 200
const MAX_HORARIOS = 300
const MAX_LINK_MAPA = 500

const hasta = (maximo: number, que: string) => z.string().max(maximo, `${que} no puede pasar de ${maximo} caracteres.`)

const esquema = z.object({
  nombre: z.string().trim().min(1, 'Escribí el nombre.').max(MAX_NOMBRE, `El nombre no puede pasar de ${MAX_NOMBRE} caracteres.`),
  bio: hasta(MAX_BIO, 'La bio'),
  instagram: z.string(),
  whatsApp: z.string(),
  sobre: hasta(MAX_SOBRE, 'Este texto'),
  ubicacion: hasta(MAX_UBICACION, 'La ubicación'),
  horarios: hasta(MAX_HORARIOS, 'Los horarios'),
  // Que señale un lugar lo controla la API, que sigue el link hasta Google (RN-BLG-19).
  linkMapa: hasta(MAX_LINK_MAPA, 'El link'),
})

export type ValoresPagina = z.infer<typeof esquema>

/**
 * Los datos que se escriben de una página (doc 07, 8): nombre, bio, Instagram, WhatsApp, el texto de «Sobre», la ubicación
 * y los horarios, en todas las páginas (D-73). Con conMapa, también el link de Google Maps: se carga al editarla, porque
 * el alta no lo recibe.
 *
 * alGuardar devuelve true si la API aceptó el cambio; entonces lo guardado pasa a ser el valor «limpio» del formulario.
 * alCambiarSucio avisa cada vez que hay (o deja de haber) cambios sin guardar.
 */
export function FormularioPagina({
  delEstudio,
  conMapa = false,
  valores,
  etiquetaGuardar,
  ocupado,
  alGuardar,
  alCambiarSucio,
}: {
  delEstudio: boolean
  conMapa?: boolean
  valores: ValoresPagina
  etiquetaGuardar: string
  ocupado: boolean
  alGuardar: (valores: ValoresPagina) => Promise<boolean>
  alCambiarSucio: (sucio: boolean) => void
}) {
  const {
    register,
    handleSubmit,
    control,
    reset,
    setValue,
    formState: { errors, isDirty, isSubmitting },
  } = useForm({ resolver: zodResolver(esquema), defaultValues: valores })

  useEffect(() => alCambiarSucio(isDirty), [isDirty, alCambiarSucio])

  const largoBio = useWatch({ control, name: 'bio' }).length
  const largoSobre = useWatch({ control, name: 'sobre' }).length

  async function guardar(datos: ValoresPagina) {
    // La API recorta los textos: se mandan y se guardan ya recortados.
    const guardados = Object.fromEntries(
      Object.entries(datos).map(([campo, texto]) => [campo, texto.trim()]),
    ) as ValoresPagina

    if (await alGuardar(guardados)) reset(guardados)
  }

  const campo = (nombre: keyof ValoresPagina, conAyuda = false) => ({
    id: nombre,
    'aria-invalid': errors[nombre] ? true : undefined,
    'aria-describedby':
      [conAyuda && `${nombre}-ayuda`, errors[nombre] && `${nombre}-error`].filter(Boolean).join(' ') || undefined,
    ...register(nombre),
  })

  // Los textos largos llevan negrita y cursiva (D-72); el nombre, los contactos y la ubicación, no.
  const formatear = (nombre: 'bio' | 'sobre' | 'horarios') => (texto: string) =>
    setValue(nombre, texto, { shouldDirty: true })

  return (
    <form noValidate className="flex flex-col gap-4" onSubmit={handleSubmit(guardar)}>
      <Campo id="nombre" etiqueta="Nombre" error={errors.nombre?.message}>
        <Input {...campo('nombre')} />
      </Campo>

      <Campo
        id="bio"
        etiqueta="Bio"
        error={errors.bio?.message}
        largo={largoBio}
        maximo={MAX_BIO}
        alFormatear={formatear('bio')}
      >
        <Textarea rows={3} {...campo('bio')} />
      </Campo>

      <Campo id="instagram" etiqueta="Instagram" error={errors.instagram?.message}>
        <Input placeholder="@usuario" autoCapitalize="none" {...campo('instagram')} />
      </Campo>

      <Campo id="whatsApp" etiqueta="WhatsApp" error={errors.whatsApp?.message}>
        <Input type="tel" inputMode="tel" placeholder="+54 9 221 555-0000" {...campo('whatsApp')} />
      </Campo>

      <Campo
        id="sobre"
        etiqueta={delEstudio ? 'Sobre nosotros' : 'Sobre mí'}
        error={errors.sobre?.message}
        largo={largoSobre}
        maximo={MAX_SOBRE}
        alFormatear={formatear('sobre')}
      >
        <Textarea rows={8} {...campo('sobre')} />
      </Campo>

      <Campo id="ubicacion" etiqueta="Ubicación" error={errors.ubicacion?.message}>
        <Input {...campo('ubicacion')} />
      </Campo>

      {conMapa && (
        <Campo
          id="linkMapa"
          etiqueta="Link de Google Maps"
          error={errors.linkMapa?.message}
          ayuda="En Google Maps, buscá el lugar, tocá Compartir y copiá el link. En el sitio se ve un mapa chico."
        >
          <Input
            type="url"
            inputMode="url"
            autoCapitalize="none"
            placeholder="https://maps.app.goo.gl/…"
            {...campo('linkMapa', true)}
          />
        </Campo>
      )}

      <Campo id="horarios" etiqueta="Horarios" error={errors.horarios?.message} alFormatear={formatear('horarios')}>
        <Textarea rows={3} {...campo('horarios')} />
      </Campo>

      <Button type="submit" disabled={ocupado || isSubmitting}>
        {isSubmitting ? 'Guardando…' : etiquetaGuardar}
      </Button>
    </form>
  )
}

/**
 * Un campo con su etiqueta, su error, una ayuda si la tiene y, si tiene un máximo, un contador. Con alFormatear, suma los
 * botones de negrita y cursiva (D-72).
 */
function Campo({
  id,
  etiqueta,
  error,
  ayuda,
  largo,
  maximo,
  alFormatear,
  children,
}: {
  id: string
  etiqueta: string
  error?: string
  ayuda?: string
  largo?: number
  maximo?: number
  alFormatear?: (texto: string) => void
  children: ReactNode
}) {
  return (
    <div className="flex flex-col gap-2">
      <div className="flex items-end justify-between gap-2">
        <Label htmlFor={id}>{etiqueta}</Label>
        {alFormatear && <BotonesFormato idCampo={id} etiqueta={etiqueta} alCambiar={alFormatear} />}
      </div>
      {children}
      {ayuda && (
        <p id={`${id}-ayuda`} className="text-sm text-muted-foreground">
          {ayuda}
        </p>
      )}
      {maximo !== undefined && largo !== undefined && (
        <p className={`text-right text-sm ${largo > maximo ? 'text-destructive' : 'text-muted-foreground'}`}>
          {largo} / {maximo}
        </p>
      )}
      {error && (
        <p id={`${id}-error`} className="text-sm text-destructive">
          {error}
        </p>
      )}
    </div>
  )
}
