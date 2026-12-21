# Documento 08 · Despliegue

Cómo se levanta Tato con Docker Compose, cómo se hacen y se restauran los backups, y qué cambia cuando haya un servidor.

| Versión | Fecha | Estado | Relacionados |
| --- | --- | --- | --- |
| 1.8 | 21 de diciembre de 2026 | Vigente mientras dure D-61 | Docs 05, 06, 07 y 09 |

> **Por ahora, todo en la PC (D-61).** Hasta que la app sea vendible y el estudio piloto la haya probado, no hay servidor ni dominio: el compose corre en la PC del desarrollador y el estudio piloto prueba con un túnel temporal. La sección 10 dice qué cambia al reabrir P-18.

---

## 1. Qué hay

Todo está en `deploy/` y se corre desde esa carpeta.

| Servicio | Qué hace |
| --- | --- |
| `sql` | SQL Server 2025 Express, con la base `Tato`. No expone el puerto 1433 |
| `api` | La API, con el login `tato`, dueño solo de su base: nunca entra como `sa` |
| `caddy` | HTTPS, HSTS y cabeceras de seguridad. Sirve el panel en `panel.<DOMINIO>` y el sitio en `<DOMINIO>`, y a los dos les pasa `/api` a la API |
| `tunel` y `tunel-sitio` | Los túneles del estudio piloto (D-61): uno para el panel y otro para el sitio. Solo arrancan con `--profile tunel` |
| `migraciones`, `sqlcmd`, `rclone` | Herramientas: no arrancan con `up`, se corren con `docker compose run --rm` |

| Volumen | Qué guarda |
| --- | --- |
| `tato_sql` | La base y sus backups, en `/var/opt/mssql/backup` |
| `tato_fotos` | Las fotos |
| `tato_claves` | Las claves que cifran la cookie de sesión (D-62): si se pierden, se cierran todas las sesiones |
| `tato_caddy` | Los certificados de Caddy |

Los secretos van en `deploy/.env`, que git ignora. La referencia es `deploy/.env.example`.

---

## 2. Requisitos

- Docker Desktop abierto. El compose necesita unos 2 GB de RAM más, por el segundo SQL Server.
- Git Bash. Al abrirlo, antes de los comandos de esta guía, corré `export MSYS_NO_PATHCONV=1`: si no, convierte rutas como `/sql/inicial.sql` en rutas de Windows. `backup.sh` y `restaurar.sh` ya lo hacen solos.
- El contenedor `tato-sql` de desarrollo es otra cosa: el compose no lo toca.

---

## 3. La primera vez

1. Copiá `.env.example` a `.env` y completá las dos contraseñas y `CARPETA_COPIA`: una carpeta en otro disco, por ejemplo `E:/tato-copia`.
2. Levantá SQL Server y creá la base y el login. Si `sqlcmd` dice que no se puede conectar, SQL todavía está arrancando: esperá unos segundos y repetí.

   ```bash
   cd /c/dev/tato-saas/deploy
   docker compose up -d sql
   docker compose run --rm sqlcmd -i /sql/inicial.sql
   ```

3. Aplicá las migraciones (D-63) y levantá el resto:

   ```bash
   docker compose run --rm --build migraciones
   docker compose up -d --build
   ```

4. Hacé que Windows confíe en la autoridad de Caddy, que firma los certificados de `localhost` y `panel.localhost`. Windows pide confirmar: «Sí». Después cerrá el navegador del todo y volvé a abrirlo.

   ```bash
   docker compose cp caddy:/data/caddy/pki/authorities/local/root.crt ./caddy-raiz.crt
   certutil -user -addstore Root caddy-raiz.crt
   rm caddy-raiz.crt
   ```

   No alcanza con entrar igual desde «Configuración avanzada»: el navegador acepta ese certificado puntual, y Caddy lo renueva cada 12 horas. Con el nuevo, el panel no llega a la API (`ERR_CERT_AUTHORITY_INVALID` en la consola) y no guarda nada. Si borrás el volumen `tato_caddy`, Caddy arma otra autoridad: repetí este paso.
