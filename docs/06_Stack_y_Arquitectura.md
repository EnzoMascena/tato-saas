# Documento 06 · Stack tecnológico y arquitectura

Tecnologías, estilo arquitectónico, integraciones, seguridad, escalabilidad y patrones.

| Versión | Fecha | Estado | Relacionados |
| --- | --- | --- | --- |
| 1.5 | 11 de diciembre de 2026 | Aprobado (hosting en pausa, D-61) | Docs 01, 03, 04, 05, 07, 08 y 09 · planilla del stack |

> **Novedades de la versión 1.3:** se suma lo que trae el blog (doc 07): el módulo Portfolio, el sitio público con su dirección por página y su HTML con metadatos para las vistas previas (sección 3.4), las fotos con NetVips y el cliente de la API con Orval (D-58).

Define cómo se construye el sistema. Las reglas de negocio de los documentos 02 y 03 no dependen de nada de lo que está acá: la arquitectura está al servicio de esas reglas, no al revés.

---

## 1. Principios rectores

- **Calidad antes que velocidad:** se prioriza que el sistema sea escalable y mantenible por sobre terminarlo rápido (D-35).
- **Nada hardcodeado:** los parámetros de negocio se configuran por estudio, y los técnicos, en la configuración del entorno (D-34).
- **Patrones con propósito:** se usan cuando resuelven un problema concreto del dominio, no por cumplir (D-36).
- **El dominio no depende de nada externo:** ni del framework, ni de la base de datos, ni de los proveedores (D-37).
- **Seguro por defecto:** todo está cerrado salvo lo que se habilita explícitamente.

---

## 2. Stack tecnológico

| Capa | Tecnología | Versión | Estado |
| --- | --- | --- | --- |
| Backend | ASP.NET Core Web API con controladores | .NET 10 LTS | Decidido |
| Base de datos | SQL Server | 2025 | Decidido |
| Acceso a datos | EF Core, code-first con migraciones | 10 | Decidido |
| Autenticación | ASP.NET Core Identity con cookie HttpOnly (JWT solo para apps móviles o API pública) | — | Decidido |
| Tareas automáticas | BackgroundService; Hangfire cuando lleguen WhatsApp y los recordatorios | — | Decidido |
| Frontend | React con TypeScript | 19.2 | Decidido |
| Build y runtime | Vite sobre Node.js | Vite 8 · Node 24 LTS | Decidido |
| Front: ruteo, datos y formularios | React Router · TanStack Query · React Hook Form + Zod | — | Decidido |
| Interfaz | Tailwind CSS + shadcn/ui | — | Decidido |
| Calendario | FullCalendar, vista mensual | — | Decidido |
| Cliente de la API | Generado con Orval desde una copia versionada del OpenAPI (D-58) | — | Implementado |
| Documentación de la API | OpenAPI nativo, con Swagger UI solo en desarrollo | — | Implementado |
| Fotos | NetVips (libvips): WebP en miniatura, galería y detalle, sin metadatos (RN-BLG-05) | — | Implementado |
| Archivos | Puerto de almacenamiento: disco local en desarrollo; disco del servidor o almacenamiento de objetos (Azure Blob o compatible con S3) en producción | — | Decidido |
| Tests | xUnit + Testcontainers · Vitest + Testing Library · tests de arquitectura | — | Decidido |

Versiones, fechas de soporte y fuentes: planilla Stack_Tecnologico_SaaS_Tatuajes.xlsx. No se usan MediatR, AutoMapper ni Fluent Assertions: cambiaron a licencias comerciales y no hacen falta.

---

## 3. Estilo arquitectónico: Clean Architecture en un monolito modular

Se adopta **Clean Architecture** (D-37): el dominio está en el centro y las dependencias apuntan siempre hacia adentro. La diferencia con la arquitectura en capas tradicional es clave: allí la lógica de negocio depende del acceso a datos; acá el dominio no conoce a EF Core, a ASP.NET ni a Mercado Pago. Define interfaces, llamadas **puertos**, y la infraestructura las implementa con **adaptadores**. Por eso encaja con un sistema que va a integrar varias APIs externas: cada una es un adaptador intercambiable.

