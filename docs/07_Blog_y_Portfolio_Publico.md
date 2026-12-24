# Documento 07 · Blog y portfolio público

Requerimientos de la primera entrega: las páginas públicas del estudio y de sus artistas, y el panel para publicar.

| Versión | Fecha | Estado | Relacionados |
| --- | --- | --- | --- |
| 2.27 | 24 de diciembre de 2026 | Aprobado para la versión 1 | Docs 01, 04, 05, 06, 08 y 09 |

> **Prioridad (D-46, D-60):** el blog es la primera entrega, y el MVP de gestión sigue después. La fecha original, el **17 de noviembre de 2026**, venció. La versión 1 no tiene una fecha nueva: lo que falta se ordena por prioridad en la sección 11 y en el doc 09.

> **Novedades de la versión 2.0:** se cierran las preguntas de la versión 1.0 y se achica el alcance a un portfolio parecido a Instagram (D-48). Cada estudio y cada artista tiene su propia página, con sus trabajos, su blog y una sección «Sobre». Los diseños disponibles, las fechas de viaje, los filtros de la galería y los botones de WhatsApp por trabajo quedan para después de la versión 1.

---

## 1. Decisiones

| ID | Decisión | Motivo |
| --- | --- | --- |
| D-46 | El blog es la primera entrega, antes del 17/11/2026 (fecha vencida: la reemplaza D-60). El MVP de gestión continúa después. | Viaje de trabajo de la tatuadora a Bolivia: quiere un portfolio profesional para compartir. |
| D-47 | El blog usa la misma tecnología que el MVP: React con TypeScript, ASP.NET Core y SQL Server (doc 06). | Un solo stack para aprender y mantener. |
| D-48 | Alcance de la versión 1: un portfolio parecido a Instagram, con trabajos, blog y «Sobre». **Ampliada por D-71.** | Llegar al 17/11 con lo que el estudio va a usar. El formato de Instagram ya lo conocen el estudio y sus clientes. |
| D-49 | Una página pública por estudio y una por cada artista, independientes y con la misma estructura. El diseño visual de cada una se define después y se configura por página. **Actualizada por D-70:** un tema a medida por página. | Cada artista tiene su propia marca, y el estudio la suya. Una sola estructura se construye y se mantiene una vez. |
| D-50 | Una sola entidad Publicación, con tipo Trabajo o Blog. | Los dos tipos tienen las mismas reglas: fotos, texto y estados. El consentimiento, solo los trabajos (D-66). Una entidad aparte para el blog repetiría todo. |
| D-51 | Permisos por página (sección 5). Cierra P-21. | Cada página es de quien la representa. |
| D-52 | Un dominio de la plataforma con una ruta por página. Cierra P-24. | Es lo más simple para empezar y no impide sumar dominios propios después. |
| D-53 | El contacto son links a Instagram y WhatsApp en el encabezado de cada página. Cierra P-27. | Es como los contactan hoy. |
| D-54 | El consentimiento del cliente (RN-BLG-03) se pide para publicar cualquier publicación, sea trabajo o blog. **Modificada por D-66.** | Ya está implementado, en el panel es una sola casilla y protege al estudio. |
| D-55 | En la versión 1, los estudios y los usuarios los da de alta el desarrollador por consola. Cierra P-19. Se mantiene en la versión 1 (D-76). | Para un solo estudio piloto no hace falta registro. Aplicada en el corte 1. |
| D-56 | Dos aplicaciones de front, el sitio y el panel, en el mismo repositorio. Cierra P-28. | El sitio queda liviano y sin login; el panel crece hasta ser la app del MVP. Aplicada en el corte 0. |
| D-57 | Caché del sitio público: la caché de salida de ASP.NET Core, en memoria, guarda las páginas y las publicaciones y se vacía entera con cualquier cambio desde el panel. Para el navegador, los datos se guardan un minuto (`public, max-age=60`) y las fotos una hora (`public, max-age=3600`), que también guarda Cloudflare. Algo que se oculta deja de verse en el sitio en hasta un minuto, y su foto, por link directo, hasta una hora. | Con una sola instancia alcanza la memoria: Redis queda para cuando haya varias (doc 06). A esta escala, vaciar todo es lo más simple y nunca deja nada viejo. Los tiempos equilibran lo que tarda en desaparecer algo oculto con no pedirle todo al servidor en cada visita. Se invalida en un filtro de la API, así Application no depende de ASP.NET. |
| D-59 | Fotos en el panel: se achican en el navegador a 2048 px de lado, en JPEG, antes de subirlas; se suben de a una, cada una con la versión que devolvió la anterior; y se ordenan con botones ↑ y ↓ en lugar de arrastrar. | Casi todo se carga desde el celular y con datos móviles, y la API guarda como máximo 2048 px de todos modos. De a una, porque cada subida usa la versión de la anterior y dos a la vez chocarían entre sí. Los botones andan mejor que arrastrar en una pantalla táctil. |
| D-60 | La versión 1 no tiene una fecha nueva: lo que falta se ordena por prioridad y dependencia (doc 09). Modifica D-46. | La fecha del 17/11/2026 venció. Comprometer otra no ayuda a terminar; ordenar lo que falta y destrabar lo que bloquea, sí. |
| D-61 | Hasta que el producto esté terminado, todo corre en local con Docker Compose, y el estudio piloto lo prueba con un túnel temporal. P-18 queda en pausa hasta que la app sea vendible y esté probada. | No pagar hosting mientras no haya un producto para vender. El mismo compose sirve después para el servidor. |
| D-65 | Una publicación se puede eliminar, en cualquier estado: se borran la publicación, sus fotos y sus archivos, y no se puede deshacer. Pide confirmar, lleva la versión y lo puede hacer quien puede publicarla u ocultarla (D-51). Es la excepción a «sin borrados operativos»: Ocultar sigue siendo la forma de sacarla del sitio sin perderla (RN-BLG-06). | Si un cliente retira su permiso, una publicación oculta seguía guardando sus fotos. También sirve para borrar pruebas y errores de carga. |
| D-66 | El consentimiento del cliente (RN-BLG-03) se pide solo para publicar un trabajo. Una entrada del blog se publica sin él, y una entrada publicada sin consentimiento no puede pasar a ser un trabajo. Modifica D-54. | Una entrada del blog no muestra necesariamente el trabajo de un cliente: un aviso de dónde se va a tatuar no tiene a quién pedirle permiso. Riesgo aceptado: una entrada con la foto del tatuaje de un cliente queda sin ese resguardo. |
| D-67 | Las vistas previas: Caddy reconoce a los robots que arman la tarjeta de un link (WhatsApp, `facebookexternalhit` de Instagram y Facebook, Twitter, Telegram y otros) por su User-Agent, y solo a ellos les pasa el HTML con Open Graph que arma la API. Las personas reciben el sitio de siempre. Las direcciones de la tarjeta salen del dominio con el que llegó el pedido. | Esos robots no ejecutan JavaScript. Entregarle a todos la página completa desde la API la ataba a cómo se compila el front. Google no va en la lista: ejecuta JavaScript y ve el sitio como una persona. Si aparece un robot nuevo, se suma al `Caddyfile`. |
| D-68 | La foto de la vista previa sale en JPEG, convertida en el momento desde la versión de galería, con caché de una hora. Lo transparente queda blanco. | WhatsApp no muestra bien WebP. Convertirla en el momento no cambia cómo se suben las fotos ni obliga a procesar las que ya están, y solo la piden los robots. Se descartó guardar un cuarto tamaño al subir. |
| D-69 | Un usuario se puede suspender y reactivar por consola, por ejemplo si no paga el mantenimiento. Por ahora, un usuario suspendido no puede iniciar sesión en el panel, y sus páginas siguen visibles en el sitio. Más adelante se puede pasar a ocultar también sus páginas. | Con pocos clientes y recién empezando, conviene no castigar la página pública por un atraso. La suspensión queda guardada como un estado del usuario, así que endurecerla después es un cambio chico. |
| D-70 | El diseño visual de cada página es un tema hecho a medida con su dueño: colores, tipografías, adornos, fondos y forma de los botones. Cambia el aspecto, no la estructura ni las funciones. Cada página guarda qué tema usa, y se lo asigna el desarrollador por consola; quien no tiene uno propio usa el tema base. Las tipografías y las imágenes tienen licencia libre o las compra el cliente, y en cada tema se revisa que se lea bien (contraste). Actualiza D-49. | Es lo que se vende además del usuario (doc 01, 4). Si cada diseño pudiera cambiar la estructura, cada cliente sería un sitio distinto y cada novedad habría que hacerla una vez por cliente. Mientras sean pocos clientes, cada tema nuevo es un PR chico; si son muchos, se piensa un editor de temas. |
| D-71 | La versión 1 suma, antes de la prueba con el estudio piloto: los comandos de consola para administrar (D-76), el formato de texto (D-72), el mapa (D-73), las visitas (D-74), la suspensión de usuarios (D-69), los tatuadores en varios estudios (D-75) y los temas a medida (D-70), en ese orden. Amplía D-48. | Es lo que hace vendible el producto para los tatuadores (doc 01, 4). Corre la versión 1 varias semanas, pero el estudio piloto puede empezar a cargar contenido con lo que hay: lo nuevo le llega como actualización, sin perder lo cargado. |
| D-72 | Los textos largos (el de las publicaciones, la bio, el «Sobre» y los horarios) admiten negrita y cursiva como en WhatsApp: `*negrita*` y `_cursiva_`. En el panel, dos botones las agregan alrededor del texto elegido. Se guarda texto común con esas marcas: el sitio las muestra con formato, y la vista previa las saca. Los títulos, los nombres y la ubicación no llevan formato. Los emojis ya funcionan. | Es el formato que el estudio y sus clientes ya usan. Guardar texto común evita que alguien pueda meter código, no cambia el límite de 2200 caracteres y no suma paquetes. Se descartó un editor tipo Word: suma una librería, guarda HTML que hay que limpiar y es incómodo en el celular. |
| D-73 | Cada página, la del estudio y la de cada artista, puede tener un link de Google Maps además del texto de la ubicación. Al guardarlo, la API saca las coordenadas, y el sitio muestra un mapa chico del lugar con el botón **Abrir en Google Maps**. Qué tan exacto es lo decide cada uno con el link: un local o una ciudad. Los artistas tienen también ubicación y horarios, como el estudio. | Hay tatuadores que trabajan en su casa o solos, y también necesitan mostrar dónde. Google Maps es el que todos reconocen. Riesgo aceptado: el mapa carga contenido de Google en la página del visitante, y la política de seguridad del sitio (CSP) tiene que permitirlo. Se descartó OpenStreetMap, que no rastrea pero es menos conocido. |
| D-74 | Cada publicación muestra cuántas veces se vio, con un ojito, sobre su foto en la grilla y en el detalle, en el sitio y en el panel. El número es público, como en Instagram o TikTok. Una visita es abrir la publicación, y el mismo navegador suma una sola vez cada 24 horas: lo recuerda el propio navegador del visitante, y en el servidor no se guarda nada de quién la vio. Los robots no cuentan. Ampliada por D-77. | Es lo que los tatuadores conocen de Instagram, y les muestra qué trabajos interesan. Contar una vez por día y por navegador evita que recargar infle un número que es público, sin guardar datos personales. Se descartó contar personas, porque exige identificar al visitante. |
| D-75 | Un tatuador tiene su cuenta y su página propias, que son solo suyas, y puede pertenecer a varios estudios a la vez: se suma a uno con un link de invitación que genera el estudio. Un trabajo publicado en la página de un estudio indica qué tatuadores lo hicieron, uno o más, elegidos al subirlo entre los del estudio. Si un tatuador deja el estudio, el trabajo queda en la página del estudio con su crédito. Si quiere, el tatuador publica el mismo trabajo en su página como una publicación aparte. Cierra P-29. Cambia el aislamiento por estudio (D-42) para la cuenta y la página del tatuador, y los permisos por página (D-51): el modelo se diseña antes del código (R-17). Detallada por D-78. | Es como trabajan los tatuadores: muchos pasan por varios estudios, o tatúan para un estudio comercial y no quieren mostrar ese trabajo en su perfil. La cuenta y la página son lo que compra el tatuador, así que no pueden depender de un estudio. |
| D-76 | Las cuentas las sigue creando el desarrollador por consola (D-55): en la versión 1 no hay registro abierto. Al tatuador se le vende su usuario, con un pago inicial y después un mantenimiento chico, y aparte el diseño a medida de su página (D-70). Para administrar hay comandos de consola: listar y editar estudios y usuarios, cambiar la contraseña, y suspender y reactivar. | Abrir el registro exige mandar mails (para confirmar la cuenta y para «Olvidé mi contraseña»), frenar cuentas falsas, moderar (P-30) y una política de privacidad. Con pocos clientes alcanza con que el desarrollador cree las cuentas y cambie las contraseñas olvidadas. |
| D-77 | Cada visita queda en un registro: qué se abrió, la fecha y la hora, el país y desde dónde llegó (Instagram, WhatsApp, Google, otra web o directo). Cuentan las visitas a cada publicación y también a cada página. Los registros se borran a los 6 meses. El total de cada publicación, el del ojito, va en un contador aparte que nunca baja. En el sitio, el ojito aparece desde la primera visita; en el panel, siempre. La pantalla de métricas se hace después de la versión 1. Amplía D-74. | Los tatuadores van a querer métricas, y son algo para vender (P-31): lo que no se registra ahora no se recupera después. El borrado a los 6 meses le pone un techo a la tabla, y el contador aparte hace que no afecte al número público. Del país se guarda solo el código, nunca la IP, y nada de quién fue. Límite conocido: WhatsApp casi nunca avisa que el link viene de ahí, así que muchas de esas visitas quedan como directas, salvo que el link lleve `?de=wsp`. Se descartaron un total sin registros, que no permite métricas, y un total por día, que no dice desde dónde llegaron. |
| D-78 | Cada tatuador tiene su propio **espacio**, que en la base es un estudio de una sola persona: ahí están su página, sus publicaciones, sus fotos y sus visitas. Una cuenta puede ser integrante de varios espacios, con un rol en cada uno, y en el panel elige en cuál está. La invitación a un estudio es un link que genera un Dueño, sirve una sola vez y vence a los 7 días; el tatuador la acepta con su sesión iniciada. Se va cuando quiere, o lo saca un Dueño, y los trabajos quedan en el estudio con su crédito. El crédito es opcional: el panel lo pide, pero deja publicar sin él. Para mostrar en su página un trabajo del estudio, el tatuador lo sube de nuevo: por ahora no hay un botón que lo copie. Detalla D-75. Modificada por D-79: cada cuenta maneja un solo espacio, sin elegir. | El aislamiento por estudio (D-42) queda como está: lo del tatuador está en su espacio, y ningún estudio lo ve ni lo toca. Se descartó sacar la cuenta y la página del tatuador de ese aislamiento, porque obligaba a revisar una por una las consultas, que es donde se filtran datos. El crédito es opcional porque solo se puede elegir entre los tatuadores del estudio que están en Tato: si trabajó alguien sin cuenta, obligarlo haría que el trabajo no se pueda publicar, o que lleve el nombre de otro. |
| D-79 | Una cuenta es de un estudio o de un tatuador, nunca de los dos. La de un estudio es de un Dueño o de un Administrativo, y maneja solo la página del estudio. La de un tatuador maneja solo su página. Cada cuenta entra directo a su única página, así que el panel no tiene un selector de espacios. Quien es dueño de un estudio y además tatúa tiene dos cuentas, con emails distintos. Un tatuador que se suma a un estudio no entra a la página del estudio: los trabajos los sube el estudio, que elige quién los hizo. El perfil de tatuador se elimina: su nombre, su bio y su Instagram son los de su página. Modifica D-78, D-51 y, en la versión 1, D-03. | Un estudio va a tener funciones que un tatuador no, y separarlas deja claro qué ve cada uno. Si el estudio se vende o cierra, la cuenta y la página del tatuador siguen siendo suyas. Se descartó una cuenta que maneja las dos cosas con un selector: suma una elección al entrar y el riesgo de publicar en la página equivocada. Límite conocido: el dueño que tatúa usa dos emails. |
| D-80 | El panel tiene el botón **Ver página**, que abre en el sitio la página de la cuenta, y cada publicación publicada, **Verla en el sitio**. Aparecen solo si la página se ve en el sitio: oculta o sin crear, no están. Abren otra pestaña con una marca en el link (`?de=panel`): el sitio la borra de la dirección, y ese navegador no suma visitas durante una hora. El link que se copia, del botón o de la dirección, va sin la marca. En la versión 1, el Administrativo no ve los botones, porque la API no le da la página (D-51). Amplía D-74 y D-77. | Quien carga el contenido mira seguido su página, y eso no tiene que inflar un número que es público. Se marca el navegador y no la IP: el WiFi del estudio la comparte con los clientes, cambia al pasar a los datos, y D-77 dice que nunca se guarda. Que la marca no quede en lo que se copia hace que, si alguien comparte ese link, esas visitas cuenten. Límites conocidos: si se entra escribiendo la dirección, o con «Abrir en una pestaña nueva», la visita cuenta; y desde los links de los túneles el botón no anda hasta que haya dominio (D-61). Se descartó que, con la página oculta, el botón lleve a «Mi página»: el mismo botón haría dos cosas distintas. |
| D-81 | La invitación a un estudio es un link con un código al azar de 32 bytes. La base guarda solo su huella (SHA-256), así que el link se ve una sola vez, al generarlo: si se pierde, se genera otro. El código va en el cuerpo de los pedidos, nunca en la ruta de la API. La sesión de una cuenta es siempre la de su propio espacio, el único donde no es Tatuador. Lo que la cuenta de un tatuador guarda en un estudio (sumarse con la invitación o irse) pasa por un contexto limitado a ese estudio, con el mismo filtro y el mismo control al guardar (D-42). La invitación no sirve dos veces aunque lleguen dos pedidos a la vez. Integrante suma cuándo se sumó y cuándo se fue: irse no borra. En el panel, el Dueño de un estudio tiene la sección **Tatuadores**, y la cuenta de un tatuador, **Estudios**. Detalla D-78. | Con una copia de la base no se puede usar ningún link, y el código no queda en ningún registro de direcciones. El contexto limitado deja que el tatuador guarde en el estudio sin abrir el aislamiento: un error en el código queda adentro de ese estudio, nunca en un tercero. Se descartaron apagar el control al guardar, que con un error podría guardar en cualquier estudio, y poner las dos pantallas adentro de «Mi página», donde quedaban escondidas. Límite conocido: un link perdido sirve hasta que venza o se use, porque anular invitaciones queda para después. |
| D-82 | Un trabajo de un estudio dice en el sitio quiénes lo hicieron, con la foto y el nombre de su **página**. El tatuador que tiene la página oculta o sin crear no aparece: el crédito queda guardado, y se ve solo cuando la muestre. Lo mismo vale para los links de «Sobre»: **Artistas**, en la del estudio, y **Trabaja en**, en la del tatuador, con los que están hoy. En el panel se elige entre los tatuadores que están hoy en el estudio; el que ya tenía el crédito y se fue lo conserva hasta que alguien lo saque, y después no se puede volver a elegir. La lista de tatuadores la ve también el Administrativo, porque carga los trabajos; invitar y sacar sigue siendo del Dueño. Detalla D-75 y D-78. | El nombre público de un tatuador es el que eligió para su página (D-79); el de la cuenta lo cargó el desarrollador por consola. Se descartó mostrar el nombre de la cuenta sin link. Límite conocido: en el panel se elige por el nombre de la cuenta, y en el sitio sale el de la página, que puede ser otro. |