5. Comprobá que `https://panel.localhost/api/salud` responda `Healthy`, sin el aviso de «No es seguro».
6. Creá el estudio y las cuentas. **Antes, confirmá con el estudio cómo se escribe su nombre:** de ahí sale la dirección de su página, que después no conviene cambiar (RN-BLG-07). `alta-usuario` y `alta-tatuador` piden la contraseña: si dice «the input device is not a TTY», anteponé `winpty`.

   ```bash
   docker compose exec api dotnet Tato.Api.dll alta-estudio
   docker compose exec api dotnet Tato.Api.dll alta-usuario    # las cuentas del estudio
   docker compose exec api dotnet Tato.Api.dll alta-tatuador   # la de un tatuador, con su propia página (D-79)
   ```

7. Hacé el primer backup completo: con él empieza la cadena de los del registro.

   ```bash
   ./backup.sh completo
   ```

8. Programá los backups (sección 6).

---

## 4. Usarlo en la PC

- **Atajos:** `deploy/tato.sh`, en Git Bash y desde cualquier carpeta, muestra la lista: `up`, `stop`, `estado`, `logs`, `tuneles`, `tuneles-off`, `links`, `actualizar`, `backup` y `admin <comando>`. Abajo están los comandos que corre cada uno. A propósito, no hay un atajo para borrar los volúmenes.
- El panel: `https://panel.localhost`.
- El sitio: `https://localhost/<dirección de la página>`.
- Levantar y apagar: `docker compose up -d` y `docker compose stop`. `docker compose down` borra los contenedores pero no los volúmenes. **Nunca uses `down -v`:** borra la base, las fotos y las claves.
- Ver qué pasa: `docker compose ps` y `docker compose logs api --tail 100`.
- Administrar las cuentas (D-76): `docker compose exec api dotnet Tato.Api.dll <comando>`, con `listar-estudios`, `editar-estudio`, `listar-usuarios`, `editar-usuario`, `cambiar-contrasenia`, `suspender-usuario` y `reactivar-usuario` (D-69). Qué hace cada uno está en el README («Backend»). Con el atajo: `deploy/tato.sh admin <comando>`. `cambiar-contrasenia` pide la contraseña: si dice «the input device is not a TTY», anteponé `winpty` (con el atajo, `winpty sh deploy/tato.sh admin <comando>`).

---

## 5. Los túneles para el estudio piloto (D-61)

Son dos: uno para el panel y otro para el sitio. En una sola dirección, las rutas del sitio (`/<dirección de la página>`) y las del panel (`/publicaciones`, `/mi-pagina`) se pisarían.

```bash
docker compose --profile tunel up -d tunel tunel-sitio
docker compose logs tunel | grep trycloudflare.com
docker compose logs tunel-sitio | grep trycloudflare.com
```

Las dos últimas líneas muestran las direcciones, `https://<palabras-al-azar>.trycloudflare.com`: la de `tunel` es la del panel, y la de `tunel-sitio`, la del sitio. Los logs guardan también las de arranques anteriores, que ya no andan: la buena es la última. `deploy/tato.sh tuneles` los prende y muestra solo las nuevas, y `deploy/tato.sh links` las vuelve a mostrar. En el celular, el sitio se abre con la dirección del sitio más `/<dirección de la página>`. Tené en cuenta que:

- Cambian cada vez que se levantan los túneles, y solo andan con la PC prendida y Docker abierto.
- Son públicas, aunque difíciles de adivinar. El panel pide iniciar sesión, igual que siempre. Un Quick Tunnel no permite restringir el acceso por mail.
- En el panel, el link de «Dirección» apunta a `localhost`, no al túnel: para verla desde el celular, usá la dirección del sitio.
- Se apagan con `docker compose --profile tunel stop tunel tunel-sitio`. Conviene apagarlos cuando no se usan.
- Si los logs dicen `status 429`, Cloudflare está limitando la creación de túneles sin cuenta: esperá unos minutos y corré `docker compose --profile tunel restart tunel tunel-sitio`.