La solución se organiza además como **monolito modular** (D-38): un único despliegue, dividido en módulos de negocio con fronteras claras. Para este tamaño es la opción más escalable: se escala agregando instancias detrás de un balanceador y, si algún módulo lo necesitara, se puede extraer a un servicio aparte sin rehacer el resto. Los microservicios se descartan por ahora (sección 10).

```mermaid
flowchart TB
    subgraph navegador["Navegador"]
        web("<b>Web</b><br/>React + TypeScript (SPA)")
    end
    subgraph servidor["Servidor · monolito modular (un solo despliegue)"]
        api("<b>Api</b><br/>controladores · autenticación · middleware")
        app("<b>Application</b><br/>casos de uso · puertos (interfaces)")
        infra("<b>Infrastructure</b><br/>EF Core · Identity · adaptadores · outbox · tareas")
        domain("<b>Domain</b><br/>entidades · reglas RN · estados · eventos")
    end
    subgraph externos["Servicios externos"]
        mp("Mercado Pago")
        sql[("SQL Server")]
        objetos("Almacenamiento<br/>de objetos")
        wa("WhatsApp<br/>Cloud API")
    end
    web -->|"HTTPS + cookie"| api
    api --> app
    api -.->|"solo para componer"| infra
    infra -->|"implementa puertos"| app
    app --> domain
    infra --> domain
    infra -.- mp
    infra -.- sql
    infra -.- objetos
    infra -.- wa
    domain ~~~ externos

    classDef capa fill:#eaf0f8,stroke:#1f3a5f,color:#1a1a1a
    classDef dominio fill:#1f3a5f,stroke:#1f3a5f,color:#ffffff
    classDef externo fill:#ffffff,stroke:#1f3a5f,color:#1a1a1a
    class web,api,app,infra capa
    class domain dominio
    class mp,sql,objetos,wa externo
    style navegador fill:none,stroke:#6b8cb5,stroke-dasharray:5 5
    style servidor fill:none,stroke:#6b8cb5
    style externos fill:none,stroke:#6b8cb5,stroke-dasharray:5 5
```

*Figura 1. Proyectos de la solución. Las flechas sólidas son dependencias de código y apuntan siempre hacia el dominio. Infrastructure implementa los puertos que define Application.*

### 3.1 Proyectos y regla de dependencias

| Proyecto | Responsabilidad | Depende de |
| --- | --- | --- |
| Domain | Entidades, objetos de valor, estados (State), especificaciones, eventos de dominio y reglas RN. Sin paquetes externos. | Nada |
| Application | Casos de uso (comandos y consultas), puertos, validación de entrada, autorización por recurso y DTOs. | Domain |
| Infrastructure | EF Core y SQL Server, Identity, almacenamiento de archivos, adaptadores de Mercado Pago y WhatsApp, outbox y tareas automáticas. | Application y Domain |
| Api | Controladores, autenticación, middleware (errores, límite de intentos, cabeceras de seguridad), OpenAPI y composición de dependencias. | Application; Infrastructure solo para componer |
| Web | SPA en React y TypeScript. Consume la API con el cliente generado desde OpenAPI. | Api, por HTTP |

### 3.2 Módulos de negocio

| Módulo | Contenido |
| --- | --- |
| Estudios e identidad | Estudios (tenants), usuarios, roles, perfiles y configuración del estudio. |
| Portfolio | Publicaciones (trabajos y blog), fotos y páginas públicas (doc 07). Primera entrega. |
| Clientes | Fichas de clientes (detalle en P-13). |
| Agenda | Señas, turnos, calendario, reagendamientos y automatizaciones (doc 03). |
| Tatuajes | Tatuajes, sesiones, walk-ins, co-tatuadores y fotos (doc 02). |
| Notificaciones | Campanita in-app; después, email y WhatsApp. |
| Pagos (post-MVP) | Integración con Mercado Pago. |

