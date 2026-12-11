# Documento 03 · Módulo Agenda y Turnos

Calendario, señas, turnos, estados, reagendamientos y montos.

| Versión | Fecha | Estado | Relacionados |
| --- | --- | --- | --- |
| 1.2 | 16 de octubre de 2026 | Aprobado (salvo ítems «a confirmar») | Docs 02, 04, 05 y 06 |

> **Novedades de la versión 1.2:** pasa a Markdown, en `docs/` del repositorio, sin cambios de contenido. La máquina de estados del turno pasa a Mermaid, dentro del documento.

Especificación funcional del módulo. Se organiza en tres bloques: el calendario, la seña y el turno. La seña es el punto de partida: **sin seña pagada no existe turno**. Los walk-ins quedan por fuera de este circuito porque no tienen turno ni seña.

---

## 1. Calendario

| ID | Regla |
| --- | --- |
| RN-CAL-01 | Vista **mensual** al estilo Google Calendar, que es la referencia explícita para el diseño. Es la misma vista para todos los roles. |
| RN-CAL-02 | Cada turno se muestra en su día con el **nombre y la imagen del tatuador** y la **hora**. |
| RN-CAL-03 | Navegación entre meses y años lo más parecida posible a Google Calendar: botón «Hoy», flechas de mes anterior y siguiente, y selector de mes y año. |
| RN-CAL-04 | Lo que se ve al hacer clic en un turno depende del rol: |

| Quién hace clic | Sobre qué turno | Qué ve |
| --- | --- | --- |
| Dueño o Administrativo | Cualquiera | Detalle completo, con opciones de edición. |
| Tatuador | Propio | Detalle completo, con opciones de edición. |
| Tatuador | De otro tatuador | Panel reducido: tatuador asignado, hora de inicio, hora de fin, duración aproximada y estado. No ve cliente, descripción del tatuaje, monto ni seña. Alcanza para coordinar entre colegas sin exponer datos. |

| ID | Regla |
| --- | --- |
| RN-CAL-05 | El bloqueo de co-tatuación (RN-COT-05) se muestra en el calendario del co-tatuador hasta que termina el turno. |
| RN-CAL-06 | Los walk-ins aparecen de forma retroactiva como eventos ya ocurridos (RN-SES-05). |

---

## 2. Seña

La seña tiene su propio apartado porque es más importante que el turno en sí: sin ella, el turno no existe.

### 2.1 Reglas

| ID | Regla |
| --- | --- |
| RN-SEN-01 | El turno se crea una vez que la seña está paga y en base a ella. |
| RN-SEN-02 | Se cobra únicamente cuando ya se sabe que la persona se va a tatuar. Es un **pago único**: no admite pagos parciales. |
| RN-SEN-03 | **No es reembolsable:** una vez pagada, el cliente no puede recuperarla. |
| RN-SEN-04 | Se puede transferir a otra fecha hasta un **máximo configurable por estudio** (por defecto, 2 veces): con el valor por defecto, el cliente tiene 3 oportunidades (la fecha original y 2 reagendamientos). Si las agota y no se tatúa, pierde la seña y debe pagar una nueva para volver a agendar. |
| RN-SEN-05 | **Vence a los días corridos que defina el estudio, contados desde la fecha de pago** (por defecto, 14): si en ese plazo el cliente no se tatuó, la pierde. Se aplica además del tope de reagendamientos. Motivo: evitar señas pagadas para tatuarse dentro de un año. |
| RN-SEN-06 | Cualquier usuario puede registrar una seña (los tatuadores también agendan turnos con seña) y queda registrado quién la cargó. El Administrativo es responsable de que todo esté en orden. |
| RN-SEN-07 | El monto de la seña se calcula como un porcentaje del monto total acordado del tatuaje. |
| RN-SEN-08 | Los walk-ins no tienen seña. |

### 2.2 Datos de la seña

