# Documento 02 · Reglas de negocio generales

Tatuajes, co-tatuadores, sesiones y walk-ins, visibilidad, clientes y notificaciones.

| Versión | Fecha | Estado | Relacionados |
| --- | --- | --- | --- |
| 1.1 | 16 de octubre de 2026 | Aprobado (salvo ítems «a confirmar») | Docs 01, 03 y 05 |

> **Novedades de la versión 1.1:** pasa a Markdown, en `docs/` del repositorio, sin cambios de contenido.

Reglas transversales del sistema. Las reglas específicas de calendario, señas, turnos y montos están en el documento 03. Cada regla tiene un identificador estable para poder referenciarla en conversaciones y cambios futuros.

---

## 1. Tatuajes

| ID | Regla |
| --- | --- |
| RN-TAT-01 | Un tatuaje es un proyecto realizado sobre un cliente. Tiene un único tatuador **responsable** y cero o más **co-tatuadores** (ver RN-COT). |
| RN-TAT-02 | Estados posibles: **En Proceso**, **Finalizado** y **Cancelado**. Se descartó un estado «En espera» para tatuajes prometidos que todavía no existen (D-06). |
| RN-TAT-03 | **En Proceso:** el tatuaje admite nuevas sesiones, cada una con fotos de cómo va quedando. |
| RN-TAT-04 | **Finalizado:** no admite nuevas sesiones, pero el estado se puede cambiar fácilmente (por ejemplo, para retomarlo). |
| RN-TAT-05 | **Cancelado:** el proyecto se abandonó a mitad de camino (por ejemplo, el cliente se fue a terminarlo a otro estudio). Se conserva en el historial. También ocurre el caso inverso: clientes que llegan a terminar proyectos empezados en otro lado. |
| RN-TAT-06 | La **completitud de la ficha** es independiente del estado. Una ficha está completa cuando tiene: cliente, tatuador responsable, descripción, zona del cuerpo, medidas, estilo, monto total acordado y al menos una foto de referencia. |
| RN-TAT-07 | En la sección Tatuajes, el Administrativo ve todos los tatuajes del estudio y, arriba de todo, una pestaña fija **«Tatuajes incompletos»** que no desaparece mientras exista alguna ficha incompleta. |
| RN-TAT-08 | Flujo de carga habitual: el tatuador crea el tatuaje con lo mínimo (foto, medidas, cliente) y el Administrativo completa el resto. |
| RN-TAT-09 | Creación: desde el apartado Tatuajes se elige el origen, **«Walk-in»** o **«En base a turno»**. En el segundo caso se listan los turnos agendados del tatuador en cualquier estado excepto Cancelado e Indefinido. |
| RN-TAT-10 | Al crear un tatuaje en base a un turno, su monto total se inicializa con el monto acordado del turno (RN-MON-02). |
| RN-TAT-11 | Cuando un tatuaje pasa a Finalizado aparece la opción **«Publicar en blog»** (funcionalidad posterior al MVP). |

---

## 2. Tatuadores múltiples (co-tatuación)

Caso real que motiva estas reglas: dos tatuadores del estudio trabajando juntos sobre una espalda.

| ID | Regla |
| --- | --- |
| RN-COT-01 | Al crear un tatuaje en base a un turno, el tatuador del turno queda preseleccionado como responsable. |
| RN-COT-02 | El responsable es quien lleva el proyecto: el tatuaje aparece como suyo en su panel y es quien recibe las notificaciones por defecto. |
| RN-COT-03 | Existe la opción **«Agregar co-tatuador»** (cero o más). El co-tatuador debe estar disponible en el horario del turno. Interpretación vigente (a confirmar, P-08): debe estar libre al inicio del turno; si ya tenía un turno propio que empieza más tarde dentro de la franja, la asignación se permite y deja el trabajo compartido para atender su turno. |
| RN-COT-04 | Por cada co-tatuador, el responsable define el porcentaje del tatuaje que se lleva, al crear o al finalizar el tatuaje. Los porcentajes se acuerdan entre los tatuadores; el sistema solo los registra. El reparto del responsable y las validaciones (por ejemplo, que todo sume 100 %) se definen con el módulo de Finanzas. |
| RN-COT-05 | **Bloqueo de co-tatuación:** mientras dura el turno, la franja queda bloqueada en el calendario del co-tatuador para agendar **nuevos** turnos propios, y se muestra como «ocupado como co-tatuador en el turno de [tatuador]» hasta que el turno termina. Los turnos propios agendados antes de la asignación se respetan. Ejemplo: turno de 10 a 16 h con un co-tatuador que ya tenía un turno propio a las 15 h; a esa hora deja el trabajo compartido y atiende su turno, sin conflicto. |

