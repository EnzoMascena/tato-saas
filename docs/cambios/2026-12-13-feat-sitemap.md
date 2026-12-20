# El sitemap y robots.txt

13/12/2026 · rama `feat/sitemap` · PR: #35 · Usa [D-42 y D-61](../05_Decisiones_Glosario_y_Pendientes.md), RN-BLG-01 y RN-BLG-12

## Por qué

Para que Google encuentre las páginas y las publicaciones sin depender de los links, y para que no indexe el panel ni las direcciones temporales de los túneles. Cierra el paso de las vistas previas y el SEO de la versión 1.

## Qué cambia y dónde

- **`ConsultasDelSitio.ListarParaSitemapAsync`:** las páginas visibles y sus publicaciones Publicadas, de todos los estudios, cada publicación en su página (RN-BLG-12). Como el resto de esa clase, saltea solo el filtro por estudio (D-42) y filtra a mano lo que se ve.
- **API:** `GET /api/publico/sitemap.xml`, en el formato de sitemaps.org, con las direcciones del dominio del pedido.
- **Caddy:** `/sitemap.xml` va a la API. `robots.txt` del sitio deja recorrer todo salvo la API del panel (`/api/publico` queda permitido, porque Google lo necesita para ver las páginas) y anuncia el sitemap. El del panel y los túneles pide que no se indexe nada.

## Cómo probarlo

- `cd backend && dotnet test`: `ListarParaSitemap` en `ConsultasDelSitioTests`, con varios estudios y lo que no se tiene que ver, y `Sitemap` en `SitioApiTests`.
- Con el compose: `curl -k https://localhost/robots.txt`, `https://localhost/sitemap.xml` y `https://panel.localhost/robots.txt`.

## Riesgos y deuda

- El sitemap sale entero en un solo archivo. Sirve hasta 50.000 direcciones, que es el máximo del formato; si algún día se pasa, se parte.
- `robots.txt` es un pedido, no una protección: lo privado lo protege el inicio de sesión.

## Fuera de alcance

- La portada de la raíz: quedó para después (doc 07, sección 4, y doc 09).
