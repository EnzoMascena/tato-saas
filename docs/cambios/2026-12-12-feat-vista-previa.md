# Las vistas previas de los links

12/12/2026 · rama `feat/vista-previa` · PR: #34 · Decisiones: [D-67 y D-68](../05_Decisiones_Glosario_y_Pendientes.md)

## Por qué

Al pasar el link de una página por WhatsApp o Instagram, la tarjeta salía vacía: sus robots no ejecutan JavaScript, y el sitio es una app de React. Para un estudio que comparte su portfolio por WhatsApp, es lo que más se ve.

## Qué cambia y dónde

- **API (`SitioController`, `HtmlVistaPrevia.cs`):** `GET /api/publico/vista-previa/{direccion}` y `…/publicaciones/{id}` arman un HTML mínimo con Open Graph: título, descripción, foto y dirección (doc 07, 7.5). Las direcciones salen del dominio con el que llegó el pedido, así anda por `localhost`, por el túnel y con el dominio real. La caché de salida guarda una respuesta por dominio. No van al OpenAPI, porque el front no las usa.
- **La foto (`LeerFotoVistaPrevia`, `ProcesadorFotosNetVips.AJpegAsync`):** `GET /api/publico/fotos/{fotoId}/vista-previa.jpg` convierte la versión de galería a JPEG en el momento, con lo transparente en blanco. La calidad se configura en `Fotos:CalidadJpeg`.
- **Caddy:** reconoce a los robots por su User-Agent y, en las rutas de una página o de una publicación, les pasa ese HTML. Las personas reciben el sitio de siempre, y el panel no cambia.

## Decisiones

- **D-67:** solo los robots de las vistas previas reciben el HTML, y se reconocen en Caddy. Se descartó que la API le entregara la página completa a todos: tenía que conocer cómo se compila el front.
- **D-68:** el JPEG se genera en el momento. Se descartó guardar un cuarto tamaño al subir las fotos.

## Cómo probarlo

- `cd backend && dotnet test`: los tests de `VistaPreviaApiTests` y de `AJpeg` en `ProcesadorFotosNetVipsTests`.
- Con el compose: `curl -k -A "WhatsApp/2.23" https://localhost/<dirección>` devuelve las etiquetas `og:`, y sin ese User-Agent, el sitio.
- La prueba de verdad: levantar el túnel del sitio (doc 08, sección 5) y mandarse el link por WhatsApp.

## Riesgos y deuda

- La lista de robots es fija: si aparece uno nuevo, hay que sumarlo al `Caddyfile`.
- Cuando haya Cloudflare adelante (P-18), no tiene que cachear el HTML del sitio, o le serviría a una persona la página de un robot (o al revés). Por defecto no cachea HTML.

## Fuera de alcance

- El sitemap, `robots.txt` y la portada de la raíz: el PR 7b.