---

## 3. Sesiones y walk-ins

| ID | Regla |
| --- | --- |
| RN-SES-01 | La sesión es la instancia concreta de trabajo sobre un tatuaje: registra fecha y hora reales, monto cobrado, notas y fotos del avance. |
| RN-SES-02 | Jerarquía: **Cliente → Tatuaje → Sesión**. Cada sesión pertenece a un único tatuaje; un tatuaje puede tener varias sesiones. |
| RN-SES-03 | Una sesión se origina en un turno agendado o es un **walk-in**: una sesión sin turno previo ni seña, cuando alguien llega sin agendar y se tatúa (habitual en estudios grandes; el estudio piloto no trabaja así). |
| RN-SES-04 | Un mismo turno puede producir varias sesiones, para cubrir el caso poco frecuente de hacerse más de un tatuaje en la misma visita (por ejemplo, una promoción de tatuaje de regalo). |
| RN-SES-05 | Los walk-ins están soportados desde el MVP. En el calendario aparecen de forma retroactiva, como eventos ya ocurridos en su horario real. |

---

## 4. Visibilidad y privacidad

| ID | Regla |
| --- | --- |
| RN-VIS-01 | Los datos de cada estudio están completamente aislados de los de otros estudios. |
| RN-VIS-02 | Los tatuajes Finalizados son visibles para todos los tatuadores del estudio, como referencia e inspiración. |
| RN-VIS-03 | Los tatuajes En Proceso o Cancelados solo los ven sus tatuadores asignados (responsable y co-tatuadores), el Dueño y el Administrativo. |
| RN-VIS-04 | El calendario general es visible para todos los roles; lo que se ve de cada turno depende del rol (RN-CAL-04, doc 03). |
| RN-VIS-05 | El Administrativo puede registrar montos, pero no ve acumulados ni historial financiero. |
| RN-VIS-06 | Los registros operativos no se borran: cambian de estado y quedan en el historial (turnos cancelados o indefinidos, tatuajes cancelados). |

---

## 5. Clientes

| ID | Regla |
| --- | --- |
| RN-CLI-01 | Los clientes pertenecen al estudio, no a un tatuador: un mismo cliente puede tatuarse con distintos tatuadores del estudio. |
| RN-CLI-02 | Tatuadores y Administrativos pueden crear clientes nuevos. |
| RN-CLI-03 | El detalle del módulo (campos de la ficha, datos médicos, consentimiento informado, qué clientes ve cada tatuador, búsqueda y filtros) está pendiente (P-13). |

---

## 6. Notificaciones

| ID | Regla |
| --- | --- |
| RN-NOT-01 | En el MVP las notificaciones son solo in-app: una campanita con contador. |
| RN-NOT-02 | Cuando un turno es modificado por alguien distinto de su tatuador (típicamente el Administrativo), el tatuador afectado recibe una notificación. |
| RN-NOT-03 | Posterior al MVP: notificaciones por email y WhatsApp (el objetivo final es WhatsApp) y un aviso 24 horas antes del vencimiento de una seña. |

---

## Historial de versiones

| Versión | Fecha | Cambios |
| --- | --- | --- |
| 1.1 | 16/10/2026 | Pasa a Markdown, en `docs/` del repositorio, sin cambios de contenido. |
| 1.0 | 3/10/2026 | Versión inicial. |