| Campo | Descripción |
| --- | --- |
| Nº de seña | Correlativo legible dentro del estudio. |
| Usuario que la registró | Cualquier usuario del estudio. |
| Cliente | Cliente que paga la seña. |
| Porcentaje | Porcentaje aplicado sobre el monto total acordado. |
| Monto de la seña | Resultado del porcentaje; se guarda como el monto efectivamente cobrado. |
| Comprobante | Foto del comprobante de pago. |
| Fecha de pago | Necesaria para calcular el vencimiento (RN-SEN-05). |

> **Cambio respecto de la propuesta original.** El monto restante del tatuaje («cantidadTato») no se guarda en la seña: se calcula en vivo (RN-MON-04). El monto total acordado se guarda en el turno (RN-MON-01).

---

## 3. Turno

### 3.1 Datos del turno

| Campo | Descripción |
| --- | --- |
| Nº de seña | Seña que originó el turno (relación 1 a 1). |
| Nº de turno del estudio | Correlativo ascendente de todos los turnos del estudio. |
| Nº de turno del tatuador | Correlativo de los turnos del tatuador principal dentro del estudio. |
| Cliente | Cliente del turno. |
| Tatuador principal | Tatuador al que pertenece el turno. |
| Co-tatuadores | Cero o más (RN-COT). |
| Fecha | Día del turno. |
| Hora de inicio y hora de fin | Franja del turno (definición pendiente, P-05). |
| Duración aproximada | Estimación total; el tatuaje puede durar más o menos. |
| Monto acordado | Precio pactado al agendar; queda congelado (RN-MON-01). |
| Estado | En espera, En proceso, Finalizado, Cancelado o Indefinido. |
| Reagendamientos | Contador desde 0 hasta el máximo configurado por el estudio (RN-TUR-04). |

### 3.2 Estados

| Estado | Significado | Cómo se llega |
| --- | --- | --- |
| En espera | Turno agendado: todavía no llegó el momento o el cliente aún no se presentó. | Al crearse el turno o al reagendarlo. |
| En proceso | El turno se está realizando. | Manual, cuando el cliente se presenta y empieza la sesión (a confirmar, P-04). |
| Finalizado | El turno se realizó y la sesión terminó. | Manual (disparador a confirmar, P-04). |
| Cancelado | El cliente avisó que no podía venir. | Manual, por un usuario con permiso sobre el turno. |
| Indefinido | La seña se perdió: el cliente no cumplió las condiciones (no vino, agotó los reagendamientos o venció el plazo de la seña). | Automático: lo aplica el sistema. |

```mermaid
flowchart LR
    inicio((" ")) -->|"seña paga"| espera("En espera")
    espera -->|"manual:<br/>llega el cliente"| proceso("En proceso")
    proceso -->|"manual:<br/>termina la sesión"| finalizado("Finalizado")
    espera -->|"manual:<br/>el cliente avisa"| cancelado("Cancelado")
    cancelado -.->|"reagendar si quedan<br/>y la seña está vigente<br/>(a confirmar, P-02)"| espera
    cancelado -->|"automático:<br/>seña vencida<br/>(plazo del estudio)"| indefinido("Indefinido<br/>(seña perdida)")
    espera -->|"automático: ausencia<br/>(00:00 del día siguiente)<br/>o seña vencida"| indefinido
    espera --- reagendar["reagendar<br/>(hasta el máximo configurado)"] --> espera

    classDef punto fill:#1f3a5f,stroke:#1f3a5f
    classDef activo fill:#eaf0f8,stroke:#1f3a5f,color:#1a1a1a
    classDef ok fill:#e6f4ea,stroke:#2e7d32,color:#1a1a1a
    classDef aviso fill:#fdf3d7,stroke:#b8860b,color:#1a1a1a
    classDef perdida fill:#fde8e8,stroke:#b42318,color:#1a1a1a
    classDef etiqueta fill:none,stroke:none
    class inicio punto
    class espera,proceso activo
    class finalizado ok
    class cancelado aviso
    class indefinido perdida
    class reagendar etiqueta
    linkStyle 5,6 stroke:#d92d20,stroke-width:2px
```