Cada módulo es una carpeta dentro de cada proyecto. Un módulo no accede a las tablas ni a las clases internas de otro: se comunica mediante casos de uso o eventos. La regla de dependencias y las fronteras entre módulos se verifican con tests de arquitectura (por ejemplo, NetArchTest o ArchUnitNET), que fallan si alguien las rompe.

### 3.3 Escrituras y lecturas

Las escrituras pasan por el modelo de dominio, que es donde viven las reglas. Las lecturas pesadas, como el calendario mensual o los listados, usan consultas de solo lectura que devuelven directamente los datos que necesita la pantalla. Es una separación liviana entre comandos y consultas: mejora el rendimiento sin duplicar bases ni sumar infraestructura.

### 3.4 Sitio público

Llega con el blog (doc 07).

- **Dos aplicaciones de front** en el mismo repositorio (D-56): el sitio, liviano y sin login, y el panel, que crece hasta ser la app del MVP.
- **Dirección por página** (D-52): un dominio de la plataforma con una ruta por página, que sale del nombre que elige cada uno y no cambia sola (RN-BLG-07). El panel va en el subdominio `panel`.
- **Endpoints públicos** sin sesión y de solo lectura: solo sale lo visible y lo Publicado, y nunca datos de clientes (RN-BLG-01, RN-BLG-02). Son la única excepción al filtro por estudio de la sesión: el estudio sale de la dirección de la página.
- **Caché** (D-57): la caché de salida de ASP.NET Core, en memoria, que se vacía con cualquier cambio desde el panel. Cloudflare guarda las fotos.
- **Vistas previas:** WhatsApp, Instagram y Facebook no ejecutan JavaScript. Por eso la API entrega el HTML de cada página y de cada publicación con su título, descripción y foto (Open Graph), más el sitemap. La foto de la vista previa va en un JPEG liviano, porque WhatsApp descarta las imágenes pesadas.

---

## 4. Multi-tenancy (D-42)

- Una sola base y esquema compartido, con una columna EstudioId en todas las tablas del estudio y con índices que empiezan por EstudioId.
- El estudio se toma de la sesión autenticada del usuario, nunca de un dato que mande el navegador.
- Los filtros de consulta con nombre de EF Core 10 aplican el filtro por estudio en todas las consultas, así que olvidarse un WHERE no expone datos de otro estudio.
- Segunda línea de defensa: Row-Level Security de SQL Server, que filtra en el propio motor aunque el código falle.
- Tests automáticos que verifican que un estudio no puede leer ni modificar datos de otro.

---

## 5. Configuración por estudio: nada hardcodeado

- Los parámetros de negocio viven en la configuración de cada estudio, con valores por defecto: días de vencimiento de la seña (14) y máximo de reagendamientos (2), más los que surjan (D-34; entidad propuesta en el doc 04).
- Estilos y zonas del cuerpo pasan a ser catálogos por estudio con valores iniciales, en lugar de texto libre (R-11).
- Las reglas se aplican mediante políticas (patrón Strategy) que leen esa configuración.
- Los parámetros técnicos (conexiones, proveedor de archivos, credenciales de APIs) van en la configuración del entorno, tipados con el patrón Options de .NET.
- **Límite:** las reglas de los estados no son configuración, son comportamiento, y van en código (patrón State). Hacer todo configurable termina siendo otro sistema dentro del sistema.
- **Fechas (D-43):** se guardan en UTC y se muestran en hora y formato argentinos (dd/mm/aaaa, 24 h). Cada estudio tiene su zona horaria, con Argentina por defecto (America/Argentina/Buenos_Aires), y las reglas como «00:00 del día siguiente» (RN-TUR-06) usan esa hora local. Así la regla no se dispara a las 21:00 si el servidor corre en UTC, y un estudio de otro país funciona sin cambios. En los tests se usa el TimeProvider de .NET para simular el reloj.

