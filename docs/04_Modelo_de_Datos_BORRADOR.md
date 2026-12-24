# Documento 04 · Modelo de datos

Entidades, atributos, relaciones y puntos a revisar.

| Versión | Fecha | Estado | Relacionados |
| --- | --- | --- | --- |
| 1.15 | 24 de diciembre de 2026 | Versión 1 implementada · MVP en borrador, pendiente de revisión (P-01) | Docs 02, 03, 05, 06 y 07 |

> **Estado:** la parte de la versión 1 (blog y base del sistema, sección 2) refleja lo implementado en los cortes 1 y 2. La Página pública está implementada, con sus dos fotos (R-16). La parte del MVP (sección 3) sigue en borrador y pendiente de revisión (P-01): es un punto de partida para la discusión, no el diseño final. Las reglas de negocio de los documentos 02, 03 y 07 tienen prioridad sobre este documento.

> **Novedades de la versión 1.3:**
> - Las entidades de la versión 1, tal como quedaron implementadas: Estudio, Usuario, CuentaUsuario, Tatuador, Estilo, ZonaCuerpo, Publicación y Foto.
> - La propuesta de Página pública, y el tipo de publicación y el texto de 2200 caracteres (doc 07, versión 2.0).
> - Se resuelven R-01, R-07, R-09, R-10 y R-11, R-04 en parte, y se suman R-14 a R-16.
> - Los diagramas pasan a Mermaid, dentro del documento.

---

## 1. Principios de diseño acordados

- **Multi-tenant (D-42):** toda la información pertenece a un estudio y queda aislada de los demás. Para eso se usan EstudioId en todas las tablas del estudio, filtros con nombre de EF Core y un control al guardar que impide escribir datos de otro estudio. Row-Level Security, como segunda línea de defensa, está pendiente.
- **Identificadores:** IDs internos (UUID) generados por el dominio, separados de los números correlativos legibles (nº de seña, nº de turno del estudio, nº de turno del tatuador).
- **Sin borrados operativos:** turnos cancelados o indefinidos y tatuajes cancelados cambian de estado y quedan en el historial. Las publicaciones se ocultan (RN-BLG-06) y los valores de los catálogos se desactivan. La excepción: una publicación se puede eliminar, con sus fotos y sus archivos (D-65).
- **Saldos calculados:** el saldo pendiente no se almacena; se calcula en vivo.
- **Roles validados en la aplicación:** los roles son banderas del integrante (R-01, D-78), y el dominio rechaza las combinaciones no permitidas: Tatuador no va con ningún otro (D-79).
- **Configuración por estudio (D-34):** los parámetros de negocio son columnas del estudio, con valores por defecto (R-10).
- **Fechas en UTC (D-43):** se guardan en UTC y se muestran en la zona horaria del estudio, con Argentina por defecto.
- **Concurrencia optimista:** las entidades que editan varios usuarios llevan un token de versión (rowversion), para que un cambio no pise a otro. En un agregado, la fila raíz se actualiza en cada guardado, así la versión se controla aunque solo cambien sus hijos.
- **Agregados:** la Publicación es la raíz de sus fotos. Las fotos se agregan, se ordenan y se quitan solo a través de ella, para que sus reglas no se puedan saltear.
- **Archivos fuera de la base:** la base guarda el Id y las medidas de cada foto. Los archivos se guardan con el puerto de almacenamiento, con la clave `estudios/{estudio}/fotos/{foto}/{tamaño}.webp` las de las publicaciones y `estudios/{estudio}/paginas/{foto}/{tamaño}.webp` las de las páginas (R-16).

---

## 2. Versión 1: blog y base del sistema

### 2.1 Diagrama

