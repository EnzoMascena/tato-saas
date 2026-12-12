import { QueryClientProvider } from '@tanstack/react-query'
import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { createBrowserRouter } from 'react-router'
import { RouterProvider } from 'react-router/dom'
import { z } from 'zod'
import { rutas } from './App.tsx'
import './index.css'
import { crearClienteQuery } from './features/sesion/sesion'

// Zod prueba si puede usar `new Function` y la CSP de Caddy se lo bloquea. Zod sigue igual, pero el navegador anota la
// prueba como un error en la consola. Sin JIT no hace esa prueba.
z.config({ jitless: true })

const router = createBrowserRouter(rutas)

createRoot(document.getElementById('root')!).render(
  <StrictMode>
    <QueryClientProvider client={crearClienteQuery()}>
      <RouterProvider router={router} />
    </QueryClientProvider>
  </StrictMode>,
)
