# Documento 09 · Estado del proyecto y rumbo

Dónde está el proyecto, qué falta para la versión 1 y en qué orden se sigue.

| Versión | Fecha | Estado | Relacionados |
| --- | --- | --- | --- |
| 1.22 | 22 de diciembre de 2026 | Propuesta | Docs 01 a 08 |

> **Sin fechas comprometidas (D-60).** La fecha de la versión 1 (D-46, 17/11/2026) venció. Este documento ordena lo que falta por prioridad y dependencia, sin fechas nuevas. Las fechas que aparecen en la sección 7 son historia, no compromisos.

> **Todo en local (D-61).** Hasta que la app sea vendible y el estudio piloto la haya probado, no se contrata hosting ni dominio: todo corre en la PC del desarrollador con Docker Compose, y el estudio piloto prueba desde el celular con un túnel temporal gratuito. P-18 queda en pausa.

> **Fuentes:** el repositorio (`main` en `f84a2ee`, PR #18), los documentos 01 a 07, las planillas de stack y de hosting, y el historial de trabajo del proyecto.

---

## 1. Resumen

- **Qué es:** un SaaS multi-tenant para estudios de tatuajes. La primera entrega es el **blog y portfolio público**, parecido a Instagram, con un **panel** para cargar el contenido. Después llega el **MVP de gestión**: agenda, señas, clientes, tatuajes y sesiones.
- **Qué está hecho:** todo lo planeado al principio para la versión 1, incluidas las vistas previas y el sitemap, y la preparación para producción, en local (D-61). En el panel: inicio de sesión, «Mis publicaciones», crear y editar publicaciones con fotos, «Mi página», y **Ver página** y **Verla en el sitio**, que no suman visitas durante una hora (D-80). El sitio público, para el celular y el escritorio, sin diseño visual. De la ampliación (D-71): los comandos de consola para administrar (D-76), la suspensión de usuarios (D-69), la negrita y la cursiva en los textos largos (D-72), el mapa con la ubicación y los horarios en todas las páginas (D-73), las visitas, con un registro de cada una (D-74, D-77), y la cuenta propia de cada tatuador con la invitación a un estudio: «Tatuadores» para el Dueño y «Estudios» para el tatuador (D-79, D-81).
- **Qué falta para terminar la versión 1:** el resto de la ampliación (D-71), en este orden:
  1. Los tatuadores en varios estudios (D-75, D-78, D-79): cada tatuador ya tiene su propia cuenta y su página, y se suma a un estudio con una invitación. Falta el crédito en los trabajos, con los links entre las páginas.
  2. Los temas a medida (D-70), con el diseño de alta fidelidad aprobado.

  Después, la prueba con el estudio piloto.
- **Qué bloquea:** nada externo por ahora. El hosting y el dominio (P-18) quedan en pausa por D-61 y se retoman cuando la app sea vendible y el estudio piloto la haya probado.
- **Rumbo propuesto:** terminar la versión 1 ampliada (D-71), en el orden de la sección 10. El MVP de gestión se retoma después.

---

## 2. Visión y alcance

### Producto

Plataforma web SaaS **multi-tenant** para la gestión operativa de estudios de tatuajes (doc 01). Cada estudio es un *tenant* aislado. La facturación es **por asiento** (D-02), y en el MVP un Dueño que también tatúa ocupa un solo asiento. En la versión 1 tiene dos cuentas (D-79). Para la versión 1 se le vende al tatuador su usuario, con pago inicial y mantenimiento, y el diseño a medida de su página (D-76, D-70). Los precios y el cobro están pendientes (P-31).

### Estudio piloto

Un estudio con dos Dueños que también son Tatuadores. Funciona como tester. El producto se diseña desde el día uno para muchos estudios, por ejemplo con walk-ins, que el piloto no usa.

### Entregas

| Entrega | Contenido | Estado |
| --- | --- | --- |
| **Versión 1 · Blog y portfolio** (doc 07) | Páginas públicas del estudio y de cada artista, con las pestañas Trabajos, Blog y «Sobre». Panel privado pensado primero para el celular. Fotos optimizadas, Open Graph y sitemap. Alta de estudios y usuarios por consola. Ampliada por D-71: formato de texto, mapa, visitas, suspensión, tatuadores en varios estudios y temas a medida | **En curso:** lo planeado al principio, listo; falta la ampliación |
| **MVP de gestión** (docs 01 a 03) | Agenda y Turnos con señas, Clientes, Tatuajes, Sesiones con walk-ins, roles y notificaciones in-app | Especificado, con pendientes abiertos (P-01 a P-13) |
| **Después** | «Publicar en blog» desde un tatuaje finalizado, diseños disponibles, fechas de viaje, videos, dominio propio por página, la portada de la raíz, Finanzas, Mercado Pago, WhatsApp, reserva online, doble factor y alta de estudios por autoservicio | Postergado (D-48, doc 07 3.2) |

Quedan fuera de la versión 1 a propósito (D-48): los diseños disponibles (P-22), las próximas fechas (P-23), los videos, los filtros, el WhatsApp por trabajo (RN-BLG-08), el dominio propio y el registro abierto (D-76). El diseño propio de cada página había sido el primer recorte, y vuelve con D-70.

---

## 3. Roles y reglas de negocio

### Roles (doc 01)

- **Dueño:** superusuario. Puede acumular Tatuador y Administrativo, y un estudio puede tener varios (D-04).
- **Tatuador:** rol exclusivo. Gestiona lo suyo y ve el calendario general sin el detalle de los turnos ajenos.
- **Administrativo:** rol exclusivo. Mantiene en orden los turnos y las fichas, y registra montos sin ver los acumulados.
- **Visitante:** navega el sitio público sin registrarse.

### Permisos de la versión 1: por página (D-51)

Una cuenta es de un estudio o de un tatuador, nunca de los dos (D-79). Cada tatuador gestiona su propia página, y nadie más la edita. En la página del estudio:

| Rol | Crear | Editar | Publicar y ocultar | Datos de la página |
| --- | --- | --- | --- | --- |
| Dueño | Sí | Todas | Sí | Sí |
| Administrativo | Sí | Todas | Sí | No |

### Reglas del blog (doc 07, sección 9)

Todas están implementadas en el backend:

- RN-BLG-01: solo se muestra lo Publicado.
- RN-BLG-02: nunca salen datos de clientes.
- RN-BLG-03: el consentimiento es obligatorio para publicar un trabajo, no una entrada del blog (D-66).
- RN-BLG-04: de 1 a 10 fotos, y la primera es la portada.
- RN-BLG-05: las fotos se guardan en WebP, en tres tamaños y sin metadatos.
- RN-BLG-06: ocultar no borra.
- RN-BLG-07: cada página tiene una dirección única que no cambia sola.
- RN-BLG-11: el texto tiene hasta 2200 caracteres.
- RN-BLG-12: cada página muestra solo lo suyo.
- RN-BLG-13: las fijadas aparecen primero.

Están postergadas RN-BLG-08 y RN-BLG-10.

### Reglas del MVP (docs 02 y 03): especificadas, sin código

- **Tatuajes** (RN-TAT): En Proceso, Finalizado y Cancelado. La ficha está completa con 8 campos, y el Administrativo tiene la pestaña «Tatuajes incompletos».
- **Co-tatuación** (RN-COT): un responsable y co-tatuadores, con porcentajes. El calendario del co-tatuador queda bloqueado durante el turno.
- **Sesiones** (RN-SES): Cliente → Tatuaje → Sesión, con walk-ins desde el MVP.
- **Señas** (RN-SEN): entidad de primer nivel. Pago único, no reembolsable y transferible hasta 2 veces. Vence a los 14 días, configurable (D-34).
- **Turnos** (RN-TUR): nacen de una seña. Estados: En espera, En proceso, Finalizado, Cancelado (manual) e Indefinido (automático). El reagendamiento lleva un contador con máximo configurable.
- **Montos** (RN-MON): el acordado vive en el turno y queda congelado. El total vive en el tatuaje y se puede editar. El saldo se calcula en vivo.
- **Visibilidad** (RN-VIS): aislamiento total entre estudios. Nada operativo se borra.

---

## 4. Estado del código frente al plan

### Por corte y bloque

| Corte o bloque | Qué incluye | PR | Estado |
| --- | --- | --- | --- |
| Corte 0 | Repositorio, solución .NET y monorepo de front | #1 | Hecho |
| Corte 1 | Login, estudios, usuarios, aislamiento por estudio, `alta-estudio` y `alta-usuario` | #3 | Hecho |
| Corte 2 | Backend del panel: publicaciones con fotos, consentimiento, publicar y ocultar, orden y portada | #4 | Hecho |
| Ajustes del doc 07 2.0 | Tipo Trabajo o Blog, 2200 caracteres, permisos por página, y páginas públicas con «Mi página» en la API | #5 a #8 | Hecho |
| Swagger | Swagger UI con antiforgery, y el arreglo de seguridad de `System.Security.Cryptography.Pkcs` | #9 | Hecho |
| Limpieza | `MaxFotosPorPublicacion` duplicada, `AddControllers` repetido y `dotnet format` | #10 | Hecho |
| Fotos de la página (R-16) | Foto o logo, y foto de «Sobre» | #11 | Hecho |
| Endpoints públicos | API del sitio, sin sesión y con caché de salida (D-57) | #12 | Hecho |
| Puesta a punto de la PC | Finales de línea LF, pnpm con Corepack y un solo SQL Server para los tests | #13 | Hecho |
| Bloque 1 del panel | Base del panel, HTTPS con el certificado de .NET, Orval, sesión, inicio de sesión y navegación para el celular | #15 | Hecho |
| Wireframe del sitio | Las 8 pantallas, para el celular y para el escritorio, en `docs/wireframes/sitio/` | #16 | Hecho |
| Bloque 2 del panel | «Mis publicaciones», con el filtro por página en el backend y en el front | #17 | Hecho |
| Bloque 3 del panel | Crear y editar publicaciones: fotos achicadas en el navegador (D-59), consentimiento, publicar y ocultar, y aviso al salir sin guardar | #18 | Hecho |
| **Bloque 4** | **Listo para producción:** Dockerfile, compose (SQL Server Express, API y Caddy), encabezados del proxy, Data Protection, health check, HSTS, migraciones, backups y `docs/08_Despliegue.md` | — | **Hecho, en local (D-61).** Docker Compose con SQL Server Express, la API y Caddy; IP real, health check y claves persistentes (D-62); migraciones con un bundle (D-63); backups con restauración probada (D-64); túnel para el estudio piloto; guía en el doc 08 |
| CI y seguridad | CI en cada PR (build, format, lint, tests y dependencias vulnerables), Identity, EF Core y ASP.NET Core en 10.0.16 por GHSA-47j5-f64q-w7xc y GHSA-fq9x-gv3c-8fxr, y el CLI de shadcn como dependencia de desarrollo | — | Hecho |
| **Bloque 5** | **«Mi página» en el panel** | — | **Hecho.** Elegir y crear la página, editar los datos, mostrarla u ocultarla, sus dos fotos y la dirección |
| Panel en la computadora | Barra fija con la foto y el nombre, secciones arriba, contenido centrado y publicaciones en grilla | — | Hecho |
| **Sitio público** | Encabezado, Trabajos, Blog, detalle, «Sobre» y tema común | — | **Hecho** según el wireframe, en grises. Faltan el diseño visual y las pruebas en celulares |
| **Vistas previas y SEO** | HTML con Open Graph desde la API, imagen JPEG liviana para WhatsApp, sitemap y portada de la raíz | — | **Hecho:** las vistas previas (D-67, D-68), el sitemap y `robots.txt`. La portada de la raíz, para después |
| **Ampliación (D-71)** | Comandos de consola (D-76), formato de texto (D-72), mapa (D-73), visitas (D-74), suspensión (D-69), tatuadores en varios estudios (D-75) y temas a medida (D-70) | — | **En curso,** en ese orden: hechos los comandos de consola, la suspensión, el formato de texto, el mapa y las visitas |

Todas las ramas están mergeadas en `main`. No hay pull requests ni issues abiertos.

### Por módulo

| Módulo | Domain | Application | Infrastructure | Api | Panel | Sitio |
| --- | --- | --- | --- | --- | --- | --- |
| Estudios: login, usuarios y configuración | Sí | Sí | Sí | Sí | Inicio de sesión | — |
| Portfolio: publicaciones y fotos | Sí | Sí | Sí | Sí | Sí | Sí |
| Portfolio: páginas («Mi página») | Sí | Sí | Sí | Sí | Sí | Sí |
| Portfolio: API pública | — | Sí | Sí | Sí | — | Sí |
| Clientes, Agenda, Tatuajes y Notificaciones | No | No | No | No | No | — |

### Avance de la versión 1

Es una estimación por esfuerzo:

| Parte | Avance | Qué le falta |
| --- | --- | --- |
| Backend | Lo planeado al principio, listo | La ampliación (D-71) |
| Panel | Lo planeado al principio, listo | La ampliación (D-71) |
| Sitio | Funciona | Diseño visual y pruebas en celulares |
| Infraestructura | Lista en local (D-61) | El servidor, al reabrir P-18 |

En conjunto, lo que más falta es la ampliación (D-71), en especial los tatuadores en varios estudios (D-75), que toca la base del sistema, y después la prueba con el estudio.

### Tamaño

- Unas 16.000 líneas de C#, contando las migraciones.
- Unas 3.300 líneas de TypeScript propio, sin contar el cliente generado.
- 6 migraciones: Inicial, Identidad, Portfolio, TipoYTextoDePublicaciones, PaginasPublicas y FotosDePaginas.

---

## 5. Arquitectura y stack

| Capa | Elección |
| --- | --- |
| Backend | ASP.NET Core Web API con controladores · .NET 10 LTS · OpenAPI nativo, con Swagger UI en desarrollo |
| Datos | SQL Server 2025 · EF Core 10, code-first con migraciones |
| Autenticación | ASP.NET Core Identity con cookie HttpOnly `__Host-` y token antiforgery · 5 intentos de login por minuto por IP |
| Fotos | NetVips: WebP en miniatura, galería y detalle · puerto de almacenamiento, hoy en el disco local |
| Front | React 19.2 + TypeScript · Vite 8 · Node 24 · pnpm · Tailwind CSS + shadcn/ui · React Router · TanStack Query · React Hook Form + Zod |
| Cliente de la API | Orval, desde una copia versionada de `openapi.json` (D-58) |
| Tests | xUnit + Testcontainers contra SQL Server real · Vitest + Testing Library · tests de arquitectura |
| Hosting | **En local (D-61):** Docker Compose en la PC del desarrollador, con SQL Server Express, la API y Caddy, y un túnel temporal de Cloudflare para las pruebas. Al reabrir P-18, la propuesta es un VPS con el mismo compose y Cloudflare gratis adelante |

**Estilo:** Clean Architecture en un **monolito modular** (D-37, D-38). Los proyectos son `Tato.Domain`, `Tato.Application`, `Tato.Infrastructure` y `Tato.Api`, con las dependencias hacia el dominio. Hoy hay dos módulos: **Estudios** y **Portfolio**.

- **Multi-tenancy (D-42):** `EstudioId` en las tablas del estudio, filtros con nombre de EF Core y un control en `SaveChanges`. Row-Level Security está pendiente.
- **Fechas (D-43):** en UTC, siempre con `TimeProvider`.
- **Concurrencia:** optimista, con `rowversion`. El panel recibe un 409 si alguien guardó antes.
- **Nada hardcodeado (D-34):** los parámetros de negocio, por estudio y en la base; los técnicos, en `appsettings`, con Options validadas al arrancar.
- **Front (D-56):** dos apps en un monorepo pnpm, `apps/panel` y `apps/sitio`, más `packages/api-client`. `packages/ui` está pendiente.

---

## 6. Decisiones y pendientes

### Decisiones que definen la versión 1

Todas las decisiones están en el doc 05. Las principales:

| ID | Decisión |
| --- | --- |
| D-35 | Calidad, escalabilidad y mantenibilidad antes que velocidad |
| D-37, D-38 | Clean Architecture en un monolito modular |
| D-39 | Sesión con cookie HttpOnly. JWT solo si llegan apps móviles |
| D-42 | Multi-tenancy: base compartida con `EstudioId`, filtros y Row-Level Security (pendiente) |
| D-43, D-44 | Fechas en UTC con hora argentina. Metas medibles: 95 % de las respuestas en menos de 500 ms, 99,5 % de disponibilidad, perder como máximo una hora de datos y restaurar en menos de cuatro horas |
| D-46 | El blog es la primera entrega. Su fecha, el 17/11/2026, venció |
| D-60 | La versión 1 no tiene una fecha nueva: lo que falta se ordena por prioridad en este documento |
| D-48 a D-50 | Alcance parecido a Instagram, una página por estudio y por artista, y una sola entidad Publicación |
| D-51 | Permisos por página |
| D-52 | Un dominio de la plataforma con una ruta por página |
| D-53, D-66 | Contacto con links a Instagram y WhatsApp. Consentimiento para publicar un trabajo; el blog no lo pide |
| D-55, D-56 | Altas por consola y dos apps de front |
| D-57 | Caché de salida en memoria. `max-age` de 60 segundos para los datos y de 3600 para las fotos |
| D-58 | Cliente de la API con Orval, desde `openapi.json` versionado |
| D-59 | Fotos achicadas en el navegador a 2048 px, subidas de a una y ordenadas con ↑ y ↓ |
| D-61 | Todo en local con Docker hasta que el producto esté terminado; P-18 en pausa |
| D-65, D-66 | Eliminar una publicación con sus fotos. El consentimiento, solo para los trabajos |
| D-67, D-68 | Vistas previas: los robots reciben el HTML con Open Graph, y la foto va en JPEG |
| D-79 | Una cuenta es de un estudio o de un tatuador, nunca de los dos |
| D-78 | Cada tatuador tiene su propio espacio, y puede ser parte de varios estudios. El crédito en los trabajos es opcional |
| D-77 | Un registro por visita, que se borra a los 6 meses, para las métricas de después de la versión 1 |
| D-69 a D-76 | La ampliación de la versión 1 (D-71): suspensión, temas a medida, formato de texto, mapa, visitas, tatuadores en varios estudios, y cuentas por consola con el modelo de venta |

### Pendientes de la versión 1

| ID | Tema | Qué falta |
| --- | --- | --- |
| P-18 | Hosting y dominio | **En pausa (D-61)** hasta que la app sea vendible y el estudio piloto la haya probado. Al reabrirlo: elegir el **nombre de la plataforma**, verificar el dominio y contratar el VPS. La planilla de hosting recomienda Hostinger KVM 2 en Brasil, con Hetzner CX23 como alternativa mes a mes. Hay que **recotizar**: con la cotización anterior, la renovación pagada con tarjeta en pesos se pasaba del presupuesto |
| — | Nombre del estudio | Confirmar cómo se escribe, porque de ahí sale la dirección de su página (RN-BLG-07), que después no conviene cambiar |
| — | Contenido real | Fotos con permiso de los clientes, bios, textos de «Sobre», foto o logo, ubicación y horarios. El doc 07 lo marca como el cuello de botella |
| — | Revisión del diseño | Respuesta sobre el diseño de alta fidelidad, que define los temas (D-70) |
| P-31 | Precios y cobro | Cuánto salen el usuario, el mantenimiento y un diseño a medida, y cómo se cobra. Antes de empezar a cobrar |

### Abiertos que no bloquean

- **P-25** (marca de agua) y **P-26** (permiso de los clientes): la planilla de hosting los daba por resueltos, sin marca de agua y con el permiso confirmado al publicar. Si el estudio piloto lo confirma, se cierran sin trabajo.
- **P-30** (moderación de páginas): después de la versión 1. **P-29** (artista sin estudio) se resolvió con D-75.

### Del MVP

- **P-01:** revisar el modelo de datos (R-01 a R-16, doc 04).
- **P-02 a P-08:** reglas finas de turnos y señas.
- **P-09:** celdas «A definir» de la matriz de permisos.
- **P-11 y P-12:** interfaz y validaciones de la Agenda.
- **P-13:** módulo Clientes, con los datos de salud según la Ley 25.326.

---

## 7. Historia: plan frente a realidad

| Período planeado | Objetivo | Qué pasó |
| --- | --- | --- |
| Junio a 4/10 | Requerimientos: docs 01 a 06 y planillas | Hecho |
| 5 al 25/10 | Cortes 0, 1 y 2, y los ajustes del doc 07 | Hecho, con el corte 1 adelantado (10/10) |
| 12 al 18/10 | Primer despliegue, según la planilla de hosting | No pasó |
| 26/10 al 2/11 | Terminar el backend: R-16, endpoints públicos, producción y SEO | R-16 y endpoints públicos, sí. Producción y SEO, no |
| 3 al 9/11 | Panel y primer despliegue | No pasó: hubo un cambio de PC |
| 10 al 16/11 | Sitio público y pruebas en celulares | No pasó |
| 17/11 | Online (D-46) | No se llegó. Ese día entraron la base del panel, el inicio de sesión y «Mis publicaciones» |
| 23/11 | — | Crear y editar publicaciones, el último merge |

**Lo que muestra la historia:**

- Cuando hay sesiones de trabajo, el avance es rápido y prolijo: un bloque entero por sesión.
- El atraso viene de dos cosas:
  - **pausas largas** entre sesiones;
  - **decisiones externas que nunca se cerraron:** el dominio y el servidor.

---

## 8. Riesgos y deuda técnica

### Riesgos

1. **Producción es terreno nuevo** (Docker, proxy, backups y, más adelante, Cloudflare y el servidor), y es donde más se puede trabar. Por eso conviene hacer el bloque 4 en local temprano (D-61), aunque el servidor llegue después.
2. **El repositorio es público.** Los secretos van en `deploy/.env` y el certificado en `deploy/certs/`, que el `.gitignore` de la raíz ignora: hay que mantenerlo así.
3. **Un solo desarrollador y pausas largas:** el ritmo depende de su disponibilidad.
4. **El contenido:** aunque el software esté listo, sin fotos y textos no hay portfolio para mostrar.
5. **Todo depende de la PC del desarrollador** mientras dure D-61: las pruebas del estudio piloto solo andan con ella prendida, y los datos de prueba se pierden si se rompe el disco y no hay backups fuera de ella. Al reabrir P-18, la renovación del VPS puede pasarse del presupuesto si se paga con tarjeta en pesos.
6. **El alcance del MVP:** tiene muchos pendientes de definición. Si se arranca sin cerrarlos, hay que rehacer.
7. **La ampliación de la versión 1 (D-71)** la corre varias semanas. Lo más riesgoso es D-75 (tatuadores en varios estudios), porque cambia de dónde salen el estudio y los roles de cada sesión. El diseño (D-78, D-79) deja el aislamiento por estudio como está, y el código va en cuatro PR, cada uno con el sistema andando.

### Deuda técnica

| Ítem | Detalle |
| --- | --- |
| `main` sin protección | La CI ya existe; falta activar la regla en GitHub, como dice el README («Convenciones»). |
| Túnel | Mientras dure D-61, la API acepta el host `*.trycloudflare.com` y Caddy tiene un sitio para cada túnel, el del panel y el del sitio. Se sacan al reabrir P-18 (doc 08, sección 10). |
| Backups | Programados y con la restauración probada (D-64), pero mientras dure D-61 la copia está en otro disco de la misma PC: si se pierde la PC, se pierde todo. |
| Row-Level Security | Pendiente: es la segunda línea de defensa de D-42. Con un solo estudio no urge. |
| `packages/ui` | Pendiente. Hace falta cuando el sitio comparta componentes con el panel. |
| Planillas | Las hojas Decisiones y Dominios de la planilla de hosting contradicen D-51 y D-52: todavía dicen que el estudio tiene dominio propio y que los tatuadores mandan a aprobación. |
| Wireframe de computadora | Está fuera del repositorio. |
| Tests | Hay 334 de backend y 102 de front, y pasan todos (11/12/2026). |
| Dependencias de desarrollo | Tienen vulnerabilidades conocidas (por ejemplo, el CLI de shadcn). No llegan al navegador y la CI no las frena: se revisan al actualizarlas. |

---

## 9. Opciones de rumbo

### Opción A · Cerrar la versión 1 recortada (recomendada)

Se termina lo que falta, con los recortes del doc 07 (sección 11). Lo indispensable es el encabezado con contacto, la pestaña Trabajos, el detalle y el panel de carga. Blog y «Sobre» entran si llegan.

- **A favor:**
  - Dos tercios ya están hechos, y bien.
  - La base (login, aislamiento, fotos y permisos) es la misma que usa el MVP.
  - El estudio piloto recibe algo que le sirve.
  - El despliegue también lo necesita el MVP.
- **En contra:** el motivo original de la fecha ya pasó, así que hay menos presión externa.

### Opción B · Pausar el blog y pasar al MVP de gestión

- **A favor:** es el producto que se puede vender.
- **En contra:**
  - Deja sin uso dos tercios de trabajo.
  - El MVP tiene abiertos P-01 a P-13.
  - Sin despliegue, el MVP tampoco tiene dónde correr.

**No se recomienda.**

### Opción C · Solo el panel online, y el sitio después

Se despliegan la API y el panel para que el estudio piloto cargue contenido, y el sitio llega más adelante. En los hechos, es el **primer hito de la opción A**, y conviene si el tiempo disponible es poco.

### Opción D · Simplificar la infraestructura

Por ejemplo, un servicio gestionado en lugar de un VPS. Choca con SQL Server: los gestionados son caros, y la cuota gratuita de Azure SQL no alcanza, según la planilla de stack. **No se recomienda**, salvo que el VPS se vuelva inmanejable. Por ahora no aplica: hasta que el producto esté terminado, todo corre en local (D-61).

---

## 10. Próximos pasos

Opción A, en orden de prioridad. Cada paso depende de los anteriores, salvo donde dice «en paralelo».

| # | Paso | Quién | Estado |
| --- | --- | --- | --- |
| 1 | Panel, preparación para producción en local, sitio público, vistas previas y SEO | Desarrollador | **Hecho** |
| 2 | En paralelo: el estudio piloto **carga el contenido** con lo que hay, confirma cómo se escribe su nombre y responde P-25 y P-26 | Estudio piloto | Continuo |
| 3 | **Comandos de consola** (D-76): listar y editar estudios y usuarios, cambiar la contraseña | Desarrollador | **Hecho** |
| 4 | **Formato de texto** (D-72) | Desarrollador | **Hecho** |
| 5 | **Mapa**, y ubicación y horarios para los artistas (D-73) | Desarrollador | **Hecho** |
| 6 | **Visitas** (D-74, D-77) | Desarrollador | **Hecho** |
| 7 | **Suspensión de usuarios** (D-69), con sus comandos | Desarrollador | **Hecho,** junto con el paso 3 |
| 8 | **Tatuadores en varios estudios** (D-75, D-78, D-79), en cuatro PR: las cuentas y sus espacios (hecho); la cuenta y la página propias de cada tatuador (hecho); las invitaciones y «Tatuadores del estudio» (hecho); y el crédito en los trabajos, con los links entre las páginas | Desarrollador | En curso |
| 9 | **Temas a medida** (D-70), con el diseño de alta fidelidad aprobado | Desarrollador | Pendiente |
| 10 | **Precios y cobro** (P-31) | Desarrollador | Antes de cobrar |
| 11 | **Prueba del estudio piloto** desde el celular, con los túneles temporales (doc 08, 5) | Desarrollador y estudio piloto | Continuo |
| 12 | **Reabrir P-18** cuando la app sea vendible y esté probada: nombre de la plataforma, dominio, recotizar y contratar el servidor, y llevar el mismo compose | Desarrollador y estudio piloto | 1 a 2 días, más el despliegue |
| 13 | Después de la versión 1: retomar el MVP, cerrando P-01 a P-13 con el estudio piloto | Desarrollador y estudio piloto | — |

**Para que no se vuelva a trabar:**

- No contratar nada antes del paso 12 (D-61): todo lo anterior se hace y se prueba en local.
- Sostener un ritmo regular de sesiones cortas en lugar de sesiones largas con pausas largas.
- Si el sitio se alarga, aplicar los recortes del doc 07, primero Blog y después «Sobre», y salir igual.

---

## 11. Dónde está cada cosa

| Qué | Dónde |
| --- | --- |
| Alcance de la versión 1, pantallas y reglas | `docs/07_Blog_y_Portfolio_Publico.md` |
| Decisiones, glosario y pendientes | `docs/05_Decisiones_Glosario_y_Pendientes.md` |
| Modelo de datos | `docs/04_Modelo_de_Datos_BORRADOR.md` |
| Visión y roles, reglas generales, Agenda y stack | `docs/01_Vision_Alcance_y_Roles.md`, `docs/02_Reglas_de_Negocio_Generales.md`, `docs/03_Modulo_Agenda_y_Turnos.md` y `docs/06_Stack_y_Arquitectura.md` |
| Hosting, costos y dominios | Planilla `Blog_v1_Hosting_y_Dominio.xlsx`, en el proyecto |
| Stack y metas | Planilla `Stack_Tecnologico_SaaS_Tatuajes.xlsx`, en el proyecto |
| Wireframe del sitio (celular y escritorio) | `docs/wireframes/sitio/` |
| Capturas del panel (celular y escritorio) | `docs/wireframes/panel/` |

---

## Historial de versiones

| Versión | Fecha | Cambios |
| --- | --- | --- |
| 1.22 | 22/12/2026 | Las invitaciones a un estudio (D-81), hechas: resumen y próximos pasos. Falta el crédito en los trabajos. |
| 1.21 | 21/12/2026 | **Ver página** y **Verla en el sitio** en el panel (D-80), hechos: resumen. |
| 1.20 | 21/12/2026 | La cuenta y la página propias de cada tatuador (D-79), hechas: resumen, permisos, decisiones y próximos pasos. |
| 1.19 | 21/12/2026 | Los tatuadores en varios estudios, diseñados (D-78) y en curso, en cuatro PR. Hecho el primero: las cuentas y sus espacios. |
| 1.18 | 21/12/2026 | Las visitas (D-74, D-77), hechas: resumen, entregas y próximos pasos. Siguen los tatuadores en varios estudios (D-75). |
| 1.17 | 20/12/2026 | El mapa (D-73), hecho: resumen, entregas y próximos pasos. El siguiente son las visitas (D-74). |
| 1.16 | 20/12/2026 | El formato de texto (D-72), hecho: resumen, entregas y próximos pasos. El siguiente es el mapa (D-73). |
| 1.15 | 17/12/2026 | Los comandos de consola (D-76) y la suspensión (D-69), hechos: resumen, entregas y próximos pasos. El siguiente es el formato de texto (D-72). |
| 1.14 | 17/12/2026 | La ampliación de la versión 1 (D-71) y sus decisiones, D-69 a D-76: resumen, entregas, estado, pendientes (P-31), riesgos y próximos pasos. |
| 1.13 | 13/12/2026 | El sitemap y `robots.txt`: el paso de las vistas previas y el SEO, hecho. La portada de la raíz, para después. |
| 1.12 | 12/12/2026 | Las vistas previas, hechas (D-67, D-68). |
| 1.11 | 12/12/2026 | El sitio, también por el túnel, para probarlo en celulares. |
| 1.10 | 12/12/2026 | D-65: eliminar una publicación. |
| 1.9 | 12/12/2026 | D-66: el consentimiento, solo para los trabajos. |
| 1.8 | 12/12/2026 | El panel en la computadora, con sus capturas en `docs/wireframes/panel/`. |
| 1.7 | 12/12/2026 | El sitio público, hecho según el wireframe. |
| 1.6 | 12/12/2026 | El wireframe del sitio, también para el escritorio: `docs/wireframes/sitio/` se separa en `celular/` y `escritorio/`. |
| 1.5 | 11/12/2026 | El bloque 5, «Mi página», hecho: el panel queda completo para la versión 1. |
| 1.4 | 11/12/2026 | La CI, las dependencias vulnerables al día y lo que falta para proteger `main`. |
| 1.3 | 11/12/2026 | El bloque 4, hecho en local (D-61 a D-64): compose, backups, túnel y doc 08. |
| 1.2 | 11/12/2026 | El bloque 4 en curso: la API, lista para correr detrás del proxy (D-62). |
| 1.1 | 11/12/2026 | Todo en local hasta que el producto esté terminado (D-61): P-18 en pausa, «Mi página» pasa primero y el bloque 4 se hace con Docker Compose en la PC. |
| 1.0 | 11/12/2026 | Primera versión: estado de la versión 1 frente al plan, riesgos, deuda técnica, opciones de rumbo y próximos pasos por prioridad, sin fechas comprometidas (D-60). |