```mermaid
erDiagram
    ESTUDIO ||--o{ INTEGRANTE : tiene
    USUARIO ||--o{ INTEGRANTE : "es parte de un estudio como"
    ESTUDIO ||--o{ INVITACION : genera
    USUARIO ||--|| CUENTA_USUARIO : "inicia sesión con"
    ESTUDIO ||--o{ ESTILO : define
    ESTUDIO ||--o{ ZONA_CUERPO : define
    ESTUDIO ||--o{ PUBLICACION : tiene
    PUBLICACION ||--o{ FOTO : tiene
    PUBLICACION ||--o{ CREDITO : "la hicieron"
    USUARIO ||--o{ CREDITO : recibe
    ESTILO |o--o{ PUBLICACION : clasifica
    ZONA_CUERPO |o--o{ PUBLICACION : ubica
    ESTUDIO ||--o| PAGINA_PUBLICA : "tiene"

    ESTUDIO {
        uuid id PK
        enum tipo
        string nombre
        string plan
        string zona_horaria
        int dias_vencimiento_sena
        int max_reagendamientos
        int max_fotos_por_publicacion
    }
    USUARIO {
        uuid id PK
        string email UK
        string nombre
        bool suspendido
    }
    INTEGRANTE {
        uuid estudio_id PK, FK
        uuid usuario_id PK, FK
        flags roles
        datetimeoffset se_sumo_en
        datetimeoffset se_fue_en
    }
    INVITACION {
        uuid id PK
        uuid estudio_id FK
        uuid creada_por FK
        string huella_codigo UK
        datetimeoffset creada_en
        datetimeoffset vence_en
        datetimeoffset usada_en
        uuid usada_por FK
    }
    CUENTA_USUARIO {
        uuid id PK
        string email
        string password_hash
    }
    ESTILO {
        uuid id PK
        uuid estudio_id FK
        string nombre
        bool activo
    }
    ZONA_CUERPO {
        uuid id PK
        uuid estudio_id FK
        string nombre
        bool activo
    }
    PUBLICACION {
        uuid id PK
        uuid estudio_id FK
        enum tipo
        string titulo
        string descripcion
        date fecha_trabajo
        uuid estilo_id FK
        uuid zona_cuerpo_id FK
        bool destacada
        enum estado
        uuid consentimiento_confirmado_por
        datetime consentimiento_confirmado_en
        uuid creada_por
        datetime creada_en
        datetime actualizada_en
        datetime publicada_en
        rowversion version
    }
    FOTO {
        uuid id PK
        uuid estudio_id FK
        uuid publicacion_id FK
        int orden
        int ancho
        int alto
        datetime subida_en
    }
    CREDITO {
        uuid publicacion_id PK, FK
        uuid usuario_id PK
        uuid estudio_id
    }
    PAGINA_PUBLICA {
        uuid id PK
        uuid estudio_id FK
        bool es_del_estudio
        string direccion UK
        string nombre
        string bio
        uuid foto_id
        int foto_ancho
        int foto_alto
        string instagram
        string whatsapp
        string sobre_texto
        uuid foto_sobre_id
        int foto_sobre_ancho
        int foto_sobre_alto
        string ubicacion
        string horarios
        bool visible
        rowversion version
    }
```

### 2.2 Entidades

