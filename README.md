# Tato

Plataforma SaaS multi-tenant para la gestión de estudios de tatuajes.

La primera entrega es el **blog y portfolio público**: una página parecida a un perfil de Instagram para cada estudio y para cada artista. Sobre la misma base llega después el **MVP de gestión**: agenda, señas, clientes, tatuajes y sesiones.

> **Estado:** en desarrollo. La versión 1 (blog) tenía que estar online el **17 de noviembre de 2026** (D-46). Esa fecha venció, y no hay una nueva (D-60): lo que falta se ordena por prioridad en la [hoja de ruta](#hoja-de-ruta-de-la-versión-1) y en el [doc 09](docs/09_Estado_y_Rumbo.md). Hasta que el producto esté terminado, todo corre en local con Docker y no se contrata hosting (D-61).
> Listo: login, estudios, usuarios, aislamiento por estudio y el backend del panel: publicaciones con fotos, tipo Trabajo o Blog, permisos por página y «Mi página», con la foto o logo y la foto de «Sobre». También los endpoints del sitio público, con caché, y en el panel, el inicio de sesión, «Mis publicaciones», crear, editar y eliminar publicaciones (D-65), con fotos, consentimiento en los trabajos (D-66) y publicar, y «Mi página»: los datos, las dos fotos, la dirección y mostrarla u ocultarla. Y **Ver página** y **Verla en el sitio**, que abren el sitio sin sumar visitas durante una hora (D-80). También la preparación para producción, en local (D-61): Docker Compose con SQL Server Express, la API y Caddy, la IP real detrás del proxy, `/api/salud`, claves de sesión persistentes (D-62), migraciones con un bundle (D-63), backups con copia a otro disco (D-64) y un túnel para el estudio piloto. Y el sitio público, para el celular y el escritorio: las páginas con Trabajos, Blog y «Sobre», y el detalle, todavía sin diseño visual. El panel también se adapta a la computadora. Y las vistas previas de los links, el sitemap y `robots.txt`. De la ampliación de la versión 1 (D-71) ya están los comandos de consola para administrar estudios y usuarios (D-76), la suspensión (D-69), la negrita y la cursiva en los textos largos (D-72), el mapa de Google Maps en «Sobre» (D-73), las visitas de cada publicación (D-74, D-77), la cuenta propia de cada tatuador, con su página (D-79), y la invitación para sumar un tatuador a un estudio, con «Tatuadores» para el Dueño y «Estudios» para el tatuador (D-78, D-81). Siguen el crédito en los trabajos, con los links entre las páginas, y los temas a medida.

---

## Qué es

Cada estudio que usa la plataforma es un *tenant* aislado: sus usuarios, contenido y datos no son visibles para ningún otro estudio. El primer estudio en usarla es el estudio piloto, que funciona como tester del producto.

### Versión 1 · Blog y portfolio

- **Páginas públicas** del estudio y de cada artista, independientes y con la misma estructura. Cada una tiene su dirección (por ejemplo, `/inkmortal`) y un encabezado como el de Instagram: foto o logo, nombre, bio y links a Instagram y WhatsApp.
- **Tres pestañas** en cada página:
  - **Trabajos:** una grilla de fotos.
  - **Blog:** publicaciones con más texto.
  - **Sobre mí / Sobre nosotros:** el texto, la foto, la ubicación con su mapa y los horarios.
- **Publicaciones** de tipo Trabajo o Blog, con hasta 10 fotos y 2200 caracteres de texto, como en Instagram.
- **Panel privado** con login, diseñado primero para el celular: publicaciones con fotos y los datos de cada página, y un botón para verla en el sitio sin sumar visitas. Cada artista gestiona su página, y los Dueños, la del estudio.
- **Fotos optimizadas** al subirlas (tamaño de galería, de detalle y miniatura). El sitio nunca sirve los originales.
- **Vistas previas y SEO**: cada página pública sale con título, descripción y foto (Open Graph), más un sitemap.
- **Base del sistema**: login, estudios, usuarios y aislamiento por estudio, que después reutiliza el MVP.
- **Ampliación (D-71), en camino:** falta un diseño a medida para cada página. Ya están los tatuadores en varios estudios, con su crédito en cada trabajo, las visitas de cada publicación con un ojito, el mapa de la ubicación, la negrita y la cursiva en los textos, y los comandos de consola para administrar cuentas, incluida la suspensión.

El alcance completo, con las pantallas y las reglas, está en el [doc 07](docs/07_Blog_y_Portfolio_Publico.md).

### Después

- Del blog: diseños disponibles, fechas de viaje, videos, filtros de la galería y dominio propio por página.
- MVP de gestión: Agenda y Turnos con señas, Clientes, Tatuajes, Sesiones con walk-ins y notificaciones in-app.
- «Publicar en blog» desde un tatuaje finalizado, pedido de turno desde el sitio y alta de estudios por autoservicio.
- Integraciones con Mercado Pago y WhatsApp.

---

## Stack

| Capa | Tecnología |
| --- | --- |
| Backend | ASP.NET Core Web API con controladores · .NET 10 LTS · OpenAPI nativo |
| Datos | SQL Server 2025 · EF Core 10, code-first con migraciones |
| Autenticación | ASP.NET Core Identity con cookie HttpOnly · token antiforgery en los pedidos que modifican datos |
| Validación | El dominio valida los datos y las reglas de negocio; la API traduce cada error a ProblemDetails. FluentValidation se suma si la validación de entrada crece |
| Fotos | NetVips (libvips): WebP sin metadatos en tres tamaños. `NetVips.Native` trae libvips, no hay que instalar nada aparte |
| Frontend | React 19.2 + TypeScript · Vite 8 · Node 24 LTS · pnpm |
| Interfaz | Tailwind CSS + shadcn/ui |
| Front: ruteo, datos y formularios | React Router · TanStack Query · React Hook Form + Zod |
| Cliente de la API | Generado desde OpenAPI con Orval |
| Archivos | Puerto de almacenamiento: disco local en desarrollo; disco del servidor o almacenamiento de objetos en producción |
| Tests | xUnit + Testcontainers · Vitest + Testing Library · tests de arquitectura |

No se usan MediatR, AutoMapper ni Fluent Assertions: cambiaron a licencias comerciales y no hacen falta. Para mapear, a mano o con Mapperly.

---

## Arquitectura

**Clean Architecture en un monolito modular** (D-37, D-38): un solo despliegue, dividido en módulos de negocio con fronteras claras. El dominio está en el centro y las dependencias apuntan siempre hacia adentro.

```mermaid
flowchart LR
    Web["Web · React + TS"] -- "HTTPS + cookie" --> Api
    Api --> Application
    Api -. "solo para componer" .-> Infrastructure
    Infrastructure -- "implementa los puertos" --> Application
    Application --> Domain
    Infrastructure --> Domain
```

| Proyecto | Responsabilidad | Depende de |
| --- | --- | --- |
| `Tato.Domain` | Entidades, objetos de valor, estados, eventos de dominio y reglas RN. Sin paquetes externos. | Nada |
| `Tato.Application` | Casos de uso, puertos (interfaces), validación de entrada, autorización por recurso y DTOs. | Domain |
| `Tato.Infrastructure` | EF Core, Identity, almacenamiento de archivos, adaptadores externos y tareas automáticas. | Application, Domain |
| `Tato.Api` | Controladores, autenticación, middleware, OpenAPI y composición de dependencias. | Application; Infrastructure solo para componer |

### Reglas que no se rompen

- **El dominio no conoce nada externo**: ni EF Core, ni ASP.NET, ni proveedores. Habla con puertos; la infraestructura los implementa con adaptadores.
- **Un módulo no toca las tablas ni las clases internas de otro**: se comunica con casos de uso o eventos. Los tests de arquitectura lo verifican y la CI falla si alguien lo rompe.
- **Multi-tenancy** (D-42): una sola base con `EstudioId` en todas las tablas del estudio. El estudio sale de la sesión autenticada, nunca de un dato que mande el navegador. Filtros de consulta con nombre de EF Core, más un control en `SaveChanges` que impide guardar datos de otro estudio. Row-Level Security de SQL Server, como segunda línea de defensa, está pendiente. El usuario no es de un estudio: en cuál está, y con qué roles, lo dice `Integrantes` (D-78), y con la sesión de uno se ven solo sus integrantes.
- **Fechas en UTC** (D-43): se muestran en la zona horaria del estudio (`America/Argentina/Buenos_Aires` por defecto), en formato dd/mm/aaaa y 24 h. El reloj se obtiene siempre de `TimeProvider`, nunca de `DateTime.Now`.
- **Concurrencia optimista**: las entidades que editan varios usuarios llevan `rowversion`, a nivel de agregado. El panel recibe la `version` al abrir, la devuelve al guardar y, si alguien guardó antes, recibe un 409 en lugar de pisar su cambio.
- **Archivos y base de acuerdo**: al subir, primero los archivos y después la base; al quitar, al revés. Si algo falla en el medio, no quedan filas que apunten a archivos inexistentes.
- **Sin borrados operativos**: el contenido cambia de estado (por ejemplo, Publicada → Oculta) y queda en el historial. La excepción es eliminar una publicación, con sus fotos y sus archivos (D-65).

### Módulos

| Módulo | Contenido | Entrega |
| --- | --- | --- |
| Estudios | Estudios (tenants), usuarios, roles, perfiles y configuración del estudio | v1 |
| Portfolio | Publicaciones (trabajos y blog), fotos y páginas públicas | v1 |
| Clientes · Agenda · Tatuajes · Notificaciones | Gestión operativa del estudio | MVP |
| Pagos | Integración con Mercado Pago | Post-MVP |

Cada módulo es una carpeta dentro de cada proyecto (`Tato.Domain/Portfolio`, `Tato.Application/Portfolio`, etc.).

### Sitio público y vistas previas

WhatsApp, Instagram y Facebook no ejecutan JavaScript para armar la vista previa de un link. Por eso Caddy reconoce a esos robots por su User-Agent y les pasa el HTML que arma la API, con el título, la descripción y la foto de cada página y de cada publicación ya cargados (Open Graph, D-67). La foto va en JPEG, porque WhatsApp no muestra bien WebP (D-68). Las personas reciben el sitio de siempre. Para los buscadores, `/sitemap.xml` lista las páginas visibles y sus publicaciones, y `robots.txt` lo anuncia; el panel y los túneles piden que no se los indexe. Los endpoints públicos son de solo lectura y con caché; los del panel usan la cookie de sesión.

---

## API del panel

Todo exige sesión, y todo es del estudio de la sesión. Los pedidos que modifican datos (`POST`, `PUT`, `PATCH`, `DELETE`) exigen además el token antiforgery en el encabezado `X-XSRF-TOKEN`.

### Sesión

| Método | Ruta | Qué hace |
| --- | --- | --- |
| `GET` | `/api/auth/antiforgery` | Entrega el token antiforgery. Se pide al cargar el panel y otra vez después de iniciar o cerrar sesión |
| `POST` | `/api/auth/login` | Inicia sesión (`204`). Límite de 5 intentos por minuto por IP. Con la contraseña correcta y la cuenta suspendida, `403` con el motivo (D-69) |
| `POST` | `/api/auth/logout` | Cierra la sesión |
| `GET` | `/api/auth/yo` | Usuario logueado, su estudio, sus roles y si la cuenta es de un tatuador (`esTatuador`, D-79) |

### Publicaciones y fotos

| Método | Ruta | Qué hace |
| --- | --- | --- |
| `GET` | `/api/publicaciones?estado=&tipo=&pagina=&tamanio=` | «Mis publicaciones», de la modificada más recientemente a la más vieja. Son las de la página de la cuenta (RN-BLG-12) |
| `GET` | `/api/publicaciones/{id}` | Detalle, con sus fotos en orden, los `tatuadores` que lo hicieron (`usuarioId` y `nombre`) y su `version` |
| `POST` | `/api/publicaciones` | Crea en Borrador (`201`). En un trabajo de un estudio, `tatuadores` lleva los `usuarioId` de quienes lo hicieron (RN-BLG-15). Es opcional; si alguno no está hoy en el estudio, `422` |
| `PUT` | `/api/publicaciones/{id}` | Reemplaza los datos (manda el formulario completo y la `version`). `tatuadores` es obligatorio, aunque vaya vacío; el que ya tenía el crédito lo conserva aunque se haya ido del estudio |
| `POST` | `/api/publicaciones/{id}/consentimiento` | Confirma el consentimiento del cliente (RN-BLG-03) |
| `POST` | `/api/publicaciones/{id}/publicar` | La publica: necesita fotos y, si es un trabajo, el consentimiento (D-66) |
| `POST` | `/api/publicaciones/{id}/ocultar` | La saca del sitio sin borrarla (RN-BLG-06) |
| `POST` | `/api/publicaciones/{id}/eliminar` | La borra con sus fotos y sus archivos, y no se puede deshacer (D-65). Lleva la versión y responde `204` |
| `POST` | `/api/publicaciones/{id}/fotos` | Sube una foto (`multipart/form-data`: `archivo` y `version`) |
| `POST` | `/api/publicaciones/{id}/fotos/{fotoId}/quitar` | Quita la foto y borra sus archivos |
| `PUT` | `/api/publicaciones/{id}/fotos/orden` | Reordena: la primera queda como portada |
| `POST` | `/api/publicaciones/{id}/fotos/{fotoId}/portada` | Pone esa foto primera |
| `GET` | `/api/fotos/{fotoId}/{tamanio}` | Devuelve la versión `miniatura`, `galeria` o `detalle` en WebP, de una publicación o de una página |

Cada cambio recibe la `version` que tenía el panel y devuelve la nueva, para seguir editando sin recargar.

### Mi página

| Método | Ruta | Qué hace |
| --- | --- | --- |
| `GET` | `/api/paginas` | La página de la cuenta, en una lista que viene vacía si todavía no la creó o si no la gestiona |
| `GET` | `/api/paginas/{id}` | Detalle, con su `direccion`, sus fotos (`foto` y `fotoSobre`, con Id, ancho y alto) y su `version` |
| `POST` | `/api/paginas` | Crea la página de la cuenta (`201`). Nace oculta y la dirección sale del nombre. Si ya la tiene, `422` (D-49) |
| `PUT` | `/api/paginas/{id}` | Reemplaza los datos. La dirección no cambia (RN-BLG-07). Con `linkMapa`, la API lee el lugar del link de Google Maps; si no tiene uno, `422` (RN-BLG-19) |
| `PUT` | `/api/paginas/{id}/direccion` | Cambia la dirección a propósito. Única en toda la plataforma |
| `POST` | `/api/paginas/{id}/mostrar` | La muestra en el sitio |
| `POST` | `/api/paginas/{id}/ocultar` | La saca del sitio sin borrarla |
| `POST` | `/api/paginas/{id}/fotos/{lugar}` | Sube la foto o logo del encabezado (`encabezado`) o la foto de «Sobre» (`sobre`): `multipart/form-data` con `archivo` y `version` (`201`). Si ya tenía una, la reemplaza (R-16) |
| `POST` | `/api/paginas/{id}/fotos/{lugar}/quitar` | Quita esa foto y borra sus archivos. Si no tenía, no cambia nada |

### Tatuadores del estudio

Para el Dueño de la cuenta de un estudio (D-78, RN-BLG-16). Otro rol, `403`.

| Método | Ruta | Qué hace |
| --- | --- | --- |
| `GET` | `/api/tatuadores` | Los tatuadores que están hoy en el estudio, con el nombre de su cuenta y desde cuándo (`seSumoEn`). También la ve un Administrativo (D-82) |
| `POST` | `/api/tatuadores/invitaciones` | Genera el link de invitación: devuelve `codigo` y `venceEn` (7 días). El código vuelve solo esta vez: en la base queda su huella (D-81). Desde el espacio de un tatuador, `422` |
| `POST` | `/api/tatuadores/{usuarioId}/sacar` | Lo saca del estudio sin borrarlo: queda cuándo se fue. Si no está en el estudio, `404` |

### Estudios del tatuador

Para la cuenta de un tatuador (D-78, D-79). El código del link va en el cuerpo, nunca en la ruta (D-81).

| Método | Ruta | Qué hace |
| --- | --- | --- |
| `POST` | `/api/invitaciones/ver` | Con `{ codigo }`: de qué estudio es la invitación y hasta cuándo sirve, sin usarla. Si no existe, `404`; si ya se usó, venció o la cuenta es de un estudio, `422` (RN-BLG-16) |
| `POST` | `/api/invitaciones/aceptar` | Con `{ codigo }`: se suma al estudio como Tatuador, o vuelve si se había ido (`204`). Si ya es parte, `422`, y el link no se gasta |
| `GET` | `/api/estudios` | Los estudios en los que está hoy. La cuenta de un estudio, `403` |
| `POST` | `/api/estudios/{estudioId}/irme` | Se va del estudio sin borrarse (`204`). Si no está en ese estudio, `404` |

### Permisos

Una cuenta es de un estudio o de un tatuador, nunca de los dos (D-79, doc 07). Cada tatuador gestiona su propia página, y nadie más la edita. En la página del estudio:

| Rol | Publicaciones: crear, editar, publicar, ocultar y eliminar | Datos de la página |
| --- | --- | --- |
| Dueño | Sí | Sí |
| Administrativo | Sí | No |

Invitar tatuadores y sacarlos del estudio es de los Dueños; el Administrativo ve la lista, para elegir quién hizo un trabajo (D-82). Un tatuador que se suma a un estudio no entra a su página: su sesión sigue siendo la de su espacio (D-79).

### Errores

Todos los errores llegan como ProblemDetails (RFC 9457), con un `detail` que se le puede mostrar a la persona.

| Código | Cuándo |
| --- | --- |
| `400` | Datos mal formados o foto que no se puede usar |
| `401` | Sin sesión |
| `403` | El rol no permite la operación |
| `404` | No existe o es de otro estudio (las dos cosas se responden igual) |
| `409` | Alguien la modificó desde que se abrió: recargar y volver a intentar |
| `422` | Una regla de negocio no lo permite. Trae `regla` con el código, por ejemplo `"RN-BLG-03"` |

---

## API del sitio público

Lo que lee el sitio: sin sesión, de solo lectura y con caché. Solo sale lo visible y lo Publicado (RN-BLG-01), y cada página muestra solo lo suyo (RN-BLG-12). Lo demás responde `404`, igual que lo que no existe: una página oculta con todo lo suyo, una publicación de otra página y una dirección reservada o mal formada. Nunca salen datos de clientes ni internos (RN-BLG-02).

| Método | Ruta | Qué devuelve |
| --- | --- | --- |
| `GET` | `/api/publico/paginas/{direccion}` | Encabezado (nombre, bio, foto o logo, Instagram y WhatsApp), «Sobre» (texto, foto, ubicación, horarios y el `mapa`: link, latitud, longitud y zoom) y relacionadas: la del estudio trae en `artistas` a los que están hoy en él, y la de un artista, en `estudios`, los estudios donde está. Solo las páginas visibles |
| `GET` | `/api/publico/paginas/{direccion}/publicaciones?tipo=&pagina=&tamanio=` | Las de un tipo (`Trabajo` por defecto, o `Blog`), primero las fijadas y después de la más nueva a la más vieja (RN-BLG-13). Cada una con su portada, título, fecha, visitas y si está fijada; las del Blog, con el comienzo del texto |
| `GET` | `/api/publico/paginas/{direccion}/publicaciones/{id}` | El detalle: fotos en orden, título, texto, fecha, visitas y, en un trabajo de un estudio, los `tatuadores` que lo hicieron, si su página está visible (D-82) |
| `POST` | `/api/publico/paginas/{direccion}/visitas` y `…/publicaciones/{id}/visitas` | Anotan una visita (D-77), con `referente` y `marca` (`?de=ig`, `?de=wsp`) para saber desde dónde llegó. `204`, sin sesión ni antiforgery, y no vacían la caché: el número puede tardar un minuto. Límite de `Visitas:MaximoPorMinuto` por IP |
| `GET` | `/api/publico/fotos/{fotoId}/{tamanio}.webp` | Una foto de una publicación Publicada de una página visible, o de una página visible. La extensión va en la ruta porque Cloudflare cachea por extensión |
| `GET` | `/api/publico/vista-previa/{direccion}` y `…/publicaciones/{id}` | El HTML con Open Graph de una página o de una publicación, para los robots de las vistas previas (D-67). No está en el OpenAPI: el front no lo usa |
| `GET` | `/api/publico/fotos/{fotoId}/vista-previa.jpg` | La foto de la vista previa, en JPEG (D-68) |
| `GET` | `/api/publico/sitemap.xml` | El sitemap: las páginas visibles y sus publicaciones Publicadas, de todos los estudios, con el dominio del pedido. Caddy lo sirve en `/sitemap.xml`. No está en el OpenAPI |

**Caché (D-57).** Las páginas y las publicaciones se guardan en la caché de salida del servidor, en memoria, que se vacía entera con cualquier cambio desde el panel. Para el navegador: los datos, `public, max-age=60`; las fotos, `public, max-age=3600`, que también guarda Cloudflare. Algo que se oculta deja de verse en el sitio en hasta un minuto, y su foto, por link directo, hasta una hora. Los tiempos se configuran en la sección `Sitio` de `appsettings.json`.

**Salud.** `GET /api/salud`, sin sesión, para el monitor externo (D-44): responde `200` con `Healthy` si la API llega a la base, y `503` con `Unhealthy` si no. No da más detalles; el motivo queda en el log.

---

## Estructura del repositorio

```
tato-saas/
├── backend/
│   ├── Tato.slnx
│   ├── global.json                  # fija el SDK de .NET 10
│   ├── .config/dotnet-tools.json    # dotnet-ef como herramienta local
│   ├── Dockerfile                   # la API y el bundle de migraciones (D-63)
│   ├── src/
│   │   ├── Tato.Domain/
│   │   ├── Tato.Application/
│   │   ├── Tato.Infrastructure/
│   │   └── Tato.Api/                # archivos/: fotos guardadas en desarrollo (fuera de git)
│   └── tests/
│       ├── Tato.Domain.Tests/
│       ├── Tato.IntegrationTests/   # xUnit + Testcontainers, contra SQL Server real
│       └── Tato.ArchitectureTests/  # dependencias y fronteras entre módulos
├── frontend/
│   ├── pnpm-workspace.yaml
│   ├── .nvmrc                       # Node 24
│   ├── apps/
│   │   ├── sitio/                   # sitio público del estudio (www)
│   │   └── panel/                   # panel privado (subdominio panel); crece hasta ser la app del MVP
│   └── packages/
│       ├── ui/                      # pendiente: componentes compartidos (Tailwind + shadcn/ui)
│       ├── formato/                 # la regla de la negrita y la cursiva, para el sitio y el panel (D-72)
│       └── api-client/              # cliente de la API, generado con Orval desde openapi.json (D-58)
├── deploy/                          # Docker Compose, Caddy, backups y atajos (doc 08)
├── docs/                            # requerimientos en Markdown (docs 01 a 09) y wireframes
├── .github/workflows/ci.yml        # CI en cada PR: build, format, lint, tests y dependencias vulnerables. Pendiente: Dependabot
├── .gitattributes                   # finales de línea LF en cualquier PC
├── .gitignore                       # los .env: los secretos del despliegue nunca entran al repositorio
└── README.md
```

Lo marcado como pendiente todavía no existe en el repositorio.

En el front, el código de cada app se organiza por funcionalidad (`src/features/publicaciones`, `src/features/disenos`, …), no por tipo de archivo.

---

## Primeros pasos

### Requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- Node.js 24 LTS (la versión está fijada en `.nvmrc`) y pnpm con Corepack (`corepack enable`; la versión está fijada en `packageManager`, en `frontend/package.json`)
- SQL Server 2025 (alcanza con una instancia local)
- Docker, para los tests de integración
- Recomendado: VS Code con C# Dev Kit y la extensión MSSQL

### Backend

```bash
cd backend
dotnet restore
dotnet tool restore

# Cadena de conexión local, fuera del repositorio
dotnet user-secrets set "ConnectionStrings:Tato" \
  "Server=localhost;Database=Tato_Dev;User Id=<usuario>;Password=<contraseña>;TrustServerCertificate=True" \
  --project src/Tato.Api

# Crear o actualizar la base
dotnet ef database update --project src/Tato.Infrastructure --startup-project src/Tato.Api

# Dar de alta el estudio y sus usuarios (en la versión 1 no hay registro, P-19)
dotnet run --project src/Tato.Api -- alta-estudio
dotnet run --project src/Tato.Api -- alta-usuario          # una cuenta del estudio
dotnet run --project src/Tato.Api -- alta-tatuador         # la de un tatuador, con su propia página (D-79)

# Administrarlos (D-76). Al editar, Enter deja cada dato como está
dotnet run --project src/Tato.Api -- listar-estudios
dotnet run --project src/Tato.Api -- editar-estudio        # nombre, plan, zona horaria y máximo de fotos
dotnet run --project src/Tato.Api -- listar-usuarios       # de un estudio o de todos
dotnet run --project src/Tato.Api -- editar-usuario        # email para iniciar sesión, nombre y roles
dotnet run --project src/Tato.Api -- cambiar-contrasenia   # cierra sus sesiones abiertas
dotnet run --project src/Tato.Api -- suspender-usuario     # no puede iniciar sesión; sus páginas siguen visibles (D-69)
dotnet run --project src/Tato.Api -- reactivar-usuario

# Levantar la API con HTTPS: las cookies de sesión (__Host-) solo viajan por HTTPS
dotnet run --project src/Tato.Api --launch-profile https
```
La API queda en `https://localhost:7239`. En desarrollo, el documento OpenAPI está en `/openapi/v1.json` y las fotos se guardan en `src/Tato.Api/archivos/`.

Para probarla desde el navegador, Swagger UI está en `https://localhost:7239/swagger`, solo en desarrollo. Los pedidos que modifican datos llevan el token antiforgery:

1. `GET /api/auth/antiforgery` y copiar el `token`.
2. Pegarlo en **Authorize**.
3. `POST /api/auth/login`, que responde `204`.
4. Pedir un token nuevo y cambiarlo en **Authorize** (Logout y pegar el nuevo): el de antes de iniciar sesión ya no sirve.

### Frontend

```bash
cd frontend
pnpm install

pnpm dev:panel               # panel privado, en https://localhost:5173 (con la API levantada)
pnpm dev:sitio               # sitio público: abrí /<dirección de la página>
pnpm test                    # tests de todos los paquetes
pnpm api:descargar           # con la API levantada: actualiza openapi.json y regenera el cliente
pnpm api:generate            # regenera el cliente desde openapi.json, sin la API
```

Para usar el panel, levantá la API y el panel en dos terminales:

1. Desde `backend/`: `dotnet run --project src/Tato.Api --launch-profile https`.
2. Desde `frontend/`: `pnpm dev:panel`, y abrí `https://localhost:5173`. Las cuentas se crean con `alta-estudio` y `alta-usuario`, o con `alta-tatuador` (ver «Backend»).

Vite sirve el panel por HTTPS con el certificado de desarrollo de .NET, que exporta la primera vez a `%APPDATA%\ASP.NET\https`, fuera del repo, y le pasa `/api` a la API. Así la cookie de sesión `__Host-` es del mismo origen y no hace falta CORS.

El cliente de la API (`packages/api-client`) lo genera Orval desde `openapi.json`, una copia versionada del OpenAPI (D-58). Cuando cambia un endpoint, corré `pnpm api:descargar` con la API levantada y commiteá la copia y el cliente nuevos.

### Tests

```bash
cd backend && dotnet test    # requiere Docker corriendo (Testcontainers)
cd frontend && pnpm test
```

Los tests de integración levantan un solo SQL Server 2025 en Docker para toda la corrida. Para usar uno ya instalado, cargá su cadena de conexión en la variable `TATO_TESTS_SQLSERVER`. En los dos casos, cada clase de tests crea una base nueva con nombre único y la borra al terminar, así nunca toca la de desarrollo.

---

## Configuración

Nada hardcodeado (D-34):

- **Parámetros de negocio**: viven en la configuración de cada estudio, en la base, con valores por defecto (por ejemplo, el máximo de fotos por publicación, 10 por defecto). Nunca en el código.
- **Parámetros técnicos**: `appsettings.json` tipados con el patrón Options y validados al arrancar: con una configuración imposible, la API no levanta. Por ejemplo, `Fotos` (peso y píxeles máximos, lado de cada tamaño, calidad de WebP y de JPEG), `Sitio` (tiempos de caché y largo del comienzo del texto del Blog), `Mapas:SegundosEspera` (cuánto se espera a Google al seguir un link corto, D-73), `Visitas` (meses que se guardan y máximo por minuto por IP, D-77) y `Almacenamiento:Disco:CarpetaRaiz`.
- **Producción**: `Proxy:RedesConocidas`, las redes de los proxies a los que la API les cree la IP y el esquema reales (`X-Forwarded-For` y `X-Forwarded-Proto`); sin esto, todos los visitantes compartirían el límite de intentos del login. Y `DataProtection:CarpetaClaves`, la carpeta persistente de las claves que cifran la cookie de sesión (D-62): en producción es obligatoria, y si falta la API no arranca. Como variables de entorno: `Proxy__RedesConocidas__0` (una por red) y `DataProtection__CarpetaClaves`.
- **Secretos**: nunca en el repositorio. `dotnet user-secrets` en desarrollo; variables de entorno en producción.
- **Front**: llama siempre a `/api`, en el mismo origen, así que no necesita la URL de la API. La única variable es `VITE_URL_SITIO` en el panel, la dirección base del sitio público, para **Ver página** y **Verla en el sitio** (D-80): sin ella, los botones no aparecen. El compose la arma con el dominio; para probarlos con `pnpm dev`, poné en `apps/panel/.env.local` la dirección que muestra `pnpm dev:sitio` (`apps/panel/.env.example`). Las variables van en `.env.local` (ignorado por git), con un `.env.example` versionado como referencia. Todo lo que llega al front es público: ahí no van secretos.

---

## Convenciones

**Idioma.** El dominio usa el vocabulario del glosario (doc 05): `Publicacion`, `Disenio`, `Estudio`, `Turno`, `Senia`. Los identificadores van sin tildes, y la ñ se escribe «ni»: `Duenio`, `Tamanio`.

**Ramas.** `main` siempre está desplegable y protegida: en GitHub, una regla exige pull request y que pasen los dos jobs de la CI (`backend` y `frontend`), y no deja forzar ni borrar la rama. El trabajo va en ramas cortas (`feat/…`, `fix/…`, `docs/…`) y entra por pull request, para que corra la CI.

**Commits.** [Conventional Commits](https://www.conventionalcommits.org/es/) en español, con el módulo como alcance. Si el cambio implementa o modifica una regla o decisión, se cita su identificador:

```
feat(portfolio): exigir consentimiento antes de publicar (RN-BLG-03)
fix(estudios): tomar el EstudioId de la sesión y no del pedido
docs: cerrar P-18 con el hosting elegido
```

**Identificadores de la documentación.** `RN-xxx` regla de negocio · `D-xx` decisión · `P-xx` pendiente · `R-xx` punto a revisar del modelo de datos.

**Formato.** `dotnet format` en el backend y el linter de la plantilla de Vite en el front, ambos validados en la CI.

---

## Hoja de ruta de la versión 1

La fecha original, el 17/11/2026 (D-46), venció, y la versión 1 no tiene una fecha nueva (D-60). Lo que falta va en este orden. El detalle está en el [doc 09](docs/09_Estado_y_Rumbo.md).

- [x] Repositorio y entorno (corte 0); login, estudios, usuarios y aislamiento por estudio (corte 1); backend del panel (corte 2); tipo de publicación, texto de 2200 caracteres, permisos por página y «Mi página»
- [x] Fotos de cada página (R-16) y endpoints públicos
- [x] Panel: inicio de sesión, sesión y navegación; «Mis publicaciones», por página y con filtros; crear y editar publicaciones, con fotos, consentimiento y publicar
- [x] 1. «Mi página» en el panel
- [x] 2. Listo para producción, en local (D-61): configuración, Docker Compose, backups y guía de despliegue (doc 08)
- [ ] 3. El sitio público y las pruebas en celulares (el sitio está; faltan las pruebas)
- [x] 4. Vistas previas y SEO (la portada de la raíz quedó para después)
- [ ] 5. La ampliación (D-71): comandos de consola, suspensión, formato de texto, mapa, visitas y tatuadores en varios estudios (hechos); faltan los temas a medida
- [ ] 6. Prueba del estudio piloto con un túnel temporal
- [ ] 7. Hosting y dominio (P-18), cuando la app sea vendible y esté probada

El primer recorte ya está aplicado: las tres páginas arrancan con un tema visual común, y el diseño propio de cada una (D-49) queda para después. Si hace falta, se recortan la pestaña Blog y después la pestaña «Sobre». Lo indispensable es el encabezado con contacto, la pestaña Trabajos, el detalle y el panel de carga.

---

## Despliegue

**Por ahora, todo en local (D-61).** Hasta que la app sea vendible y el estudio piloto la haya probado, no se contrata hosting ni dominio: todo corre con Docker Compose en la PC del desarrollador, y el estudio piloto prueba desde el celular con un túnel temporal de Cloudflare. P-18 queda en pausa.

Cómo se levanta, el túnel para el estudio piloto, los backups y cómo restaurar: [doc 08](docs/08_Despliegue.md). Todo está en `deploy/`, y `deploy/tato.sh` tiene atajos para lo de todos los días: sin nada, muestra la lista.

Para después (P-18, ver `docs/`): un servidor virtual con SQL Server Express y Cloudflare adelante para DNS, CDN y HTTPS, con un presupuesto de hasta 30.000 ARS por mes. El dominio es de la plataforma, con una ruta por página (D-52), y el panel va en el subdominio `panel`. El mismo Docker Compose de local es el que se lleva al servidor.

---

## Documentación

| Documento | Contenido | Dónde |
| --- | --- | --- |
| 01 · Visión, alcance y roles | Qué es el producto, alcance, roles y matriz de permisos | [docs/](docs/01_Vision_Alcance_y_Roles.md) |
| 02 · Reglas de negocio generales | Tatuajes, co-tatuadores, sesiones, visibilidad, clientes y notificaciones | [docs/](docs/02_Reglas_de_Negocio_Generales.md) |
| 03 · Módulo Agenda y Turnos | Calendario, señas, turnos, estados, reagendamientos y montos | [docs/](docs/03_Modulo_Agenda_y_Turnos.md) |
| 04 · Modelo de datos | Entidades y relaciones: la versión 1 implementada y el MVP en borrador | [docs/](docs/04_Modelo_de_Datos_BORRADOR.md) |
| 05 · Decisiones, glosario y pendientes | Por qué se decidió cada cosa y temas abiertos | [docs/](docs/05_Decisiones_Glosario_y_Pendientes.md) |
| 06 · Stack y arquitectura | Tecnologías, arquitectura, seguridad, escalabilidad y patrones | [docs/](docs/06_Stack_y_Arquitectura.md) |
| 07 · Blog y portfolio público | Alcance, pantallas y reglas de la primera entrega | [docs/](docs/07_Blog_y_Portfolio_Publico.md) |
| 08 · Despliegue | Docker Compose en la PC (D-61), el túnel del estudio piloto, backups y restauración, y qué cambia con un servidor | [docs/](docs/08_Despliegue.md) |
| 09 · Estado y rumbo | Estado del proyecto frente al plan, riesgos, deuda técnica y orden de lo que falta | [docs/](docs/09_Estado_y_Rumbo.md) |
| Wireframe del sitio | Las pantallas del sitio público, para revisar con los artistas del estudio piloto | [docs/wireframes/sitio/](docs/wireframes/sitio/README.md) |
| Capturas del panel | Cómo quedó el panel, en el celular y en el escritorio, para el diseño de alta fidelidad | [docs/wireframes/panel/](docs/wireframes/panel/README.md) |
| Registro de cambios | Un archivo por cambio importante: por qué se hizo, qué tocó, cómo se prueba y qué riesgos dejó | [docs/cambios/](docs/cambios/) |

Todos los documentos están en Markdown, dentro de `docs/`, versionados junto al código.

Los documentos 02, 03 y 07 son la fuente de verdad de las reglas de negocio. Si el código y la documentación no coinciden, se corrige uno de los dos en el mismo pull request.

---

## Licencia

Software privado. Todos los derechos reservados.