---

## 2. Objetivo

Una página pública por estudio y por artista, parecida a un perfil de Instagram: muestra sus trabajos, permite escribir en un blog y presenta a cada uno. Para el viaje, el objetivo concreto es tener un link profesional para compartir en Instagram y WhatsApp, que muestre foto y título al compartirlo.

---

## 3. Alcance

### 3.1 Versión 1

- **Páginas públicas** del estudio y de cada artista, con tres pestañas: Trabajos, Blog y «Sobre» (sección 7).
- **Panel privado** con login para cargar y publicar, pensado primero para el celular (sección 8).
- **Fotos optimizadas** al subirlas: tres tamaños en WebP, sin metadatos (RN-BLG-05).
- **Vistas previas y SEO básico:** título, descripción y foto por página, y un sitemap.
- **Online:** dominio, servidor, HTTPS y despliegue (P-18). En pausa por D-61: hasta que el producto esté terminado, corre en local y el estudio piloto lo prueba con un túnel temporal.
- **Base del sistema:** login, estudios, usuarios y aislamiento por estudio (D-42), que después reutiliza el MVP.
- **Ampliación (D-71),** pendiente, antes de la prueba con el estudio piloto:
  - comandos de consola para administrar estudios y usuarios (D-76);
  - negrita y cursiva en los textos largos (D-72);
  - el mapa con vista previa, y ubicación y horarios también para los artistas (D-73);
  - las visitas de cada publicación, públicas (D-74), con un registro de cada una para las métricas (D-77);
  - la suspensión de usuarios (D-69);
  - los tatuadores en varios estudios, con invitación y crédito en los trabajos (D-75, D-78);
  - los temas a medida de cada página (D-70).