---

## 6. Backups (D-64)

- **Completo:** una vez por día. **Del registro:** cada hora. La base está en modelo de recuperación completo, así que como máximo se pierde una hora de datos (D-44).
- Quedan en el volumen de SQL Server, que guarda los de los últimos 7 días. Además, `backup.sh` copia los backups, las fotos y las claves a `CARPETA_COPIA`, donde nunca se borra nada.
- Las claves de la copia permiten abrir sesiones: `CARPETA_COPIA` es tan privada como el `.env`.

Para programarlos en el Programador de tareas de Windows, corré esto una vez en PowerShell, con tu usuario:

```powershell
$bash = "C:\Program Files\Git\bin\bash.exe"
Register-ScheduledTask -TaskName "Tato - backup completo" `
  -Trigger (New-ScheduledTaskTrigger -Daily -At 1am) `
  -Action (New-ScheduledTaskAction -Execute $bash -Argument "/c/dev/tato-saas/deploy/backup.sh completo")
Register-ScheduledTask -TaskName "Tato - backup del registro" `
  -Trigger (New-ScheduledTaskTrigger -Once -At (Get-Date).Date -RepetitionInterval (New-TimeSpan -Hours 1)) `
  -Action (New-ScheduledTaskAction -Execute $bash -Argument "/c/dev/tato-saas/deploy/backup.sh registro")
```

Corren solo con la PC prendida, tu sesión iniciada y Docker abierto, y cada vez abren una ventana unos segundos. Si la PC estuvo apagada, el backup siguiente se pone al día.

---

## 7. Restaurar

Desde los backups del volumen:

```bash
docker compose stop api
docker compose exec sql ls /var/opt/mssql/backup     # elegí el completo
./restaurar.sh Tato-AAAAMMDD-HHMMSS-completo.bak
docker compose start api
```

`restaurar.sh` aplica el completo y todos los del registro que le siguen, en orden, y vuelve a asociar el login `tato`. Pisa la base actual.

Si se perdieron los volúmenes, primero hay que traer los archivos desde la copia. Las fotos y las claves se copian con el usuario de la API (1654), para que pueda seguir escribiendo:

```bash
docker compose up -d sql
docker compose run --rm -v tato_sql:/destino rclone copy /copia/sql /destino/backup
docker compose run --rm --user 1654 -v tato_fotos:/destino rclone copy /copia/fotos /destino
docker compose run --rm --user 1654 -v tato_claves:/destino rclone copy /copia/claves /destino
```

Después, `restaurar.sh` como arriba. Si en la base todavía no existe el login `tato`, corré antes `inicial.sql` (sección 3). La restauración desde el volumen se probó el 11/12/2026, con un completo y uno del registro. Conviene repetir la prueba cada tanto.

---

## 8. Actualizar a una versión nueva

```bash
git pull
./backup.sh completo
docker compose build --pull
docker compose run --rm --build migraciones    # build no construye los servicios con perfil, como este
docker compose up -d
```

Después del `git pull`, `deploy/tato.sh actualizar` hace los otros cuatro pasos. Después, `/api/salud` tiene que responder `Healthy`. Si la versión nueva falla:
- Volvé a la anterior con `git checkout <commit>`, `docker compose build` y `docker compose up -d`.
- Si fue la migración la que dejó mal los datos, restaurá el backup que hiciste antes (sección 7).

---

## 9. Si algo falla

| Qué pasa | Dónde mirar |
| --- | --- |
| `/api/salud` responde `503` | La API no llega a la base: `docker compose logs sql`. ¿Arrancó SQL Server? ¿La contraseña de `tato` coincide con la del `.env`? |
| El panel da `502` | La API está caída: `docker compose logs api --tail 100` |
| El panel abre, pero todo pedido a `/api` da `400` | Un host que la API no acepta (`AllowedHosts`): revisá `DOMINIO` en el `.env` |
| El login no anda | La sesión solo viaja por HTTPS: entrá por `https://` |
| `sqlcmd` no se conecta al principio | SQL Server todavía está arrancando: esperá unos segundos |
| Se llena el disco | `docker system df`. Los backups del volumen se borran a los 7 días; los de `CARPETA_COPIA`, nunca |

