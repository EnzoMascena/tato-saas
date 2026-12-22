// shortcut: la hora de Argentina para todos (D-43); si hay estudios en otra zona, que yo traiga la del estudio.
const enArgentina = {
  timeZone: 'America/Argentina/Buenos_Aires',
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
} as const

const formatoFecha = new Intl.DateTimeFormat('es-AR', enArgentina)
const formatoFechaYHora = new Intl.DateTimeFormat('es-AR', { ...enArgentina, hour: '2-digit', minute: '2-digit', hourCycle: 'h23' })

/** dd/mm/aaaa, en la hora de Argentina (D-43). */
export const fecha = (iso: string) => formatoFecha.format(new Date(iso))

/** dd/mm/aaaa hh:mm, en 24 h y en la hora de Argentina (D-43). */
export const fechaYHora = (iso: string) => formatoFechaYHora.format(new Date(iso)).replace(',', '')