### 3.2 Después de la versión 1

- Diseños disponibles (P-22) y fechas de viaje (P-23).
- Videos.
- Filtros de la galería.
- Botones de WhatsApp con un mensaje que identifica el trabajo (RN-BLG-08).
- Dominio propio por página.
- «Publicar en blog» desde un tatuaje Finalizado del MVP (RN-BLG-10).
- Pedido o reserva de turno integrado con la Agenda.
- Registro abierto: alta de estudios y artistas por autoservicio (D-76).
- La pantalla de métricas: visitas por día, por página, por país y desde dónde llegan. Los datos ya se guardan desde la versión 1 (D-77).

---

## 4. Páginas públicas

- **Una página por estudio y una por cada artista.** Son independientes: cada una muestra solo su propio contenido (RN-BLG-12). La del artista es suya, aunque trabaje en uno o varios estudios (D-75).
- **La misma estructura para todas** (sección 7). Cada una puede tener su diseño propio: un tema hecho a medida con su dueño (D-70), que cambia el aspecto y no la estructura. Quien no tiene uno usa el tema base.
- **Dirección:** un dominio de la plataforma con una ruta por página, por ejemplo `plataforma.com/alkimya` y `plataforma.com/inkmortal`. La ruta sale del nombre que elige cada uno (RN-BLG-07). En la raíz del dominio va a haber una portada simple de la plataforma; queda para después, y mientras tanto la raíz dice que la página no existe.
- **Relación entre páginas:** la del estudio muestra a sus artistas, y la de cada artista enlaza a los estudios donde trabaja (sección 7.4, D-75).