---

## 6. Integraciones externas

### 6.1 Puertos y adaptadores

El dominio y los casos de uso hablan con interfaces propias. Cada proveedor es un adaptador en Infrastructure que traduce entre su modelo y el nuestro, de modo que los estados de pago de Mercado Pago, por ejemplo, nunca entran al dominio. Cambiar de proveedor o simularlo en los tests no toca el dominio.

| Puerto | Para qué | Adaptadores |
| --- | --- | --- |
| IPasarelaPagos | Cobrar señas y consultar el estado de un pago. | Mercado Pago (post-MVP). |
| IMensajeria | Avisar a clientes y tatuadores. | In-app (MVP); email y WhatsApp (post-MVP). |
| IAlmacenamientoArchivos | Guardar fotos y comprobantes. | Disco local en desarrollo; Azure Blob o compatible con S3 en producción. |
| TimeProvider (de .NET) | Obtener la fecha y la hora actuales. | Reloj real; reloj simulado en los tests. |

### 6.2 Mensajes salientes con outbox

Cuando un caso de uso debe disparar algo externo, como un aviso por WhatsApp, guarda el mensaje en una tabla outbox dentro de la misma transacción que los datos. Un proceso en segundo plano lo envía y reintenta si falla. Así no se pierden mensajes si el proveedor está caído y no se envían avisos de operaciones que se revirtieron. Se implementa con el primer canal externo; en el MVP, las notificaciones in-app se guardan directamente en la misma transacción.

### 6.3 Webhooks entrantes

- **Validar la firma antes de procesar.** Mercado Pago envía en el encabezado x-signature una firma que se valida con la clave secreta de la aplicación. WhatsApp firma cada aviso con HMAC-SHA256 usando el App Secret en el encabezado X-Hub-Signature-256, calculado sobre el cuerpo crudo del pedido.
- **Responder rápido** y procesar en segundo plano.
- **Idempotencia:** guardar el identificador de cada evento para no procesarlo dos veces.
- **No confiar solo en el aviso:** ante un pago, consultar su estado real al proveedor.

### 6.4 Resiliencia

Todas las llamadas salientes usan HttpClientFactory con el manejador de resiliencia estándar de .NET: reintentos con espera creciente, tiempos máximos y corte de circuito cuando el proveedor falla de forma repetida.

```mermaid
flowchart LR
    subgraph salientes["Mensajes salientes (outbox)"]
        direction TB
        casoUso("Caso de uso<br/>(por ejemplo, turno modificado)") --> outbox[("SQL Server<br/>datos + mensaje en outbox<br/>(misma transacción)")]
        outbox --> envio("Proceso en segundo plano<br/>envía y reintenta con espera")
        envio --> adaptadorWa("Adaptador WhatsApp")
        adaptadorWa --> apiWa("API de WhatsApp")
    end
    subgraph entrantes["Notificaciones entrantes (webhooks)"]
        direction TB
        mp("Mercado Pago") --> endpoint("Endpoint de webhook<br/>valida la firma y responde rápido")
        endpoint --> eventos[("Eventos recibidos<br/>(descarta duplicados)")]
        eventos --> confirmar("Caso de uso<br/>«Confirmar pago de seña»")
        confirmar --> adaptadorMp("Adaptador Mercado Pago<br/>consulta el estado real del pago")
    end
    salientes ~~~ entrantes

    classDef paso fill:#eaf0f8,stroke:#1f3a5f,color:#1a1a1a
    classDef externo fill:#ffffff,stroke:#1f3a5f,color:#1a1a1a,stroke-dasharray:5 5
    class casoUso,outbox,envio,adaptadorWa,endpoint,eventos,confirmar,adaptadorMp paso
    class apiWa,mp externo
    style salientes fill:none,stroke:#6b8cb5
    style entrantes fill:none,stroke:#6b8cb5
```

*Figura 2. Flujos de integración: mensajes salientes con outbox y webhooks entrantes con validación de firma e idempotencia.*

