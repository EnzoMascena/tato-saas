# El sitio por el túnel

12/12/2026 · rama `feat/tunel-sitio` · PR: #33 · Usa [D-61](../05_Decisiones_Glosario_y_Pendientes.md)

## Por qué

El túnel temporal mostraba solo el panel: el sitio no se podía abrir desde un celular de verdad. Hace falta para probarlo en celulares y, después, para que WhatsApp e Instagram lean las vistas previas.

## Qué cambia y dónde

- **`deploy/compose.yaml`:** un segundo túnel, `tunel-sitio`, con su IP fija (172.30.0.201). Llega a Caddy por el puerto 8081.
- **`deploy/Caddyfile`:** el puerto 8081 sirve el sitio y su `/api`. Los dos túneles llegan como `*.trycloudflare.com`, así que Caddy los distingue por el puerto. La IP nueva se suma a las de confianza, para leer la IP real del visitante.
- **Doc 08, sección 5:** cómo levantar los dos túneles y cuál dirección es cuál.

## Decisiones

- Dos túneles y no uno: en una sola dirección, las rutas del sitio y las del panel se pisarían.

## Cómo probarlo

- `docker compose --profile tunel up -d tunel tunel-sitio` y las direcciones con `docker compose logs`, como dice el doc 08.
- Desde el celular: la dirección del sitio más `/<dirección de la página>` muestra la página; la del panel pide iniciar sesión.
- Se probó el 12/12/2026 con las dos direcciones reales: el sitio y su API responden, el panel sin sesión da 401 y cada túnel sirve solo su app.

## Riesgos y deuda

- Las direcciones cambian cada vez que se levantan los túneles.
- En el panel, el link de «Dirección» apunta a `localhost`, no al túnel.