---

## 5. Usuarios y permisos

| Quién | Dónde | Qué puede hacer |
| --- | --- | --- |
| Visitante | Todas las páginas públicas | Verlas sin registrarse. |
| Tatuador | Su propia página | Crear, editar, publicar y ocultar todo. Nadie más edita su página. |
| Dueño y Administrativo | Página del estudio | Crear, editar, publicar y ocultar todo. |

Una cuenta es de un estudio o de un tatuador, nunca de los dos (D-79). En el estudio piloto, los dos dueños también tatúan: cada uno tiene su cuenta de tatuador, aparte de la del estudio.

Los datos de cada página (nombre, bio, foto, contacto y «Sobre») los edita su tatuador. Los del estudio, los Dueños.

Un tatuador que se suma a un estudio no entra a la página del estudio: los trabajos los sube el estudio, que elige quién los hizo (D-79). Invitar tatuadores y sacarlos del estudio es de los Dueños (D-78, D-81); el Administrativo ve la lista para elegir quién hizo un trabajo (D-82).

---

## 6. Contenido

| Entidad | Datos principales | Notas |
| --- | --- | --- |
| Publicación | Tipo (Trabajo o Blog), título, texto de hasta 2200 caracteres, de 1 a 10 fotos (la primera es la portada), fijada, estado (Borrador, Publicada u Oculta) y consentimiento (quién lo confirmó y cuándo). También, cuántas veces se vio (D-74) y, en un trabajo del estudio, los tatuadores que lo hicieron (D-75). | Va a la página de su artista; sin artista, a la del estudio (RN-BLG-12). Nunca guarda datos del cliente. Estilo, zona del cuerpo y fecha del trabajo ya existen en el modelo, pero el front de la versión 1 no los usa. |
| Foto | Tres versiones optimizadas (miniatura, galería y detalle), orden, ancho y alto. | Implementada en el corte 2 (doc 04). |
| Página pública | Dirección, nombre, bio corta, foto o logo, Instagram, WhatsApp, y el texto y la foto de «Sobre». También la ubicación, los horarios y el link de Google Maps, en la del estudio y en la de cada artista (D-73). Pendiente: el tema (D-70). | Una por estudio y una por artista. Implementada, con la foto o logo y la foto de «Sobre» (R-16, doc 04) y el lugar en Google Maps (R-19). |