*Figura 1. Máquina de estados del turno. Líneas rojas: transiciones automáticas. Línea punteada: interpretación a confirmar (P-02).*

### 3.3 Transiciones

- **En espera → En proceso:** manual, cuando llega el cliente.
- **En proceso → Finalizado:** manual, cuando termina la sesión.
- **En espera → Cancelado:** manual, cuando el cliente avisa que no puede venir.
- **En espera → En espera (nueva fecha):** reagendamiento; el contador suma 1, con el tope configurado por el estudio (por defecto, 2).
- **Cancelado → En espera:** reagendamiento, si quedan reagendamientos y la seña sigue vigente (interpretación a confirmar, P-02).
- **En espera → Indefinido:** automático, a las 00:00 (hora local del estudio) del día siguiente a la fecha del turno.
- **En espera o Cancelado → Indefinido:** automático, al vencer el plazo de la seña (por defecto, 14 días desde el pago) sin que el cliente se haya tatuado.
- **Finalizado** e **Indefinido** son estados finales.

### 3.4 Reglas del turno

| ID | Regla |
| --- | --- |
| RN-TUR-01 | Cada turno nace de una seña pagada. La relación seña–turno es 1 a 1: reagendar no crea un turno nuevo (RN-TUR-04). |
| RN-TUR-02 | Los números de turno (del estudio y del tatuador) son correlativos legibles para las personas, independientes del identificador interno. |
| RN-TUR-03 | Los turnos Cancelados e Indefinidos se guardan igual en la base de datos: permiten saber cuántos reagendamientos quedan y conservar el historial. |
| RN-TUR-04 | **Reagendar modifica el mismo turno** (opción A): se actualizan fecha y horario y se incrementa el contador de reagendamientos. Al intentar superar el máximo configurado, el sistema lo bloquea. |
| RN-TUR-05 | **Cancelado es siempre manual** (el cliente avisa o el estudio decide). Es un cierre ordenado: mientras queden reagendamientos y la seña no haya vencido, el cliente puede volver reagendando el mismo turno. |
| RN-TUR-06 | **Indefinido es siempre automático** y significa seña perdida. Se dispara (a) por ausencia, a las 00:00 (hora local del estudio) del día siguiente al turno si seguía En espera, o (b) por vencimiento, al cumplirse el plazo de la seña sin haberse tatuado. Se usa el día siguiente y no el final del mismo día para dar margen a llegadas tarde u olvidos de marcar «En proceso». |
| RN-TUR-07 | El Tatuador crea y gestiona sus propios turnos; el Dueño y el Administrativo, los de cualquier tatuador. Si alguien distinto del tatuador modifica un turno, se le notifica (RN-NOT-02). |
| RN-TUR-08 | Se pueden crear tatuajes en base a un turno en cualquier estado salvo Cancelado e Indefinido (RN-TAT-09). |
| RN-TUR-09 | Un tatuador no puede tener turnos superpuestos, incluidas las franjas bloqueadas por co-tatuación, salvo los turnos propios anteriores al bloqueo (RN-COT-05). Regla derivada; el detalle de validaciones está pendiente (P-12). |

---

## 4. Montos y saldo

