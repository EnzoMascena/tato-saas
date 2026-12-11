# Documento 01 · Visión, alcance y roles

Qué es el producto, para quién, qué entra en el MVP y quién puede hacer qué.

| Versión | Fecha | Estado | Relacionados |
| --- | --- | --- | --- |
| 1.3 | 16 de octubre de 2026 | Aprobado (salvo ítems «A definir») | Docs 02 a 06 |

> **Novedades de la versión 1.3:** pasa a Markdown, en `docs/` del repositorio, sin cambios de contenido.

---

## Cómo usar este conjunto de documentos

Este documento forma parte de un set de seis que consolida la ingeniería de requerimientos del proyecto. Están pensados para cargarse como conocimiento de un Proyecto de Claude y para actualizarse a medida que avance el relevamiento.

| Documento | Contenido |
| --- | --- |
| 01 · Visión, alcance y roles | Qué es el producto, contexto, alcance del MVP, roles y matriz de permisos. |
| 02 · Reglas de negocio generales | Tatuajes, co-tatuadores, sesiones y walk-ins, visibilidad, clientes y notificaciones. |
| 03 · Módulo Agenda y Turnos | Calendario, señas, turnos, estados, reagendamientos, montos y flujo de punta a punta. |
| 04 · Modelo de datos (borrador) | Entidades, atributos, relaciones y puntos a revisar. No es un diseño cerrado. |
| 05 · Decisiones, glosario y pendientes | Por qué se decidió cada cosa, vocabulario del dominio, temas abiertos y próximos pasos. |
| 06 · Stack y arquitectura | Tecnologías, estilo arquitectónico, integraciones, seguridad, escalabilidad y patrones de diseño. |

> **Convenciones.** RN-xxx = regla de negocio · D-xx = decisión · P-xx = pendiente · R-xx = punto de revisión del modelo de datos. Los documentos 02 y 03 son la fuente de verdad de las reglas; el 05 explica por qué se decidió cada cosa y el 06 define cómo se construye el sistema. Lo marcado como «A definir» o «a confirmar» todavía no está cerrado.

---

## 1. Visión general

Plataforma web SaaS multi-tenant para la gestión operativa de estudios de tatuajes. Centraliza la agenda, las señas, los clientes y el historial de cada tatuaje (sesiones, fotos y comprobantes de pago), y le da al dueño visibilidad sobre todo lo que hace cada tatuador.

Cada estudio que contrata el servicio funciona como un tenant aislado: sus usuarios, clientes, turnos, señas, tatuajes y sesiones no son visibles para ningún otro estudio.

---

## 2. Contexto y estudio piloto

El primer estudio en usar el sistema es el de la hermana del desarrollador, que actúa como usuaria tester. El estudio es de ella y de su pareja: ambos son dueños y tatuadores, y la pareja también colabora con el desarrollo.

Aunque el piloto es un único estudio, el producto se diseña desde el día uno para muchos estudios, que pueden operar de maneras distintas. Por ejemplo, el estudio piloto no trabaja con walk-ins, pero los estudios grandes sí, y el sistema los soporta.

Lo que el dueño necesita ver: el historial de tatuajes de cada tatuador, las señas, las sesiones de cada tatuaje, las fotos y los comprobantes de pago. Más adelante, cuánto genera cada tatuador para liquidar el porcentaje de cada uno (módulo de Finanzas).

---

## 3. Contexto de mercado y decisiones de producto

- **Competidores y plantillas relevados:** Fresha, Linework, Gendu, Vagaro, WorkDo Dash (con add-on de tatuajes) y Quebix, además de plantillas de marketplace.
- **Decisión:** desarrollo propio, con el stack y la arquitectura del documento 06 (D-33 y D-37).
- **Integraciones indispensables para el mercado argentino:** WhatsApp y Mercado Pago. No forman parte del MVP del piloto: en el MVP las notificaciones son solo in-app y la seña se registra manualmente con foto del comprobante.
- **Idea a futuro:** integrar modelos de lenguaje (LLMs) locales en el producto.

---

## 4. Modelo de negocio

Facturación por usuario (asiento). Un Dueño que además ejerce como Tatuador y/o Administrativo ocupa un solo asiento. Cada usuario con rol Tatuador o Administrativo ocupa su propio asiento. Planes y precios: a definir.

---

## 5. Alcance

### 5.1 Incluido en el MVP