---

## 7. Sitio público

Casi todas las visitas van a llegar desde el link de la bio de Instagram, en el celular: todo se diseña primero para el celular.

El wireframe de estas pantallas está en [`docs/wireframes/sitio/`](wireframes/sitio/README.md), para revisarlo con los artistas del estudio piloto. Las decisiones que agrega (la grilla en 4:5, el alfiler de las fijadas y la barra del detalle) se confirman con ellos antes de pasarlas a este documento.

### 7.1 Encabezado

Igual en todas las páginas, como un perfil de Instagram: foto o logo, nombre, bio corta y links a Instagram y WhatsApp.

### 7.2 Pestañas

| Pestaña | Qué muestra |
| --- | --- |
| Trabajos | Una grilla de tres columnas con la portada de cada trabajo, en el orden de RN-BLG-13. Sobre cada foto, un ojito con sus visitas, desde la primera (D-74, D-77). Al final, **Ver más**. |
| Blog | Una lista de las publicaciones del blog, con portada, título, fecha, visitas y el comienzo del texto, en el mismo orden. |
| Sobre mí / Sobre nosotros | «Sobre mí» en la página de un artista y «Sobre nosotros» en la del estudio (sección 7.4). |

En el celular, también se pasa de una pestaña a otra deslizando el dedo. Al tocar una publicación, se abre su detalle.

### 7.3 Detalle de una publicación

Las fotos para deslizar, el título, el texto, la fecha y las visitas (D-74), con los botones **Compartir** y **Volver**. El texto muestra la negrita y la cursiva (D-72). En un trabajo del estudio, abajo del texto, **Hecho por**: la foto y el nombre de quienes lo hicieron, con un link a su página, si se ve (D-75, D-82).

### 7.4 «Sobre»

| Página | Qué muestra |
| --- | --- |
| Artista | Un texto libre y una foto, la ubicación con su mapa y los horarios (D-73). **Trabaja en**: un link a cada estudio donde está hoy (D-75, D-82). |
| Estudio | Un texto libre y una foto, la ubicación con su mapa y los horarios (D-73). **Artistas**: la foto y el nombre de cada tatuador que está hoy en el estudio, con un link a su página (D-75, D-82). |

### 7.5 Vistas previas y SEO

WhatsApp, Instagram y Facebook no ejecutan JavaScript para armar la vista previa de un link. Por eso el backend entrega el HTML de cada página y de cada publicación con su título, descripción y foto ya cargados (metadatos Open Graph), y genera el sitemap.

| Link | Título | Descripción | Foto |
| --- | --- | --- | --- |
| Una página o sus pestañas | El nombre | La bio, o «Los trabajos de…» | La foto o logo |
| Una publicación | El título y el nombre de la página | El comienzo del texto, o la bio | La portada |

Solo esos robots reciben este HTML (D-67), y la foto va en JPEG (D-68). Para los buscadores, el sitio tiene `/sitemap.xml` con las páginas visibles y sus publicaciones, de todos los estudios, y `robots.txt` lo anuncia. El panel y los túneles piden que no se los indexe. Implementado.

---

## 8. Panel privado

Todo el panel se diseña primero para el celular: es donde se sacan las fotos y desde donde se carga el contenido.

| Pantalla | Qué permite |
| --- | --- |
| Inicio de sesión | Email y contraseña, con la sesión en cookie (D-39). En la versión 1 no hay «Olvidé mi contraseña»: la contraseña la cambia el desarrollador por consola (D-76). Un usuario suspendido no puede entrar, y ve el motivo solo si escribió bien la contraseña (D-69). |
| Mis publicaciones | Las de su página. Filtrar por estado (Todas, Borradores, Publicadas u Ocultas) y crear una publicación nueva, de tipo Trabajo o Blog. Cada una muestra sus visitas, también si no tiene (D-74, D-77). |
| Crear o editar publicación | Agregar hasta 10 fotos desde la cámara o la galería, elegir la portada, ordenarlas y quitarlas. Completar el título y el texto, fijarla y, en un trabajo, confirmar el consentimiento. Guardar, publicar, ocultar, eliminarla (con confirmación, D-65) y verla en el sitio. El texto tiene los botones **Negrita** y **Cursiva** (D-72). En un trabajo del estudio, **¿Quién lo hizo?** permite marcar a sus tatuadores, si se quiere (D-78, D-82). |
| Mi página | Nombre (define la dirección), bio, foto o logo, Instagram, WhatsApp, el «Sobre», la ubicación y los horarios, en todas las páginas. La dirección se puede cambiar a propósito. La bio, el «Sobre» y los horarios tienen los botones **Negrita** y **Cursiva** (D-72). Al editarla, el link de Google Maps, que se copia desde **Compartir** (D-73). |
| Tatuadores | Para el Dueño de un estudio: generar el link de invitación, que se ve una sola vez y se comparte con el menú del celular; ver quiénes son los tatuadores del estudio y desde cuándo, y sacar a uno, con confirmación (D-78, D-81). |
| Invitación | El link de invitación, abierto con la sesión del tatuador (si no la tiene, inicia sesión y vuelve al link): de qué estudio es, cuándo vence y **Sumarme**. Si el link ya no sirve, o la cuenta es de un estudio, dice por qué (RN-BLG-16). |
| Estudios | Para la cuenta de un tatuador: los estudios en los que está y desde cuándo, e irse de uno, con confirmación (RN-BLG-16). |

Si otra persona modificó la publicación mientras se editaba, el panel muestra un aviso con el botón **Recargar**, en lugar de pisar sus cambios. Si la persona se va con cambios sin guardar, o con fotos todavía subiendo, el panel le pregunta antes.