---

## 7. Seguridad

### 7.1 Autenticación: usuarios y contraseñas

- ASP.NET Core Identity guarda las contraseñas con hash y sal (PBKDF2); nunca en texto plano ni de forma reversible.
- Bloqueo de la cuenta tras varios intentos fallidos y límite de intentos por IP en el login, con el rate limiting nativo de ASP.NET Core.
- Doble factor: fuera del MVP (D-41). Identity ya lo soporta, así que se activa por configuración cuando la app crezca, empezando por los Dueños.
- Confirmación de email y recuperación de contraseña con tokens de un solo uso y con vencimiento.
- Sesión en cookie HttpOnly, Secure y SameSite (D-39), con expiración por inactividad, y protección CSRF (antiforgery) en todo lo que modifica datos. JWT solo se suma si aparecen apps móviles o una API pública; ASP.NET Core permite que ambos esquemas convivan.

### 7.2 Autorización en tres niveles

- **Rol:** Dueño, Tatuador o Administrativo, con políticas de ASP.NET Core.
- **Estudio:** todo acceso se filtra por el EstudioId de la sesión (sección 4).
- **Recurso:** reglas de propiedad, como que un Tatuador solo edita sus turnos o que ve un panel reducido en los ajenos (RN-CAL-04). Se aplican en los casos de uso: la interfaz oculta lo que no corresponde, pero la que decide es la API.

### 7.3 Datos, secretos y privacidad

- HTTPS obligatorio (HSTS) y cabeceras de seguridad.
- Secretos (cadenas de conexión, credenciales de Mercado Pago y WhatsApp) fuera del repositorio: user-secrets en desarrollo; variables de entorno o un gestor de secretos en producción.
- Claves de Data Protection, que cifran las cookies, guardadas en un almacenamiento compartido, para que las sesiones sobrevivan a los reinicios y funcionen con varias instancias. Hoy, en una carpeta montada como volumen (D-62).
- Fotos y comprobantes en almacenamiento privado, servidos con enlaces temporales firmados; nunca públicos.
- Datos personales: la Ley 25.326 sigue vigente. El proyecto de nueva ley presentado en julio de 2026 todavía no genera obligaciones. La ley considera sensibles, entre otros, los datos de salud, y nadie puede ser obligado a proporcionarlos. Por eso los datos médicos de los clientes (alergias, medicación) serán opcionales, con consentimiento, acceso restringido y cifrado de columnas a evaluar (R-13, P-13).
- Antes de comercializar el sistema a otros estudios, hacer una consulta legal (roles de responsable y encargado del tratamiento, registro de bases de datos, consentimiento). Este documento no es asesoramiento legal.
- Backups automáticos con pruebas de restauración periódicas: completo por día y del registro por hora, con copia fuera de los volúmenes (D-64, doc 08).

### 7.4 Auditoría y monitoreo

- Registro de auditoría: quién hizo qué y cuándo en turnos, señas, tatuajes y montos (amplía RN-SEN-06).
- Logs estructurados, sin datos personales ni secretos.
- Alertas ante picos de intentos de login fallidos o de errores.

### 7.5 Proceso

- Checklist de referencia: OWASP ASVS, nivel 2.
- Dependabot y escaneo de secretos en GitHub; las dependencias vulnerables frenan la integración continua.
- Tests de seguridad en los casos críticos: aislamiento entre estudios, permisos por rol y por recurso, y validación de webhooks.

---

## 8. Escalabilidad

- API sin estado: cualquier instancia atiende cualquier pedido, así que se escala agregando instancias.
- Archivos fuera del servidor, en almacenamiento de objetos.
- Índices por EstudioId, paginación en todos los listados y consultas de lectura optimizadas (sección 3.3).
- Tareas automáticas idempotentes; con varias instancias, coordinadas con Hangfire o un bloqueo distribuido.
- Concurrencia optimista (rowversion) y validación de superposición de turnos a prueba de pedidos simultáneos (P-12).
- Caché distribuida y backplane de SignalR (Redis o un servicio gestionado) recién cuando haya varias instancias.

