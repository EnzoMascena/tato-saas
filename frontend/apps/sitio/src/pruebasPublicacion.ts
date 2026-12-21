export const publicacion = (id: string, titulo: string, cambios: object = {}) => ({
  id,
  titulo,
  publicadaEn: '2026-12-11T13:30:00+00:00',
  destacada: false,
  visitas: 0,
  extracto: null,
  portada: { id: `foto-${id}`, ancho: 800, alto: 1000 },
  ...cambios,
})

/** Una tanda de a una, para probar el «Ver más». */
export const lista = (items: object[], total: number, numeroPagina: number) => ({
  items,
  numeroPagina,
  tamanioPagina: 1,
  total,
})