En la pantalla de una publicación, publicar y ocultar los ve solo quien puede usarlos (D-51), y publicar dice qué falta: al menos una foto, el consentimiento si es un trabajo (RN-BLG-03) y guardar lo escrito. Las fotos se achican y se suben de a una, y se ordenan con botones (D-59). **Verla en el sitio** aparece si la publicación está publicada y la página se ve en el sitio (D-80).

En todas las pantallas, **Ver página** abre en otra pestaña la página de la cuenta en el sitio, si ya se ve: en el celular va abajo, con las secciones. Lo que se mire desde ahí no suma visitas durante una hora (D-80). En la versión 1, el Administrativo no ve ninguno de los dos botones.

---

## 9. Reglas de negocio

| ID | Regla | Estado |
| --- | --- | --- |
| RN-BLG-01 | El sitio público solo muestra publicaciones en estado Publicada. | Implementada |
| RN-BLG-02 | Ninguna página pública muestra datos de clientes. | Implementada: los endpoints públicos no devuelven datos de clientes ni internos |
| RN-BLG-03 | Para publicar un trabajo hay que confirmar que el cliente dio su consentimiento para difundir las fotos. Se registra quién lo confirmó y cuándo. Una entrada del blog no lo necesita, y una entrada publicada sin él no puede pasar a ser un trabajo (D-66, que modifica D-54). | Implementada |
| RN-BLG-04 | Para publicar hace falta al menos una foto, y la primera es la portada. Una publicación publicada no puede quedarse sin fotos. El máximo es configurable por estudio, con 10 por defecto. | Implementada |
| RN-BLG-05 | Las fotos se optimizan al subirlas: miniatura, galería y detalle, en WebP y sin metadatos. El sitio nunca sirve los originales. | Implementada |
| RN-BLG-06 | Ocultar no borra: la publicación cambia de estado, como en el resto del sistema (RN-VIS-06). Para borrarla con sus fotos está Eliminar, que no se puede deshacer (D-65). | Implementada |
| RN-BLG-07 | Cada página pública tiene una dirección única en toda la plataforma. Se arma con el nombre que elige cada uno, en minúsculas, sin tildes ni espacios. Si después cambia el nombre, la dirección no cambia sola, para no romper los links ya compartidos: se cambia a propósito desde el panel. | Ampliada en la 2.0 (antes era una por estudio) · Implementada |
| RN-BLG-08 | Los botones de contacto abren WhatsApp con un mensaje que identifica el trabajo. | Postergada: después de la versión 1 |
| RN-BLG-09 | Quién publica. | Reemplazada por los permisos por página (D-51) |
| RN-BLG-10 | Versión 2: «Publicar en blog» desde un tatuaje Finalizado del MVP crea una publicación en borrador con sus fotos y datos, sin datos del cliente (RN-TAT-11). | Versión 2 |
| RN-BLG-11 | El texto de una publicación tiene hasta 2200 caracteres, el mismo límite que Instagram. | Implementada |
| RN-BLG-12 | Una publicación va a la página de la cuenta que la crea: la del estudio o la del tatuador (D-79). Cada página muestra solo sus propias publicaciones. | Implementada |
| RN-BLG-13 | Las publicaciones fijadas aparecen primero; las demás, de la publicada más recientemente a la más vieja. | Implementada |
| RN-BLG-14 | Cada publicación muestra cuántas veces se vio, y el número es público. Una visita es abrir la publicación; el mismo navegador suma una sola vez cada 24 horas, y los robots no cuentan, ni durante una hora el navegador que abrió el sitio desde el panel (D-80). Cada visita, a una publicación o a una página, se guarda 6 meses con la fecha y la hora, el país y desde dónde llegó, y nada de quién fue. El total de la publicación no baja cuando se borran (D-74, D-77). | Implementada |
| RN-BLG-15 | Un trabajo publicado en la página de un estudio puede indicar qué tatuadores lo hicieron, uno o más, entre los del estudio. El panel lo pide, pero deja publicar sin él. El crédito se mantiene aunque el tatuador deje el estudio. En el sitio se ven los que tienen su página visible (D-75, D-78, D-82). | Implementada |
| RN-BLG-16 | Un tatuador puede pertenecer a varios estudios. Se suma a uno con un link de invitación de un Dueño, que sirve una sola vez y vence a los 7 días. Se va cuando quiere, o lo saca un Dueño. Su página y sus publicaciones son solo suyas (D-75, D-78). | Implementada |
| RN-BLG-17 | Los textos largos (el de las publicaciones, la bio, el «Sobre» y los horarios) admiten negrita y cursiva, con `*…*` y `_…_` (D-72). Una marca cuenta si va pegada al texto, en el borde de una palabra y en un mismo renglón: `@juan_perez_tattoo` queda como está. Se pueden combinar. Los botones del panel ponen solo marcas que cuentan: completan la palabra a medio elegir, marcan cada renglón por separado y, si el texto ya está marcado, sacan la marca. | Implementada |
| RN-BLG-18 | Un usuario suspendido no puede iniciar sesión, y sus páginas siguen visibles (D-69). | Implementada |
| RN-BLG-19 | El link de la ubicación tiene que ser de Google Maps y señalar un lugar: si no, no se guarda y el panel dice por qué. La API sigue los links cortos de **Compartir** solo dentro de Google (D-73). | Implementada |

---

## 10. Tecnología y arquitectura

La misma que el MVP (D-47).

- **Front:** dos aplicaciones en el mismo repositorio (D-56): el sitio público, liviano y sin login, y el panel. React, TypeScript, Vite, Tailwind CSS con shadcn/ui, React Router, TanStack Query y React Hook Form con Zod (doc 06). El cliente de la API se genera desde el OpenAPI con Orval.
- **Backend:** el módulo Portfolio, más la base de Estudios e identidad que después usa el MVP.
  - Los endpoints del panel usan la cookie de sesión y están implementados desde el corte 2 (ver el README).
  - Los endpoints públicos son de solo lectura, con caché (D-57), y están implementados (ver el README).
- **Vistas previas:** el backend entrega el HTML con los metadatos (sección 7.5). Google sí ejecuta JavaScript al indexar, aunque puede tardar más; si el posicionamiento orgánico se vuelve crítico, se suma prerenderizado sin cambiar el stack.
- **Fotos:** se procesan con NetVips al subirlas y se guardan a través del puerto de almacenamiento (doc 06, 6.1): en el disco del servidor o en un almacenamiento de objetos, según el hosting (P-18).
- **Multi-tenancy:** aislamiento por estudio desde el primer día (D-42), con el estudio piloto como primer estudio.
- **Concurrencia:** el panel manda la versión de la publicación al guardar. Si alguien guardó antes, recibe un error 409 en lugar de pisar el cambio.

