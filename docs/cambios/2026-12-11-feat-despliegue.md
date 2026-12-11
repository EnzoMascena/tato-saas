# Docker Compose con la API, el panel y Caddy, backups y túnel, en la PC

11/12/2026 · rama `feat/despliegue` · PR: #23 · Decisiones: [D-63 y D-64](../05_Decisiones_Glosario_y_Pendientes.md), sobre D-61 y D-62

## Por qué

Es el bloque 4: dejar el sistema listo para producción. Por D-61 corre en la PC, pero con el mismo compose que después va a un servidor, para que los problemas de producción (proxy, HTTPS, backups) aparezcan temprano. El estudio piloto lo prueba desde el celular con un túnel.

## Qué cambia y dónde

- **`backend/Dockerfile`:**
  - Usa la imagen completa de ASP.NET, no la chiseled, porque `Estudio` usa zonas horarias (tzdata) y NetVips y SqlClient necesitan bibliotecas nativas. Se verificaron las tres dentro de la imagen.
  - Corre sin root. Las carpetas de los volúmenes son del usuario de la app.
  - El target `migraciones` arma el bundle de EF Core.
- **`frontend/apps/panel/Dockerfile`:** compila el panel con Node 24 y pnpm, y lo sirve Caddy.
- **`deploy/compose.yaml`:**
  - SQL Server 2025 Express (sin exponer el 1433), la API y Caddy.
  - El túnel, que solo arranca con `--profile tunel`.
  - Las herramientas `migraciones`, `sqlcmd` y `rclone`, que no arrancan con `up`.
  - La red interna es `172.30.0.0/24`. Docker asigna las IP automáticas en la mitad de abajo, y la de arriba queda para las fijas, como la del túnel.
- **`deploy/Caddyfile`:**
  - HSTS, cabeceras de seguridad y CSP del panel.
  - La IP real sale de `CF-Connecting-IP`, solo si el pedido viene de Cloudflare o del túnel.
  - `X-Forwarded-Proto: https` siempre, porque el túnel llega por HTTP pero el celular lo ve por HTTPS.
  - Un sitio para `*.trycloudflare.com`.
- **`deploy/sql/inicial.sql`:** crea la base en modelo de recuperación completo y el login `tato`, dueño solo de su base. La API nunca entra como `sa`.
- **`deploy/backup.sh` y `deploy/restaurar.sh`:** andan igual en Linux y en Git Bash, porque apagan la conversión de rutas de Windows.
- **`docs/08_Despliegue.md`:** la guía para usarlo.

## Decisiones

- D-63: las migraciones se aplican con un bundle, a mano, antes de cada versión, y nunca al arrancar la API. Se descartó el script idempotente.
- D-64: un backup completo por día y uno del registro por hora, con copia fuera de los volúmenes. Por D-61, la copia va a una carpeta de otro disco; se descartó un bucket (B2 o R2) hasta reabrir P-18.
- `sqlcmd` corre en `mcr.microsoft.com/mssql-tools`, porque la imagen de SQL Server 2025 no lo trae.

## Cómo probarlo

Seguí la sección 3 del doc 08. Esto es lo que se probó el 11/12/2026 en la PC:
- iniciar sesión en `https://panel.localhost` y subir una foto;
- la sesión sigue viva después de `docker compose restart api`;
- un backup completo, un cambio, uno del registro y la restauración: el cambio vuelve;
- la copia a la carpeta de otro disco;
- la IP real a través de Caddy: el sexto login de un visitante da 429 y el de otro no;
- el túnel, simulando `cloudflared` dentro de la red de Docker.

## Riesgos y deuda

- El Quick Tunnel no se pudo probar a través de Cloudflare, que respondió 429. Del lado nuestro anda.
- Los rangos de IP de Cloudflare quedaron fijos en el `Caddyfile`: si cambian, hay que actualizarlos.
- La CSP del panel permite estilos en línea (`'unsafe-inline'`), que necesitan los componentes.
- La copia de los backups está en la misma PC. Las tareas programadas solo corren con la sesión iniciada y Docker abierto.
- Al reabrir P-18 hay que sacar el túnel: el servicio, el sitio del `Caddyfile` y `*.trycloudflare.com` de `AllowedHosts` (doc 08, sección 10).

## Fuera de alcance

- El servidor, Cloudflare (DNS y SSL), el bucket y el monitor externo: van al reabrir P-18.
