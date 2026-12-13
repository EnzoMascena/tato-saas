# El panel en la computadora

12/12/2026 · rama `feat/panel-escritorio` · PR: #29 · Sin decisiones nuevas

## Por qué

El panel estaba pensado solo para el celular: en la computadora, la columna se estiraba a todo el ancho y las secciones quedaban abajo. Hacía falta dejarlo prolijo antes del diseño de alta fidelidad.

## Qué cambia y dónde

Todo en `frontend/apps/panel/src/`:
- **`MarcoDelPanel.tsx`:** la barra de arriba queda fija al bajar, con la foto y el nombre de quien entró y **Cerrar sesión** con borde. En la computadora lleva también las secciones, y el contenido va en una columna centrada de 960 px. En el celular, las secciones siguen abajo.
- **`features/paginas/useFotoDePerfil.ts`:** la foto de la barra es la de su página o, para un Dueño que no es artista, la del estudio. Usa su propia consulta: si compartiera la de «Mi página», la mantendría viva y «Mi página» dejaría de pedir la versión fresca al entrar. Cambiar la foto la actualiza.
- **`Publicaciones.tsx`:** las publicaciones, en grilla de tarjetas con la portada en 4:5. Los botones de «Nuevo» parten el texto en dos líneas si no entran, y en el celular los filtros ocupan todo el ancho.
- **`MiPagina.tsx`, `EditarPublicacion.tsx` e `Ingresar.tsx`:** formularios más angostos en la computadora.
- **`zodSinJit.ts`:** el JIT de Zod se apaga antes de crear los esquemas. Antes la CSP seguía anotando el error en la consola.

## Cómo probarlo

- `cd frontend && pnpm test`.
- Con el compose (doc 08): `docker compose up -d --build caddy` y abrir `https://panel.localhost` en la computadora y en el modo celular, a 390 px. Bajar hasta el final de «Mi página»: la barra se sigue viendo.

## Riesgos y deuda

- Sin diseño visual: llega con la alta fidelidad. Las capturas de `docs/wireframes/panel/` son el punto de partida.