---

## 11. Plan de la versión 1

La fecha del 17/11/2026 (D-46) venció, y la versión 1 no tiene una fecha nueva (D-60). Lo que falta se ordena por prioridad y dependencia. El detalle, con el estado de cada parte, está en el doc 09.

| Orden | Objetivo | Estado |
| --- | --- | --- |
| — | Repositorio y entorno (corte 0). Login, estudios, usuarios y aislamiento (corte 1). Backend del panel (corte 2). Tipo de publicación, texto de 2200 caracteres, permisos por página y «Mi página» en la API. Fotos de cada página (R-16) y endpoints públicos. | Listo. |
| — | Panel: inicio de sesión, «Mis publicaciones», y crear y editar publicaciones con fotos, consentimiento y publicar. | Listo. |
| 1 | «Mi página» en el panel. | Listo. |
| 2 | Preparación para producción, con todo levantado en local con Docker Compose (D-61). | Listo (doc 08): Docker Compose, backups y túnel para el estudio piloto. |
| 3 | El sitio público y las pruebas en celulares. | El sitio, listo según el wireframe, sin diseño visual. Faltan las pruebas en celulares. |
| 4 | Vistas previas y SEO. | Listo: las vistas previas (D-67, D-68), el sitemap y `robots.txt`. La portada de la raíz queda para después. |
| 5 | La ampliación (D-71): comandos de consola, formato de texto, mapa, visitas, suspensión, tatuadores en varios estudios y temas a medida, en ese orden. | En curso: hechos los comandos de consola y la suspensión, en el mismo bloque, el formato de texto, el mapa, las visitas y los tatuadores en varios estudios. Faltan los temas a medida. |
| 6 | Prueba del estudio piloto con un túnel temporal. | Pendiente. El estudio puede empezar a cargar contenido ya. |
| 7 | Hosting y dominio (P-18), cuando la app sea vendible y esté probada. | En pausa (D-61). |

### Riesgos y recortes

- **El cuello de botella suele ser el contenido:** las fotos elegidas con permiso de los clientes y los textos. Conviene que el estudio piloto empiece a juntarlo ya.
- **Orden de recorte propuesto**, si el plan se atrasa:
  1. El diseño visual propio de cada página: se arranca con un tema común. **Aplicado:** las tres páginas arrancan con un tema común. Con D-70, los temas a medida vuelven a la versión 1, al final y con el diseño de alta fidelidad aprobado.
  2. La pestaña Blog.
  3. La pestaña «Sobre».

  Lo indispensable es el encabezado con contacto, la pestaña Trabajos, el detalle y el panel de carga.
- **La preparación para producción tiene que hacerse cuanto antes,** aunque corra en local (D-61): el Docker Compose, el proxy y los backups son lo nuevo, y es mejor que sus problemas aparezcan temprano. El servidor de verdad llega al reabrir P-18.

---

## 12. Preguntas de la versión 1.0

El registro completo de pendientes está en el doc 05.

| ID | Pregunta | Estado |
| --- | --- | --- |
| P-18 | Hosting y dominio. | En pausa (D-61) hasta que la app sea vendible y el estudio piloto la haya probado. El presupuesto es de hasta 30.000 ARS por mes. El dominio es de la plataforma (D-52): falta elegir el nombre y el hosting. |
| P-19 | Alta de usuarios en la versión 1. | Resuelto (D-55): por consola, con los comandos `alta-estudio`, `alta-usuario` y `alta-tatuador`. |
| P-21 | ¿Quién publica? | Resuelto (D-51): permisos por página. |
| P-22 | Diseños disponibles: precio, moneda, y si son únicos o repetibles. | Postergado: los diseños quedan fuera de la versión 1. |
| P-23 | Sección de próximas fechas. | Postergado: fuera de la versión 1. |
| P-24 | ¿Ruta dentro de la plataforma o dominio propio? | Resuelto (D-52): ruta dentro del dominio de la plataforma. El dominio propio, después. |
| P-25 | ¿Las fotos llevan marca de agua? | Abierto. |
| P-26 | ¿Cómo se registra hoy el permiso de los clientes para publicar sus fotos? ¿Alcanza con lo que ya publican en Instagram? | Abierto. Mientras tanto, el panel pide confirmarlo con una casilla (RN-BLG-03). |
| P-27 | ¿Contacto solo por WhatsApp, o también por Instagram y un formulario? | Resuelto (D-53): links a Instagram y WhatsApp. |
| P-28 | ¿Una o dos aplicaciones de front? | Resuelto (D-56): dos. |
| P-29 | Artista sin estudio. | Resuelto (D-75, D-78): cada tatuador tiene su propio espacio, que es como un estudio de una sola persona. |
| P-30 | ¿Un Dueño puede ocultar contenido de la página de un artista de su estudio? Hoy no: cada página es solo de su artista. | Abierto, para cuando haya artistas que no sean Dueños. |

---

## 13. Notas para el diseño visual

Salen del Instagram de cada uno. Se usan en la etapa de diseño, después de aprobar el wireframe. Con D-70, cada página tiene su tema a medida: estas notas son el punto de partida de cada uno.

- **Para todas las páginas:**
  - El protagonista es el trabajo: el diseño tiene que ser sobrio, con fotos grandes y mucho aire.
  - Las fotos son mayormente verticales, y la grilla no las recorta.
- **Ink Mortal** (`@ink.mortall`, marca INKM◆RTAL, la tatuadora del estudio piloto):
  - Blackwork, ornamental y freehand, con piezas grandes, influencia japonesa y formas neotribales.
  - Paleta casi monocromática: negro, blanco y grises, con el verde de las plantas y algún dorado como acento.
  - Motivo recurrente: la espiral.
  - Le gusta Tool. Como inspiración sirven la geometría sagrada, la proporción áurea y la espiral, sin usar los logos de la banda ni obras con derechos de autor.
- **Emma:** pendiente; falta ver su Instagram.
- **El estudio** (`@alkimya.tattoo`): pendiente.