### 8.1 Metas medibles (D-44)

| Meta | Objetivo inicial | Cómo se verifica |
| --- | --- | --- |
| Capacidad | 100 estudios y 500 usuarios en el primer año. | Datos de prueba a esa escala. |
| Usuarios simultáneos | 50, sin que baje el rendimiento. | Prueba de carga antes del piloto. |
| Velocidad de la API | El 95 % de las respuestas en menos de 500 ms. | Métricas del servidor y prueba de carga. |
| Calendario mensual | Carga en menos de 1 segundo. | Prueba de carga sobre la consulta del calendario. |
| Disponibilidad | 99,5 % mensual: como máximo unas 3,6 horas de caída por mes. | Monitor externo de disponibilidad. |
| Backups | Pérdida máxima de 1 hora de datos; restauración en menos de 4 horas. | Prueba de restauración periódica. |

Son metas holgadas para el piloto y se revisan cuando crezca la cantidad de estudios. Con SQL Server Express, perder como máximo una hora de datos exige backups del registro de transacciones programados desde la aplicación o el sistema operativo, porque Express no incluye SQL Server Agent.

---

## 9. Patrones de diseño

Catálogo de patrones adoptados (D-36). Cada uno responde a un problema concreto del dominio.

| Patrón | Dónde | Para qué |
| --- | --- | --- |
| State | Turno | Encapsula qué operaciones permite cada estado. Cambiar una transición (P-02, P-04) toca una sola clase. |
| Flyweight | Estados del turno | Una instancia compartida por estado; en la base se guarda solo una columna. |
| Métodos de fábrica | Creación de Tatuaje | CrearDesdeTurno y CrearWalkIn aplican las reglas de cada origen (RN-TAT-09, RN-TAT-10, RN-COT-01); el constructor es privado. |
| Fábrica de dominio | Tatuaje con co-tatuadores | Cuando crear exige consultar la disponibilidad de otros tatuadores (RN-COT-03). |
| Builder | Tests | Datos de prueba legibles. No se usa en las entidades: una ficha incompleta es válida. |
| Strategy | Políticas del estudio | Vencimiento de la seña, reagendamientos y, si hace falta, señas de varias sesiones (P-06). |
| Specification | Ficha completa | La misma regla (RN-TAT-06) marca la ficha y filtra la pestaña «Tatuajes incompletos» directamente en la base. |
| Observer (eventos de dominio) | Notificaciones | El dominio publica hechos («turno modificado») y los manejadores avisan: in-app hoy, WhatsApp después (RN-NOT-02). |
| Adapter | Integraciones y archivos | Puertos y adaptadores (sección 6.1). |
| Outbox | Mensajes salientes | Envío confiable con reintentos (sección 6.2). |
| Options | Configuración técnica | Parámetros del entorno tipados, sin valores escritos en el código. |

Ejemplo de State combinado con EF Core: el estado se persiste como una columna simple y el comportamiento se resuelve a partir de ella. La política del estudio llega por parámetro (Strategy).

```csharp
public sealed class Turno
{
    public EstadoTurno Estado { get; private set; }                    // EF Core lo guarda como columna
    private IEstadoTurno Comportamiento => EstadosTurno.Para(Estado);  // una instancia por estado

    public void Reagendar(FranjaHoraria nueva, IPoliticaSena politica)
        => Comportamiento.Reagendar(this, nueva, politica);
    public void Cancelar() => Comportamiento.Cancelar(this);
    internal void PasarA(EstadoTurno nuevo) => Estado = nuevo;
}
```

### Descartados

- **State para Tatuaje**, por ahora: tres estados casi sin comportamiento distinto; alcanza con un enum y validaciones.
- **Repositorio genérico**: EF Core ya cumple ese rol. Repositorios específicos solo donde sumen, por ejemplo para buscar superposiciones.
- **Singleton manual**: lo reemplaza el ciclo de vida del contenedor de dependencias.
- **MediatR y AutoMapper**: alcanza con servicios simples y mapeo manual o Mapperly.

