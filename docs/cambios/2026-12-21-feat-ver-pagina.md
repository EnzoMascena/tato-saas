# «Ver página»

21/12/2026 · rama `feat/ver-pagina` · PR: #45 · Decisión: [D-80](../05_Decisiones_Glosario_y_Pendientes.md) y RN-BLG-14

## Por qué

Quien carga el contenido quiere ver cómo quedó su página, y desde el panel no había cómo: tenía que escribir la dirección. Y al mirarla sumaba visitas a un número que es público (D-74). El doc 07 pedía, además, ver cada publicación en el sitio desde su pantalla.

## Qué cambia y dónde

- **Sitio** (`lib/visitas.ts`): si se abre con `?de=panel`, guarda la hora en el navegador, borra la marca de la dirección y, durante una hora, no cuenta ninguna visita. Se marca el navegador, no la IP.
- **Panel:**
  - `components/LinkAlSitio.tsx`: abre una ruta del sitio en otra pestaña. El `href` va limpio, y la marca se suma solo al tocarlo: lo que se copia manteniéndolo apretado cuenta al compartirlo. Sin `VITE_URL_SITIO`, no aparece.
  - **Ver página**, en la barra de las secciones (`MarcoDelPanel`), y **Verla en el sitio**, en «Publicar» (`AccionesPublicacion`). Los dos aparecen solo si la página se ve en el sitio, y el segundo, además, si la publicación está publicada.
  - `usePaginaDeLaCuenta` reemplaza a `useFotoDePerfil`: es la misma consulta, que ahora devuelve la página entera. La invalidan la foto, mostrar u ocultar la página y cambiarle la dirección.
  - `lib/sitio.ts`: la dirección base del sitio, que antes armaba `DireccionPagina`.
- La API no cambia.

## Decisiones

- Suma [D-80](../05_Decisiones_Glosario_y_Pendientes.md), que amplía D-74 y D-77, y actualiza RN-BLG-14.
- Descartados: marcar la IP, que comparte el WiFi del estudio, cambia con los datos y D-77 no guarda; y que, con la página oculta, el botón lleve a «Mi página».

## Cómo probarlo

- `pnpm test`, desde `frontend/`. Los que importan: `visitas.test.tsx` en el sitio y, en el panel, `MarcoDelPanel.test.tsx`, `AccionesPublicacion.test.tsx`, y los de mostrar, ocultar y cambiar la dirección en `EdicionPagina.test.tsx` y `DireccionPagina.test.tsx`.
- A mano, con el compose (`deploy/tato.sh actualizar`): en `https://panel.localhost`, con una página visible, tocá **Ver página**. Se abre `https://localhost/<dirección>` sin `?de=panel`. Abrí unas publicaciones: `SELECT COUNT(*) FROM Visitas` no cambia. Copiá la dirección y abrila en una ventana de incógnito: esa visita sí cuenta.
- Con `pnpm dev`, poné en `apps/panel/.env.local` la dirección que muestra `pnpm dev:sitio`: sin ella, los botones no aparecen.

## Riesgos y deuda

- Si se entra escribiendo la dirección, o con «Abrir en una pestaña nueva» del menú del link, la visita cuenta, porque va sin la marca.
- Desde los túneles, el botón lleva a `https://localhost`, que en el celular no anda: el panel se compila con la dirección del compose. Se arregla con el dominio (P-18).
- Si el navegador no deja guardar nada, no se lo puede marcar, y las visitas cuentan como antes.
- La marca es del navegador: si alguien toca **Ver página** en una compu que después usa un cliente, durante esa hora el cliente tampoco cuenta.

## Fuera de alcance

- El Administrativo no ve los botones, porque la API no le da la página (D-51), como dice D-80. Si hace falta, que `MisPaginas` se la dé para leerla.
- Con la página oculta, decir en un trabajo publicado por qué no está **Verla en el sitio**.