- **Agenda y Turnos**, incluido el registro de señas (doc 03).
- **Administración de Clientes** (detalle pendiente, P-13).
- **Gestión de Tatuajes**: estados, fichas, fotos y co-tatuadores (doc 02).
- **Sesiones**, incluidos los walk-ins (sesiones sin turno previo).
- **Roles y permisos** (sección 6 y 7 de este documento).
- **Notificaciones in-app**: campanita con contador.

### 5.2 Fuera del MVP (planificado)

- **Blog / Portfolio público**, visible para visitantes. Se precargará con los tatuajes finalizados y tendrá la opción «Publicar en blog».
- **Módulo de Finanzas**: ingresos por tatuador, liquidación de porcentajes y reportes (solo Dueño).
- **Notificaciones por email y WhatsApp.**
- **Integración con Mercado Pago.**
- **Reserva online** por parte de los clientes.
- **Doble factor de autenticación**, empezando por los Dueños (D-41).

### 5.3 Ideas sin priorizar

Surgidas en la exploración inicial: cotizador, inventario de insumos, acciones de marketing (cumpleaños, referidos), soporte multi-sucursal e integración de LLMs locales.

---

## 6. Roles

### 6.1 Dueño

Superusuario del estudio: puede ver y hacer todo. Puede acumular los perfiles de Tatuador y Administrativo en la misma cuenta y al mismo tiempo; al activar el perfil Tatuador se genera su registro de tatuador con los datos ya cargados. Es el único rol con acceso al futuro módulo de Finanzas. Un estudio puede tener varios Dueños, porque muchos estudios son sociedades.

### 6.2 Tatuador

Rol exclusivo: un usuario Tatuador no puede tener otro rol. Gestiona sus turnos y ve sus tatuajes en proceso y finalizados (un tatuaje grande puede llevar varias sesiones), sus clientes y sus datos. Ve el calendario general del estudio con la información básica de los turnos de sus compañeros y los tatuajes finalizados de todo el estudio. Puede crear clientes y registrar señas. Recibe una notificación in-app cuando otro usuario modifica uno de sus turnos.

### 6.3 Administrativo

Rol exclusivo: un usuario Administrativo no puede ser Tatuador. Existe porque los tatuadores, como artistas, no suelen cargar datos en detalle: el Administrativo se comunica con los clientes y mantiene todo en orden. Puede modificar todo lo relacionado con los turnos de cualquier tatuador y editar los tatuajes (por ejemplo, completar las fichas que el tatuador dejó solo con foto y medidas). Crea clientes, registra señas y anota el dinero que hizo cada tatuador, pero no ve datos acumulados ni el historial de dinero.

### 6.4 Visitante

Fuera del MVP. Podrá navegar el blog público del estudio sin registrarse.

---

## 7. Matriz de permisos (MVP)

Todos los permisos se limitan al estudio del usuario. **Propios** = turnos o tatuajes en los que el tatuador participa (como principal, responsable o co-tatuador). Las celdas «A definir» se cierran en P-09.

| Acción | Dueño | Administrativo | Tatuador |
| --- | --- | --- | --- |
| Ver el calendario general del estudio | Sí | Sí | Sí, sin detalle de turnos ajenos |
| Ver el detalle completo de un turno | Todos | Todos | Propios |
| Crear, editar, reagendar o cancelar turnos | Todos | Todos | Propios |
| Registrar señas | Sí | Sí | Sí |
| Crear clientes | Sí | Sí | Sí |
| Ver y editar clientes | Todos | Todos | Propios (a definir, P-13) |
| Crear tatuajes | Sí | A definir | Sí |
| Editar y completar fichas de tatuajes | Todos | Todos | Propios |
| Ver tatuajes Finalizados del estudio | Sí | Sí | Sí |
| Ver tatuajes En Proceso o Cancelados ajenos | Sí | Sí | No |
| Agregar co-tatuadores y definir porcentajes | Sí | A definir | Si es el responsable |
| Registrar montos cobrados | Sí | Sí | A definir |
| Pestaña «Tatuajes incompletos» | Sí | Sí | No |
| Ver acumulados e historial financiero (módulo futuro) | Sí | No | No |
| Gestionar usuarios y asientos del estudio | Sí (a confirmar) | No | No |

---

## Historial de versiones

| Versión | Fecha | Cambios |
| --- | --- | --- |
| 1.3 | 16/10/2026 | Pasa a Markdown, en `docs/` del repositorio, sin cambios de contenido. |
| 1.1 y 1.2 | 4/10/2026 | Se suma el documento 06 (stack y arquitectura), se confirma el desarrollo propio con el stack elegido y el doble factor de autenticación queda fuera del MVP (D-41). |
| 1.0 | 3/10/2026 | Versión inicial. |