| Entidad | Atributos | Notas | Estado |
| --- | --- | --- | --- |
| Estudio | id, tipo (Estudio o Tatuador), nombre (hasta 100), plan (hasta 50), zona_horaria (identificador IANA, Argentina por defecto), dias_vencimiento_sena (14), max_reagendamientos (2), max_fotos_por_publicacion (10) | Tenant raíz: un espacio, que es de un estudio o de un solo tatuador (D-78, D-79). El tipo no cambia. La configuración del estudio son columnas propias (R-10). | Implementada |
| Usuario | id, email (único, hasta 256), nombre (hasta 100), suspendido (sí o no) | Una persona con cuenta en la plataforma. Ocupa un asiento. Suspendido, no puede iniciar sesión (D-69). No es de un estudio: con la sesión de uno, se ven solo sus integrantes (D-42, D-78). | Implementada |
| Integrante | estudio_id, usuario_id, roles (Dueño y Administrativo, combinables; Tatuador, solo), se_sumo_en, se_fue_en (opcional) | En qué espacio está cada usuario, y con qué roles (D-78, D-79). Un tatuador es el Dueño de su espacio, y el rol Tatuador es el del que se sumó a un estudio con una invitación. Irse no borra: queda se_fue_en, y si vuelve, la misma fila empieza de nuevo. Los roles son banderas (R-01). La sesión es siempre la de su propio espacio, el único donde no es Tatuador (D-81). | Implementada |
| Invitación | id, estudio_id, creada_por (usuario), huella_codigo (SHA-256 del código del link, única), creada_en, vence_en, usada_en y usada_por (opcionales) | El link para sumar un tatuador a un estudio (D-78, D-81). Sirve una sola vez: usada_en es además el control de concurrencia, así dos pedidos a la vez no la usan dos veces. Vence a los 7 días (RN-BLG-16). | Implementada |
| CuentaUsuario | id (el mismo que el del Usuario), email, hash de la contraseña, intentos fallidos y bloqueo | Tabla de ASP.NET Core Identity para iniciar sesión (R-09). El dominio no la conoce. | Implementada |
| Estilo y ZonaCuerpo | id, estudio_id, nombre (hasta 50, único dentro del estudio), activo | Catálogos por estudio: cada uno arranca con 13 estilos y 16 zonas, y después los adapta. No se borran: se desactivan (R-11). | Implementadas |
| Publicación | id, estudio_id, tipo (Trabajo o Blog), titulo (hasta 120), descripcion (hasta 2200), fecha_trabajo, estilo_id, zona_cuerpo_id, destacada, estado (Borrador, Publicada u Oculta), consentimiento_confirmado_por, consentimiento_confirmado_en, creada_por, creada_en, actualizada_en, publicada_en, version | Va a la página de su espacio (RN-BLG-12). destacada es «fijada» (RN-BLG-13). publicada_en guarda la primera vez que se publicó: no cambia al ocultar y volver a publicar. | Implementada |
| Foto | id, estudio_id, publicacion_id, orden (0 es la portada), ancho, alto, subida_en | Solo se cambia a través de su Publicación. El ancho y el alto son los de la versión de detalle. | Implementada |
| Crédito | publicacion_id, usuario_id, estudio_id | Un tatuador que hizo un trabajo de un estudio (RN-BLG-15). estudio_id es el que lo publicó. Solo se cambia a través de su Publicación, y se borra con ella. Se mantiene si el tatuador se va. usuario_id no es clave foránea: es de otro módulo, y lo controla el caso de uso, como el estilo. | Implementada |
| Página pública | id, estudio_id, es_del_estudio, direccion, nombre, bio, foto, instagram, whatsapp, sobre_texto, foto_sobre, ubicacion, horarios, mapa, visible, version | Una por espacio (D-79). Detalle en la sección 2.3. | Implementada |
| Visita | id (número en orden de llegada), estudio_id, pagina_id, publicacion_id (vacío si se visitó la página), fecha_hora, pais (código de dos letras, opcional), origen (Directo, Instagram, WhatsApp, Google u Otra web) | Se borra a los 6 meses, o con su publicación. No guarda la IP ni nada de quién fue (D-77). | Implementada |
| ContadorVisitas | publicacion_id, estudio_id, cantidad | Una fila por publicación con visitas: el número del ojito. No baja al borrar las visitas viejas (D-77). | Implementada |

### 2.3 Página pública

