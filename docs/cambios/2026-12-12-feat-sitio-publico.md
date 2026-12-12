# El sitio público, según el wireframe

12/12/2026 · rama `feat/sitio-publico` · PR: #28 · Usa [D-43, D-52, D-53 y D-56](../05_Decisiones_Glosario_y_Pendientes.md), RN-BLG-01 y RN-BLG-13

## Por qué

Era lo que faltaba para ver lo que se carga en el panel: `apps/sitio` todavía era la plantilla de Vite.

## Qué cambia y dónde

- **`docs/wireframes/sitio/`:** separado en `celular/` y `escritorio/`, con las pantallas del escritorio.
- **`frontend/apps/sitio/`:** mismo stack y tema que el panel. `features/pagina` (encabezado, pestañas y «Sobre») y `features/publicaciones` (grilla, blog, detalle). Rutas: `/{direccion}`, `/{direccion}/blog`, `/{direccion}/sobre` y `/{direccion}/publicaciones/{id}`.
- Las fotos se deslizan con `scroll-snap`, con flechas en el escritorio. «Compartir» usa el menú del celular y, si no está, copia el link.
- **API:** la lista pública suma `destacada`, para el alfiler de las fijadas.
- **Compose:** la imagen de Caddy lleva el panel y el sitio. El dominio principal sirve el sitio y su `/api`.

## Cómo probarlo

- `cd frontend && pnpm test`, y `cd backend && dotnet test` con Docker.
- Con el compose (doc 08): cargar y mostrar una página desde `https://panel.localhost`, publicar un trabajo y una entrada, y abrir `https://localhost/<dirección>` en el celular y en el escritorio.

## Riesgos y deuda

- Sin diseño visual: en grises, como el wireframe.
- En «Sobre nosotros», las tarjetas de los artistas muestran foto y nombre (doc 07, 7.4), no el Instagram que dibuja el wireframe.
- Falta probarlo en celulares de verdad.

## Fuera de alcance

- Las vistas previas (Open Graph) y el sitemap: el próximo bloque.
- La portada de la raíz del dominio y ver el sitio por el túnel, que hoy muestra solo el panel.
