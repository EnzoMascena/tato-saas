const formato = new Intl.DateTimeFormat('es-AR', {
  day: '2-digit',
  month: '2-digit',
  year: 'numeric',
  timeZone: 'America/Argentina/Buenos_Aires',
})

/** dd/mm/aaaa, en la hora de Argentina (D-43). */
export const fecha = (iso: string) => formato.format(new Date(iso))