| Atributo | Regla |
| --- | --- |
| es_del_estudio | Si es de un estudio o de un tatuador, según la cuenta que la crea (D-79). No cambia. Repite el tipo del Estudio, porque el módulo de las páginas no usa las clases del otro. |
| direccion | Única en toda la plataforma (RN-BLG-07). Minúsculas, números y guiones, de 3 a 40 caracteres. No puede ser una palabra reservada de la plataforma, como `api`, `panel` o `login`. Se arma a partir del nombre y no cambia sola si después cambia el nombre. |
| nombre | Hasta 100 caracteres. Lo elige el estudio o el artista. |
| bio | Hasta 150 caracteres, como la bio de Instagram. |
| foto | Foto o logo del encabezado. Opcional. Se guardan su Id, su ancho y su alto, y los archivos van aparte, con su propia clave (sección 1). Reemplazarla es subir otra, con otro Id; los archivos de la anterior se borran después de guardar (R-16). |
| instagram | Usuario sin @, hasta 30 caracteres. |
| whatsapp | Número en formato internacional, por ejemplo +5492215550000. |
| sobre_texto | Hasta 2200 caracteres. |
| foto_sobre | La foto de «Sobre». Opcional, y se guarda igual que foto (R-16). |
| ubicacion, horarios | Texto libre, en todas las páginas: también las de los artistas (D-73). |
| mapa | El lugar en Google Maps (R-19): el link que se cargó, la latitud y la longitud con seis decimales, y el zoom. Opcional: cuatro columnas que admiten null, como las fotos. |
| visible | La página no aparece en el sitio hasta que se habilita. |

La pestaña «Sobre» enlaza la página de un estudio con las de los tatuadores que están hoy en él, y al revés, según los Integrantes. No se guarda nada en la página: se calcula al leerla, y salen solo las visibles (D-82).

### 2.4 Relaciones y cardinalidades

| Relación | Cardinalidad | Nota |
| --- | --- | --- |
| Estudio — Usuario | N a M (Integrante) | La cuenta de un estudio está en un solo espacio; la de un tatuador, en el suyo y en los estudios a los que se sumó (D-78, D-79). El de un tatuador tiene un solo usuario. Combinaciones de roles válidas: Dueño; Administrativo; Dueño + Administrativo; Tatuador (D-79). |
| Usuario — CuentaUsuario | 1 a 1 | Comparten el Id. |
| Estudio — Estilo / ZonaCuerpo | 1 a N | |
| Estudio — Publicación | 1 a N | |
| Publicación — Foto | 1 a N | Hasta el máximo del estudio (10 por defecto). Para publicar hace falta al menos una (RN-BLG-04). |
| Publicación — Usuario | N a M (Crédito) | Quiénes hicieron el trabajo. Opcional, y solo en los trabajos de un estudio (RN-BLG-15). |
| Estilo / ZonaCuerpo — Publicación | 0..1 a N | Opcionales. El front de la versión 1 no los usa. |
| Estudio — Página pública | 1 a 0..1 | Una sola por espacio (D-49, D-79). |

---

## 3. MVP de gestión (borrador)

### 3.1 Entidades

Estudio, Usuario e Integrante están en la sección 2.2. Los roles no tienen tabla propia (R-01). Este borrador todavía usa el perfil Tatuador, que se eliminó con D-79 (R-21).

| Entidad | Atributos | Notas |
| --- | --- | --- |
| Cliente | id, estudio_id, nombre, dni, telefono | El resto de la ficha se define en P-13. |
| Seña | id, nro_sena, cliente_id, usuario_registro_id, porcentaje, monto, foto_comprobante, fecha_pago | Origina el turno (1 a 1). fecha_pago permite calcular el vencimiento según el plazo del estudio. |
| Turno | id, nro_turno_estudio, nro_turno_tatuador, sena_id, cliente_id, fecha, hora_inicio, hora_fin, duracion_aproximada, monto_acordado, estado, reagendamientos | Estados y reglas en el documento 03. |
| TurnoTatuador | turno_id, tatuador_id, rol (principal o co-tatuador) | Base del bloqueo de calendario. |
| Tatuaje | id, cliente_id, descripcion, zona, medidas, estilo, monto_total, estado, ficha_completa | Fotos de referencia: ver R-04. Zona y estilo pueden usar los catálogos de la versión 1 (R-11). |
| TatuajeTatuador | tatuaje_id, tatuador_id, rol (responsable o co-tatuador), porcentaje | Exactamente un responsable por tatuaje. |
| Sesión | id, tatuaje_id, turno_id (opcional), fecha_hora, monto_cobrado, notas | turno_id vacío = walk-in. Fotos de avance: ver R-04. |

