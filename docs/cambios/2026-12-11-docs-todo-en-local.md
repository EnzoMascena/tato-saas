# Todo en local hasta que el producto esté terminado

11/12/2026 · rama `docs/todo-en-local` · PR: #21 · Decisión: [D-61](../05_Decisiones_Glosario_y_Pendientes.md)

## Por qué

La fecha de la versión 1 venció (D-60), y el primer despliegue estaba trabado por P-18 (nombre de la plataforma, dominio y servidor). Pagar hosting antes de tener algo vendible no ayuda a terminar.

## Qué cambia y dónde

- **D-61:** hasta que la app sea vendible y el estudio piloto la haya probado, todo corre en la PC del desarrollador con Docker Compose, sin hosting, sin dominio y sin servicios en la nube. El estudio prueba desde el celular con un Cloudflare Quick Tunnel. P-18 queda en pausa.
- **El orden nuevo de lo que falta:** primero «Mi página», después el bloque 4 en local, el sitio, las vistas previas, la prueba del piloto y, al final, reabrir P-18. Está en el README (estado, hoja de ruta y «Despliegue»), en los docs 06 y 07 (sección 11) y en el doc 09 (resumen, pendientes, riesgos y próximos pasos).
- **Una corrección:** un Quick Tunnel no permite restringir el acceso por mail. Eso exige un túnel con nombre y un dominio. La dirección del Quick Tunnel es pública pero al azar, y el panel pide iniciar sesión.

## Decisiones

- D-61. Se descartaron por ahora un VPS, Azure (App Service y Azure SQL, también con el crédito para estudiantes) y Vercel, que no corre la API .NET ni SQL Server.

## Riesgos y deuda

- Las pruebas del piloto solo andan con la PC prendida, y la dirección del túnel cambia cada vez que se levanta.
- El sitio no está abierto al público hasta reabrir P-18.
