import { z } from 'zod'

// Zod prueba si puede usar `new Function` al crear cada esquema, y la CSP de Caddy lo anota como un error en la consola.
// Va en su propio módulo, importado primero: los esquemas se crean al importar las pantallas.
z.config({ jitless: true })