**Entidades propuestas, todavía sin discutir**

- **Notificación** (id, usuario_id, tipo, mensaje, leída, fecha): necesaria para la campanita in-app (RN-NOT-01).
- **Fotos del MVP** (referencia del tatuaje, avance por sesión, comprobante de seña): ver R-04.
- **MensajeSaliente** (outbox) y **EventoRecibido** (webhooks ya procesados): tablas técnicas de integración (doc 06, sección 6).
- **RegistroAuditoria** (usuario_id, entidad, acción, fecha, detalle): quién hizo qué y cuándo (doc 06, sección 7.4).

### 3.2 Relaciones y cardinalidades

| Relación | Cardinalidad | Nota |
| --- | --- | --- |
| Estudio — Cliente | 1 a N | |
| Usuario — Seña | 1 a N | Quién registró la seña. |
| Cliente — Seña | 1 a N | |
| Seña — Turno | 1 a 1 | Reagendar no crea otro turno (opción A). |
| Cliente — Turno | 1 a N | |
| Turno — Tatuador | N a M (TurnoTatuador) | Un principal más co-tatuadores. |
| Cliente — Tatuaje | 1 a N | |
| Tatuaje — Tatuador | N a M (TatuajeTatuador) | Un responsable más co-tatuadores con porcentaje. |
| Tatuaje — Sesión | 1 a N | |
| Turno — Sesión | 0..1 a N | Un turno puede producir varias sesiones; una sesión sin turno es un walk-in. |

### 3.3 Diagrama

```mermaid
erDiagram
    ESTUDIO }o--o{ USUARIO : "tiene integrantes"
    ESTUDIO ||--o{ CLIENTE : tiene
    USUARIO ||--o| TATUADOR : "puede tener"
    USUARIO ||--o{ SENA : registra
    CLIENTE ||--o{ SENA : paga
    SENA ||--|| TURNO : origina
    CLIENTE ||--o{ TURNO : agenda
    TURNO ||--|{ TURNO_TATUADOR : "atendido por"
    TATUADOR ||--o{ TURNO_TATUADOR : atiende
    CLIENTE ||--o{ TATUAJE : tiene
    TATUAJE ||--|{ TATUAJE_TATUADOR : "asignado a"
    TATUADOR ||--o{ TATUAJE_TATUADOR : "trabaja en"
    TATUAJE ||--o{ SESION : "se ejecuta en"
    TURNO |o--o{ SESION : produce

    CLIENTE {
        uuid id PK
        uuid estudio_id FK
        string nombre
        string dni
        string telefono
    }
    SENA {
        uuid id PK
        int nro_sena
        uuid cliente_id FK
        uuid usuario_registro_id FK
        decimal porcentaje
        decimal monto
        string foto_comprobante
        datetime fecha_pago
    }
    TURNO {
        uuid id PK
        int nro_turno_estudio
        int nro_turno_tatuador
        uuid sena_id FK
        uuid cliente_id FK
        date fecha
        time hora_inicio
        time hora_fin
        int duracion_aproximada
        decimal monto_acordado
        string estado
        int reagendamientos
    }
    TURNO_TATUADOR {
        uuid turno_id FK
        uuid tatuador_id FK
        string rol
    }
    TATUAJE {
        uuid id PK
        uuid cliente_id FK
        string descripcion
        string zona
        string medidas
        string estilo
        decimal monto_total
        string estado
        bool ficha_completa
    }
    TATUAJE_TATUADOR {
        uuid tatuaje_id FK
        uuid tatuador_id FK
        string rol
        decimal porcentaje
    }
    SESION {
        uuid id PK
        uuid tatuaje_id FK
        uuid turno_id FK
        datetime fecha_hora
        decimal monto_cobrado
        string notas
    }
```

---

## 4. Puntos a revisar