| ID | Regla |
| --- | --- |
| RN-MON-01 | El **monto acordado** vive en el turno: es el precio pactado al agendar, la base sobre la que se calcula la seña, y queda congelado como registro histórico. |
| RN-MON-02 | El **monto total** del tatuaje se inicializa con el monto acordado del turno al crear el tatuaje en base a ese turno. Desde ahí es la fuente de verdad del precio: si se renegocia (por ejemplo, se amplía el diseño), se actualiza en el tatuaje y no en el turno. Comparar ambos montos muestra si hubo cambios de precio. |
| RN-MON-03 | Cada sesión registra el **monto cobrado** en esa visita, aparte de la seña. |
| RN-MON-04 | El **saldo pendiente** no se guarda: se calcula en vivo para evitar inconsistencias. Fórmula acordada: saldo = monto total del tatuaje − monto de la seña − Σ montos cobrados en sesiones. Ejemplo: tatuaje de 50.000 con seña de 10.000 → resta cobrar 40.000. Para tatuajes con varios turnos y señas, la fórmula debe generalizarse (P-06). |
| RN-MON-05 | El Administrativo registra lo cobrado por cada tatuador, sin acceso a acumulados. |

---

## 5. Flujo de punta a punta

1. El cliente y el tatuador acuerdan el tatuaje y el precio. Si el cliente no existe, se crea (cualquier rol puede hacerlo).
2. Se registra la seña: cliente, monto total acordado y porcentaje (el sistema calcula el monto de la seña), comprobante y fecha de pago. Seña y turno se registran en un mismo flujo: el monto total ingresado acá es el monto acordado que guarda el turno.
3. Con la seña paga se crea el turno: tatuador principal, fecha, horario, duración aproximada y, si corresponde, co-tatuadores. Arranca En espera, con sus números correlativos y el contador de reagendamientos en 0.
4. Si el cliente avisa que no puede venir, el turno se reagenda (hasta el máximo configurado) o se marca Cancelado.
5. El día del turno, cuando el cliente se presenta, el turno pasa a En proceso.
6. El tatuador crea el tatuaje desde su apartado, en base al turno (puede hacerlo en cualquier momento mientras el turno no esté Cancelado ni Indefinido): carga foto y medidas, queda como responsable y agrega co-tatuadores con su porcentaje. El monto total se hereda del turno. Si la ficha queda incompleta, aparece en «Tatuajes incompletos» del Administrativo.
7. Se registra la sesión, vinculada al turno y al tatuaje, con el monto cobrado y fotos del avance. El turno pasa a Finalizado.
8. El saldo pendiente se calcula en todo momento (RN-MON-04).
9. Si el proyecto terminó, el tatuaje pasa a Finalizado. Si requiere más sesiones, sigue En Proceso y se agendan nuevos turnos (ver P-06 y P-07).
10. En paralelo, el sistema pasa a Indefinido los turnos con ausencia o seña vencida.

---

## 6. Automatizaciones del sistema

| Evento | Condición | Acción |
| --- | --- | --- |
| Ausencia (no-show) | 00:00 (hora local del estudio) del día siguiente al turno, si sigue En espera. | Turno → Indefinido; la seña se pierde. |
| Vencimiento de la seña | Se cumple el plazo de la seña (por defecto, 14 días desde el pago) sin que el cliente se haya tatuado. | Turno → Indefinido; la seña se pierde. |
| Modificación de un turno por un tercero | Cualquier cambio hecho por alguien distinto del tatuador. | Notificación in-app al tatuador. |
| Aviso de vencimiento (post-MVP) | 24 horas antes del vencimiento de la seña. | Aviso al cliente y al tatuador. |

---

## 7. Pendientes del módulo

P-02 a P-08, P-11 y P-12. P-10 quedó resuelto con D-34. El detalle de cada uno está en el documento 05.

---

## Historial de versiones

| Versión | Fecha | Cambios |
| --- | --- | --- |
| 1.2 | 16/10/2026 | Pasa a Markdown, en `docs/` del repositorio, sin cambios de contenido. La máquina de estados del turno pasa a Mermaid. |
| 1.1 | 4/10/2026 | El plazo de vencimiento de la seña y el máximo de reagendamientos pasan a ser configurables por estudio, con 14 días y 2 reagendamientos por defecto (D-34). Las reglas de horario se interpretan en la hora local del estudio. |
| 1.0 | 3/10/2026 | Versión inicial. |
