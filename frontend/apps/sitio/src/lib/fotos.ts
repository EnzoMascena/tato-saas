import { getLeerFotoDelSitioUrl, type TamanioFoto } from '@tato/api-client'

export const urlFoto = (id: string, tamanio: TamanioFoto) => getLeerFotoDelSitioUrl(id, tamanio)