---

## 14. Impacto en los demás documentos

- **Doc 01:** el blog pasa de «fuera del MVP» a primera entrega, y se suman los permisos por página. Actualizado a la versión 1.4.
- **Doc 04:** actualizado a la versión 1.3, con las entidades de la versión 1 y la propuesta de Página pública.
- **Doc 05:** actualizado a la versión 1.3, con las decisiones D-46 a D-56, los pendientes P-19 a P-30 y el glosario del blog.
- **Doc 06:** se suman las páginas públicas, la dirección por página y la entrega del HTML con metadatos. Actualizado a la versión 1.3.
- **Doc 09:** nuevo. Estado del proyecto frente al plan y orden de lo que falta (D-60).

---

## Historial de versiones

| Versión | Fecha | Cambios |
| --- | --- | --- |
| 2.27 | 24/12/2026 | Decisión D-82 y el crédito en los trabajos: contenido (6), detalle y «Sobre» (7.3 y 7.4), panel (8), RN-BLG-15 implementada (9) y el plan (11). |
| 2.26 | 22/12/2026 | Decisión D-81 y las invitaciones: permisos (5), las pantallas Tatuadores, Invitación y Estudios (8), RN-BLG-16 implementada (9) y el plan (11). |
| 2.25 | 21/12/2026 | Decisión D-80: **Ver página** y **Verla en el sitio** en el panel (8), y las visitas desde el panel, que no cuentan durante una hora (RN-BLG-14). |
| 2.24 | 21/12/2026 | Decisión D-79: una cuenta es de un estudio o de un tatuador. Cambian los permisos (5), el panel sin selector (8) y RN-BLG-12 (9). |
| 2.23 | 21/12/2026 | Decisión D-78, el diseño de los tatuadores en varios estudios: permisos (5), panel (8) y RN-BLG-15 y RN-BLG-16 (9). P-29 figura como resuelto, igual que en el doc 05. |
| 2.22 | 21/12/2026 | Decisión D-77 y las visitas (D-74): RN-BLG-14 implementada, el alcance (3.1 y 3.2), el sitio (7), el panel (8) y el plan (11). |
| 2.21 | 21/12/2026 | RN-BLG-17: qué hacen los botones **Negrita** y **Cursiva** para que lo marcado siempre se vea. |
| 2.20 | 20/12/2026 | El mapa (D-73): la ubicación, los horarios y el link de Google Maps en todas las páginas (4, 7.4 y 8), la regla RN-BLG-19 y el plan (11). |
| 2.19 | 20/12/2026 | El formato de texto (D-72): RN-BLG-17 implementada, con la regla de las marcas; el detalle (7), el panel (8) y el plan (11). |
| 2.18 | 17/12/2026 | Los comandos de consola (D-76) y la suspensión (D-69): RN-BLG-18 implementada, el inicio de sesión (8) y el plan (11). |
| 2.17 | 17/12/2026 | La ampliación de la versión 1 (D-71) y sus decisiones, D-69 a D-76: alcance (3.1 y 3.2), páginas (4), permisos (5), contenido (6), sitio (7), panel (8), reglas RN-BLG-14 a RN-BLG-18 (9) y plan (11). |
| 2.16 | 13/12/2026 | El sitemap y `robots.txt` (sección 7.5). La portada de la raíz queda para después (sección 4). |
| 2.15 | 12/12/2026 | Las vistas previas, implementadas (sección 7.5). Decisiones D-67 y D-68. |
| 2.14 | 12/12/2026 | En el celular, las pestañas también se pasan deslizando el dedo (sección 7.2). |
| 2.13 | 12/12/2026 | Decisión D-65: eliminar una publicación (RN-BLG-06, sección 8). |
| 2.12 | 12/12/2026 | Decisión D-66: el consentimiento del cliente, solo para los trabajos (RN-BLG-03). |
| 2.11 | 12/12/2026 | El sitio público, implementado según el wireframe (sección 11). |
| 2.10 | 11/12/2026 | «Mi página» en el panel, lista (sección 11). |
| 2.9 | 11/12/2026 | La preparación para producción, lista en local (sección 11, doc 08). |
| 2.8 | 11/12/2026 | Hosting en pausa (D-61): hasta que el producto esté terminado, todo corre en local. La sección 11 suma el orden nuevo. |
| 2.7 | 11/12/2026 | La fecha del 17/11 venció: la versión 1 sigue sin fecha nueva (D-60), y la sección 11 pasa a ordenar lo que falta por prioridad. Los docs 01 y 06 suman el blog (sección 14). |
| 2.6 | 23/11/2026 | El panel crea y edita publicaciones, con fotos, consentimiento y publicar (sección 8). Decisión D-59: las fotos se achican en el navegador, se suben de a una y se ordenan con botones. |
| 2.5 | 17/11/2026 | El wireframe del sitio, en `docs/wireframes/sitio/` (sección 7), para revisarlo con los artistas. |
| 2.4 | 29/10/2026 | Endpoints públicos implementados: RN-BLG-01, RN-BLG-02, RN-BLG-12 y RN-BLG-13. Decisión D-57: la caché del sitio. |
| 2.3 | 29/10/2026 | La Página pública, implementada con sus dos fotos (R-16): el panel las sube, las reemplaza y las quita. |
| 2.2 | 29/10/2026 | Plan nuevo hasta el 17/11 (sección 11): el backend se termina hasta el 2/11; el panel y el primer despliegue van del 3 al 9/11, y el sitio, del 10 al 16/11. Se aplica el primer recorte: tema visual común para las tres páginas. |
| 2.1 | 16/10/2026 | Estado de las reglas: RN-BLG-07 y RN-BLG-11 implementadas; RN-BLG-12, en parte. La Página pública, implementada en el backend sin sus fotos. |
| 2.0 | 16/10/2026 | Se cierran las preguntas de la 1.0 y el alcance se achica a un portfolio parecido a Instagram, con páginas por estudio y por artista. Decisiones D-48 a D-56. Reglas RN-BLG-11 a RN-BLG-13; RN-BLG-07 ampliada, RN-BLG-08 postergada y RN-BLG-09 reemplazada. Pasa a Markdown, en `docs/` del repositorio. |
| 1.0 | 4/10/2026 | Borrador inicial para discutir. |