---

## 10. Lo que no se hace por ahora

| Qué | Cuándo se reconsidera |
| --- | --- |
| Microservicios | Cuando un módulo necesite escalar o desplegarse por separado, con métricas que lo justifiquen. |
| Cola de mensajes (RabbitMQ, Azure Service Bus) | Cuando el outbox con un proceso en segundo plano no alcance. |
| Kubernetes | Cuando haya varias instancias y servicios que orquestar. |
| Base de datos por estudio | Si un estudio grande exige aislamiento físico de sus datos. |
| Caché distribuida (Redis) | Cuando haya varias instancias y lecturas repetidas costosas. |

---

## 11. Validación (P-17) y pendientes

| Punto | Decisión |
| --- | --- |
| Monolito modular | Aprobado (D-38). |
| Sesión | Cookie HttpOnly; JWT solo para apps móviles o API pública (D-39). |
| Interfaz | Tailwind CSS + shadcn/ui (D-40). |
| Doble factor | Fuera del MVP; se activa cuando la app crezca, empezando por los Dueños (D-41). |
| Row-Level Security | Sí, como segunda línea de defensa (D-42). |
| Fechas | UTC por dentro; hora y formato argentinos en pantalla; Argentina por defecto (D-43). |
| Metas medibles | Sección 8.1 (D-44). |
| Hosting del piloto | En pausa (D-61): hasta que el producto esté terminado, todo corre en local con Docker Compose (SQL Server Express, API y Caddy), y el estudio piloto prueba con un túnel temporal. Al reabrir P-18, la propuesta es un servidor alquilado (VPS) con el mismo compose y Cloudflare adelante, con un presupuesto de hasta 30.000 ARS por mes. El compose está en `deploy/`, y cómo se usa, en el doc 08. |

---

## Fuentes

- Mercado Pago Developers, «Webhooks» (validación con x-signature): <https://www.mercadopago.com.ar/developers/es/docs/checkout-pro-orders/resources/notifications/webhooks>
- Hookdeck, guía de webhooks de WhatsApp (X-Hub-Signature-256): <https://hookdeck.com/webhooks/platforms/guide-to-whatsapp-webhooks-features-and-best-practices>
- Ley 25.326 de Protección de los Datos Personales (texto): <https://www.unc.edu.ar/sites/default/files/Ley-de-Proteccion-de-Datos-Personales-Nro-25326.pdf>
- Abogados.com.ar, proyecto de nueva ley de datos personales (julio de 2026): <https://abogados.com.ar/nuevo-proyecto-de-ley-de-proteccion-de-datos-personales/39762>

---

## Historial de versiones

| Versión | Fecha | Cambios |
| --- | --- | --- |
| 1.5 | 11/12/2026 | Las claves de Data Protection en un volumen (D-62), los backups (D-64) y el compose del doc 08. |
| 1.4 | 11/12/2026 | Hosting del piloto en pausa: todo en local hasta que el producto esté terminado (D-61). |
| 1.3 | 11/12/2026 | El blog: módulo Portfolio, sitio público (sección 3.4), fotos con NetVips, Orval (D-58) y Swagger UI en desarrollo. Propuesta de hosting en P-18. |
| 1.2 | 16/10/2026 | Pasa a Markdown, en `docs/` del repositorio, sin cambios de contenido. Las figuras pasan a Mermaid. |
| 1.1 | 4/10/2026 | Se validan todos los puntos que estaban a confirmar: monolito modular, sesión con cookie, Tailwind con shadcn/ui, doble factor fuera del MVP, Row-Level Security, fechas en UTC con hora argentina y metas medibles (nueva sección 8.1). Solo queda pendiente el hosting del piloto (P-18). |
| 1.0 | 4/10/2026 | Versión inicial. |
