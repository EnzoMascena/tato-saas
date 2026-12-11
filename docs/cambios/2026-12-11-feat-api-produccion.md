# La API lista para correr detrás de un proxy

11/12/2026 · rama `feat/api-produccion` · PR: #22 · Decisión: [D-62](../05_Decisiones_Glosario_y_Pendientes.md)

## Por qué

Detrás de Caddy (y, al reabrir P-18, de Cloudflare), la API veía la IP y el esquema del proxy y no los del visitante. Eso tenía dos consecuencias: todos compartían el límite de 5 logins por minuto por IP, y el antiforgery, que exige HTTPS, fallaba porque entre Caddy y la API el tráfico va por HTTP. Además faltaban un health check para un monitor y claves de sesión que sobrevivan a los despliegues.

## Qué cambia y dónde

- **`.gitignore` en la raíz:** ignora los `.env`. Va antes de cualquier archivo con secretos, porque el repo es público.
- **La IP y el esquema reales** (`Program.cs`): `UseForwardedHeaders` es lo primero del pipeline, y solo les cree a las redes de `Proxy:RedesConocidas`. Si no, cualquiera elegiría su IP mandando `X-Forwarded-For`.
- **`GET /api/salud`** (`Comun/SaludBaseDeDatos.cs`): es público a propósito y solo responde `Healthy` o `Unhealthy`, según si la API llega a la base.
- **Las claves de Data Protection** (`Program.cs`), en `DataProtection:CarpetaClaves`. En Production es obligatoria: si falta, la API no arranca.

## Decisiones

- D-62: las claves van en una carpeta montada como volumen. Se descartó guardarlas en la base, que suma un paquete y una migración sin ganar nada con un solo servidor.
- Para el health check se descartó `AddDbContextCheck`, que suma un paquete por cinco líneas.

## Cómo probarlo

- `cd backend && dotnet test`, con Docker. `Api/ProxyTests.cs` cubre un proxy conocido (el límite se cuenta por visitante) y uno desconocido (el encabezado se ignora). Se comprobó que el primero falla si se saca `UseForwardedHeaders`.
- `https://localhost:7239/api/salud`, sin sesión, responde `Healthy`.

## Riesgos y deuda

- Las claves quedan sin cifrar en el disco: las protegen los permisos del equipo.
- Si en `Proxy:RedesConocidas` se pone una red demasiado amplia, cualquiera de esa red puede elegir su IP.