| ID | Punto | Estado |
| --- | --- | --- |
| R-01 | Roles: perfiles como tablas separadas (Dueño, Tatuador, Administrativo) frente a roles por usuario más la tabla Tatuador para los datos profesionales. | Resuelto: los roles son banderas, primero del Usuario y desde D-78 del Integrante, sin tablas propias: el perfil Tatuador se eliminó con D-79. |
| R-02 | cliente_id aparece en Seña y en Turno: decidir si se mantiene la redundancia o se deriva. | Abierto |
| R-03 | Los co-tatuadores viven en dos lugares: TurnoTatuador (bloqueo de agenda) y TatuajeTatuador (porcentajes). Definir cómo se sincronizan, por ejemplo cuando un co-tatuador participa solo de algunas sesiones. | Abierto |
| R-04 | Fotos como entidad propia: del blog, referencia del tatuaje, avance por sesión y comprobante de seña. | En parte: las fotos del blog son la entidad Foto, hija de la Publicación. Las del MVP siguen abiertas. |
| R-05 | ficha_completa: ¿campo guardado o calculado a partir de los campos obligatorios? | Abierto |
| R-06 | hora_fin frente a duracion_aproximada (ver P-05). | Abierto |
| R-07 | Aislamiento multi-tenant con estudio_id en todas las tablas del estudio (D-42). | Resuelto en el modelo y en el código. Falta Row-Level Security. |
| R-08 | Señas y montos en tatuajes de varias sesiones (ver P-06). | Abierto |
| R-09 | Cómo se vinculan las tablas de ASP.NET Core Identity con Usuario y los perfiles. | Resuelto: CuentaUsuario comparte el Id con el Usuario. No se usan las tablas de roles de Identity: los roles salen del Usuario. |
| R-10 | ConfiguracionEstudio: tabla 1 a 1 con Estudio o columnas dentro de Estudio. | Resuelto: columnas dentro de Estudio. |
| R-11 | Estilo y zona del cuerpo: pasar de texto libre a catálogos por estudio. | Resuelto: catálogos por estudio, con valores iniciales. |
| R-12 | Tablas técnicas (outbox, eventos recibidos, auditoría y claves de cifrado de las sesiones): ubicación y tiempo de retención. | Abierto |
| R-13 | Cifrado de las columnas con datos sensibles de clientes, según lo que se defina en P-13. | Abierto |
| R-14 | Tema visual de cada página pública (colores, tipografías, ornamentos): columnas en la Página pública o una tabla aparte. | Definido por D-70: cada página guarda qué tema usa (uno a medida o el base), y los temas viven en el código del sitio. Se cierra en el bloque de temas |
| R-15 | Datos repetidos entre Tatuador y Página pública (nombre artístico, bio, Instagram). | Resuelto por D-79: el perfil Tatuador se elimina, y esos datos son los de la página. |
| R-16 | La foto o logo y la foto de «Sobre» de cada página reutilizan el procesamiento de fotos (WebP en varios tamaños), con claves propias en el almacenamiento. | Resuelto: cada una es un objeto de valor (Id, ancho y alto) en tres columnas que admiten null de la Página pública. Se procesan como las de las publicaciones, con la clave `estudios/{estudio}/paginas/{foto}/{tamaño}.webp`. |
| R-17 | Tatuadores en varios estudios (D-75, D-78). El Estudio suma un tipo: estudio o tatuador, que es un espacio de una sola persona. El Usuario deja de tener estudio y roles, que pasan a **Integrante** (estudio, usuario, roles, cuándo se sumó y cuándo se fue). Se suman **Invitación** (estudio, quién la generó, cuándo vence y si ya se usó) y **Crédito** (publicación y tatuador). El aislamiento (D-42) no cambia. | Resuelto, en cuatro PR (doc 09, 10): Integrante, con el estudio, el usuario, los roles y cuándo se sumó y se fue; el tipo del Estudio, el espacio propio de cada tatuador (D-79), la Invitación (D-81) y el Crédito (D-82). |
| R-18 | Visitas (D-74): un contador por publicación y por día, sin datos de quién la vio. | Resuelto por D-77: un registro por visita, que se borra a los 6 meses, y un contador por publicación, aparte de ella para que una visita no le cambie la versión a quien la está editando. |
| R-19 | Ubicación de las páginas (D-73): el link de Google Maps y sus coordenadas, y la ubicación y los horarios también en las páginas de los artistas. | Resuelto: un objeto de valor en la Página pública (Mapa_Link, Mapa_Latitud, Mapa_Longitud y Mapa_Zoom), que la API completa al guardar el link. La ubicación y los horarios, en todas las páginas. |
| R-20 | Suspensión de usuarios (D-69): un estado en el usuario, que se controla al iniciar sesión. | Resuelto: una columna `Suspendido` en Usuario. Se controla después de la contraseña, y al suspender se cierran las sesiones abiertas. |
| R-21 | El MVP asigna los turnos y los tatuajes al perfil Tatuador (TurnoTatuador y TatuajeTatuador), que se eliminó con D-79. Hay que definir a qué apuntan. | Abierto: al retomar el MVP |