---

## 10. Cuando se reabra P-18

El compose es el mismo. Esto es lo que cambia:

1. **El servidor:** actualizaciones automáticas, un usuario que no sea root, SSH solo con clave, y Docker con `curl -fsSL https://get.docker.com | sh`.
2. **El firewall del proveedor, fuera del servidor:** SSH, y el 443 solo desde los rangos de Cloudflare (los mismos del `Caddyfile`). Tiene que ser el del proveedor, porque Docker abre los puertos publicados por encima de `ufw`. Para salir, la API necesita HTTPS hacia `maps.app.goo.gl` y `google.com`: sigue los links de Google Maps al guardar una página (D-73).
3. **Cloudflare:**
   - DNS del dominio y de `panel`, con proxy.
   - SSL «Full (strict)» con un certificado de origen para el dominio y `*.<dominio>`. Va en `deploy/certs/origen.pem` y `origen.key`, que git ignora, con permisos solo para el dueño.
   - «Always Use HTTPS».
   - Que mande el país de cada visitante (encabezado `CF-IPCountry`, opción «IP Geolocation»): de ahí sale el de las visitas (D-77). Con los túneles ya llega.
   - Que la protección contra bots no bloquee a `facebookexternalhit`, `Facebot` y `WhatsApp`, que arman las vistas previas: en el plan gratis, «Bot Fight Mode» apagado.
4. **El `.env`:**
   - `DOMINIO`, con el dominio;
   - `TLS=/certs/origen.pem /certs/origen.key`;
   - una copia fuera del servidor: un bucket S3 en lugar de `CARPETA_COPIA`, que rclone ya soporta pero el compose todavía no.
5. **Los backups, con cron, en UTC:** `0 4 * * * …/backup.sh completo` y `15 * * * * …/backup.sh registro`.
6. **Un monitor externo**, por ejemplo cada 5 minutos, a `https://<dominio>/api/salud` (D-44).
7. **Fin de los túneles:** sacar `*.trycloudflare.com` de `AllowedHosts`, los servicios `tunel` y `tunel-sitio`, y los dos sitios de los túneles del `Caddyfile`.

---

## Historial de versiones

| Versión | Fecha | Cambios |
| --- | --- | --- |
| 1.0 | 11/12/2026 | Primera versión: el compose en la PC (D-61), la primera vez, el túnel del estudio piloto, los backups programados en Windows (D-64), cómo restaurar y actualizar, y qué cambia al reabrir P-18. |
| 1.1 | 12/12/2026 | La primera vez: Windows tiene que confiar en la autoridad de Caddy. Entrar igual desde el aviso deja de servir cuando Caddy renueva el certificado, cada 12 horas. |
| 1.3 | 12/12/2026 | Un segundo túnel, para el sitio: el estudio piloto lo puede ver desde el celular. |
| 1.2 | 12/12/2026 | Caddy sirve también el sitio público, en `https://localhost`. |
| 1.4 | 17/12/2026 | Los comandos para administrar las cuentas (D-76) y la suspensión (D-69), en «Usarlo en la PC». |
| 1.5 | 20/12/2026 | Los atajos de `deploy/tato.sh`, en «Usarlo en la PC» y en los túneles. |
| 1.6 | 20/12/2026 | Al reabrir P-18, la salida a Google que necesita la API para los links de Google Maps (D-73). |
| 1.7 | 21/12/2026 | Al reabrir P-18, el país de las visitas, que manda Cloudflare (D-77). |
| 1.8 | 21/12/2026 | `alta-tatuador`, para las cuentas de los tatuadores (D-79). |