---

## Historial de versiones

| Versión | Fecha | Cambios |
| --- | --- | --- |
| 1.15 | 24/12/2026 | Entra el Crédito, y se resuelve R-17 (D-82). |
| 1.14 | 22/12/2026 | D-81: entra la Invitación, y el Integrante suma cuándo se sumó y cuándo se fue (R-17). |
| 1.13 | 21/12/2026 | D-79: el Estudio suma el tipo, y cada espacio tiene una sola página. Se van el perfil Tatuador (se resuelve R-15) y el tatuador_id de la Página pública y de la Publicación. Punto R-21. |
| 1.12 | 21/12/2026 | R-17 queda diseñado (D-78): espacios, integrantes, invitaciones y créditos. Entra Integrante, con el estudio y los roles que tenía el Usuario. |
| 1.11 | 21/12/2026 | Se resuelve R-18 con las tablas Visita y ContadorVisitas (D-77). |
| 1.10 | 20/12/2026 | Se resuelve R-19: la Página pública suma el mapa, y la ubicación y los horarios van en todas las páginas (D-73). |
| 1.9 | 17/12/2026 | Se resuelve R-20: Usuario suma la columna `Suspendido` (D-69). |
| 1.8 | 17/12/2026 | Puntos R-17 a R-20 por la ampliación de la versión 1 (D-71): tatuadores en varios estudios, visitas, ubicación con mapa y suspensión. R-14 queda definido por D-70. |
| 1.7 | 12/12/2026 | Una publicación se puede eliminar, con sus fotos (D-65): la excepción a «sin borrados operativos». |
| 1.6 | 29/10/2026 | Se resuelve R-16: la foto o logo y la foto de «Sobre» de cada página, con su clave en el almacenamiento. sobre_foto pasa a llamarse foto_sobre, como en el código. |
| 1.5 | 29/10/2026 | El estado de la Publicación queda al día: el tipo y el texto de 2200 caracteres ya estaban implementados. |
| 1.4 | 16/10/2026 | Página pública implementada (tabla PaginasPublicas), sin sus fotos (R-16). |
| 1.3 | 16/10/2026 | Entidades de la versión 1 tal como quedaron implementadas en los cortes 1 y 2. Propuesta de Página pública. Tipo de publicación y texto de 2200 caracteres (doc 07, 2.0). Se resuelven R-01, R-07, R-09, R-10 y R-11, R-04 en parte, y se suman R-14 a R-16. Diagramas en Mermaid. Pasa a Markdown, en `docs/` del repositorio. |
| 1.1 y 1.2 | 4/10/2026 | Principios de configuración por estudio, fechas en UTC (D-43) y concurrencia optimista. El aislamiento por estudio queda decidido (D-42). Entidades propuestas y puntos R-09 a R-13. |
| 1.0 | 3/10/2026 | Modelo inicial en borrador. |
