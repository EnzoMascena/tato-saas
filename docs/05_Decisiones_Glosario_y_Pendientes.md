# Documento 05 · Decisiones, glosario y pendientes

Por qué se decidió cada cosa, vocabulario del dominio y temas abiertos.

| Versión | Fecha | Estado | Relacionados |
| --- | --- | --- | --- |
| 1.21 | 21 de diciembre de 2026 | Documento vivo | Docs 01 a 04 y 06 a 09 |

> **Novedades de la versión 1.3:** se cierran las preguntas del documento 07 (blog y portfolio). Se suman las decisiones D-46 a D-56 y los pendientes P-19 a P-30, y el glosario incorpora el vocabulario del blog. Pasa a Markdown, en `docs/` del repositorio.

---

## 1. Registro de decisiones

Las reglas vigentes están en los documentos 02, 03 y 07. Este registro explica el porqué y qué alternativas se descartaron.

| ID | Decisión | Motivo o alternativa descartada | Ver |
| --- | --- | --- | --- |
| D-01 | SaaS multi-tenant desde el día uno; el estudio de la hermana del desarrollador es el piloto. | El objetivo siempre fue un SaaS; el piloto funciona como tester. | Doc 01 |
| D-02 | Facturación por usuario (asiento). Los roles acumulados del Dueño ocupan un solo asiento. | | Doc 01 |
| D-03 | Roles: Dueño (acumula Tatuador y Administrativo), Tatuador exclusivo, Administrativo exclusivo. Modificada por D-79 para la versión 1: el Dueño no acumula Tatuador. | Quien paga un asiento de Administrativo no puede ser Tatuador, y viceversa. | Doc 01 |
| D-04 | Un estudio puede tener varios Dueños. | Los estudios grandes suelen ser sociedades. | Doc 01 |
| D-05 | MVP: Agenda y Turnos, Clientes, Tatuajes, Sesiones con walk-ins, roles y notificaciones in-app. | Blog, Finanzas, email/WhatsApp y reserva online quedan para después. El blog pasa a ser la primera entrega (D-46). | Doc 01 |
| D-06 | Estados del tatuaje: En Proceso, Finalizado, Cancelado. | Se descartó «En espera»: trabajar sobre tatuajes prometidos complica todo, y la promo de regalo se hacía en el momento. | RN-TAT-02 |
| D-07 | Se agrega Cancelado para tatuajes. | Hay proyectos que se abandonan a mitad de camino. | RN-TAT-05 |
| D-08 | Completitud de la ficha independiente del estado, con 8 campos obligatorios. | | RN-TAT-06 |
| D-09 | Pestaña fija «Tatuajes incompletos» para el Administrativo. | Los tatuadores cargan lo mínimo y el Administrativo completa. | RN-TAT-07 |
| D-10 | Finalizados visibles para todos los tatuadores; En Proceso y Cancelados solo para asignados y roles superiores. | | RN-VIS-02, 03 |
| D-11 | Opción «Publicar en blog» al finalizar; el blog se precargará con tatuajes finalizados. | Post-MVP. | RN-TAT-11 |
| D-12 | Notificaciones del MVP solo in-app. | Email y WhatsApp más adelante; WhatsApp es el objetivo final. | RN-NOT-01, 03 |
| D-13 | Tatuadores y Administrativos pueden crear clientes. | | RN-CLI-02 |
| D-14 | Jerarquía Cliente → Tatuaje → Sesión; la sesión viene de un turno o es walk-in. | | RN-SES-02, 03 |
| D-15 | Walk-ins desde el MVP. | Se evaluó dejarlos para después; se prefirió que queden resueltos desde el inicio. | RN-SES-05 |
| D-16 | Un turno puede producir varias sesiones (varios tatuajes en una visita). | Caso raro, pero el sistema es para muchos estudios. | RN-SES-04 |
| D-17 | Tatuador responsable más co-tatuadores; el responsable define los porcentajes. | Se descartaron «mitad y mitad automático» y «cada uno anota lo suyo». | RN-COT-01 a 04 |
| D-18 | Bloqueo de calendario del co-tatuador para turnos nuevos, respetando los preexistentes. | | RN-COT-05 |
| D-19 | La seña es entidad de primer nivel, prerrequisito del turno y asociada al turno. | Se descartó asociarla al tatuaje completo. | RN-SEN-01 |
| D-20 | Seña de pago único, no reembolsable, transferible hasta 2 veces. | Se descartaron pagos parciales. | RN-SEN-02 a 04 |
| D-21 | Vencimiento de la seña a los 14 días del pago. | Evita señas pagadas para tatuarse dentro de un año. | RN-SEN-05 |
| D-22 | Estados del turno: En espera, En proceso, Finalizado, Cancelado e Indefinido. Cancelados e indefinidos se conservan. | | Doc 03, 3.2 |
| D-23 | Cancelado es manual; Indefinido es automático (ausencia a las 00:00 del día siguiente o seña vencida). | El día siguiente da margen a llegadas tarde y olvidos. | RN-TUR-05, 06 |
| D-24 | Reagendamiento sobre el mismo registro con contador (opción A). | Se descartó crear un turno nuevo por reagendamiento (opción B). Si hiciera falta auditoría, se agrega una tabla de historial más adelante. | RN-TUR-04 |
| D-25 | Monto acordado en el turno (congelado), monto total en el tatuaje (editable) y saldo calculado en vivo. | Se descartó guardar saldos precalculados y guardar el restante en la seña. | RN-MON-01 a 04 |
| D-26 | Un Tatuador que hace clic en un turno ajeno ve un panel reducido, sin cliente ni montos. | | RN-CAL-04 |
| D-27 | Calendario mensual estilo Google Calendar, igual para todos, con nombre e imagen del tatuador y hora. | | RN-CAL-01 a 03 |
| D-28 | Los tatuajes se crean desde su propio apartado, eligiendo walk-in o un turno (excepto Cancelado e Indefinido). | | RN-TAT-09 |
| D-29 | Numeración legible: nº de seña, nº de turno del estudio y nº de turno del tatuador. | | RN-TUR-02 |
| D-30 | Cualquier usuario puede registrar una seña; se guarda quién la registró. | El orden es responsabilidad del Administrativo. | RN-SEN-06 |
| D-31 | Inclinación por desarrollo propio (no definitiva). | Tras relevar competidores y plantillas. | Doc 01 |
| D-32 | WhatsApp y Mercado Pago son indispensables para el mercado argentino (post-MVP). | | Doc 01 |
| D-33 | Stack base: ASP.NET Core sobre .NET 10, SQL Server 2025 y React con TypeScript. | Elección del equipo. Confirma el desarrollo propio (D-31). | Doc 06 |
| D-34 | Plazo de vencimiento de la seña y máximo de reagendamientos configurables por estudio, con 14 días y 2 reagendamientos por defecto. | Principio «nada hardcodeado». Reemplaza los valores fijos de D-20 y D-21 y cierra P-10. | RN-SEN-04, 05 |
| D-35 | Principio rector: calidad, escalabilidad y mantenibilidad por sobre la velocidad de desarrollo. | Se descarta optimizar para terminar lo antes posible. | Doc 06 |
| D-36 | Patrones de diseño donde resuelvan un problema concreto del dominio (catálogo en el doc 06). | Se descarta aplicar patrones «por cumplir». | Doc 06, 9 |
| D-37 | Clean Architecture como estilo arquitectónico base. | Facilita integrar APIs externas y mantener el sistema. Se descarta la arquitectura en capas tradicional, donde el negocio depende del acceso a datos. | Doc 06, 3 |
| D-38 | Monolito modular como variante de Clean Architecture: un solo despliegue dividido en módulos de negocio. | Se descartan los microservicios por ahora: multiplican la complejidad sin beneficio real a este tamaño. | Doc 06, 3 |
| D-39 | Sesión con cookie HttpOnly de ASP.NET Core Identity. | JWT solo si se suman apps móviles o una API pública; ambos esquemas pueden convivir. | Doc 06, 7.1 |
| D-40 | Interfaz con Tailwind CSS y shadcn/ui. | Se descarta Bootstrap. | Doc 06, 2 |
| D-41 | Doble factor fuera del MVP; se activa cuando la app crezca, empezando por los Dueños. | Identity ya lo soporta: activarlo es configuración, no rediseño. | Doc 06, 7.1 |
| D-42 | Multi-tenancy: base compartida con EstudioId en todas las tablas del estudio, filtros con nombre de EF Core y Row-Level Security como segunda línea de defensa. | Cierra P-16. | Doc 06, 4 |
| D-43 | Fechas guardadas en UTC; en pantalla, hora y formato argentinos; zona horaria por estudio con Argentina por defecto. | Evita que la regla de las 00:00 se dispare a las 21:00 si el servidor corre en UTC, y permite estudios de otros países. | Doc 06, 5 |
| D-44 | Metas medibles iniciales de capacidad, rendimiento, disponibilidad y backups. | Convierten «escalable» en criterios que se verifican con pruebas de carga. Cierra P-14. | Doc 06, 8.1 |
| D-45 | Se aprueban el resto del stack y la arquitectura del documento 06 tal como se propusieron. | Cierra la validación del documento 06 (P-17). | Doc 06 |
| D-46 | El blog es la primera entrega, antes del 17/11/2026 (fecha vencida: la reemplaza D-60); el MVP de gestión continúa después. | Viaje de trabajo de la tatuadora a Bolivia: quiere un portfolio profesional para compartir. Modifica D-05. | Doc 07 |
| D-47 | El blog usa la misma tecnología que el MVP: React con TypeScript, ASP.NET Core y SQL Server. | Un solo stack para aprender y mantener. | Doc 07 |
| D-48 | Alcance de la versión 1 del blog: un portfolio parecido a Instagram, con trabajos, blog y «Sobre». Diseños, fechas de viaje, filtros, botones de WhatsApp por trabajo y videos quedan para después. | Llegar al 17/11 con lo que el estudio va a usar. El formato de Instagram ya lo conocen el estudio y sus clientes. | Doc 07, 3 |
| D-49 | Una página pública por estudio y una por cada artista, independientes y con la misma estructura. El diseño visual de cada una se configura por página. | Cada artista tiene su propia marca, y el estudio la suya. Una sola estructura se construye y se mantiene una vez. | Doc 07, 4 |
| D-50 | Una sola entidad Publicación, con tipo Trabajo o Blog, de 1 a 10 fotos y texto de hasta 2200 caracteres. | Los dos tipos tienen las mismas reglas. Se descarta una entidad aparte para el blog. | Doc 07, 6 |
| D-51 | Permisos por página: cada artista gestiona la suya y nadie más la edita; en la página del estudio, Dueño y Administrativo gestionan todo, y el Tatuador crea y edita lo suyo sin publicar. Modificada por D-79: el Tatuador ya no entra a la página del estudio. | Cada página es de quien la representa. Cierra P-21. | Doc 07, 5 |
| D-52 | Un dominio de la plataforma con una ruta por página, que sale del nombre que elige cada uno. | Es lo más simple para empezar y no impide dominios propios después. Cierra P-24. | RN-BLG-07 |
| D-53 | El contacto son links a Instagram y WhatsApp en el encabezado de cada página. | Es como los contactan hoy. Cierra P-27. | Doc 07, 7.1 |
| D-54 | El consentimiento del cliente se pide para cualquier publicación, sea trabajo o blog. **Modificada por D-66:** solo para los trabajos. | Ya está implementado, es una sola casilla en el panel y protege al estudio. | RN-BLG-03 |
| D-55 | En la versión 1, los estudios y los usuarios los da de alta el desarrollador por consola. | Para un solo estudio piloto no hace falta registro. Cierra P-19. Aplicada en el corte 1. | Doc 07 |
| D-56 | Dos aplicaciones de front, el sitio y el panel, en el mismo repositorio. | El sitio queda liviano y sin login; el panel crece hasta ser la app del MVP. Cierra P-28. Aplicada en el corte 0. | Doc 07, 10 |
| D-57 | Caché del sitio público: la caché de salida de ASP.NET Core, en memoria, guarda las páginas y las publicaciones y se vacía entera con cualquier cambio desde el panel. Para el navegador, los datos se guardan un minuto (`public, max-age=60`) y las fotos una hora (`public, max-age=3600`), que también guarda Cloudflare. Algo que se oculta deja de verse en el sitio en hasta un minuto, y su foto, por link directo, hasta una hora. | Con una sola instancia alcanza la memoria: Redis queda para cuando haya varias (doc 06). A esta escala, vaciar todo es lo más simple y nunca deja nada viejo. Los tiempos equilibran lo que tarda en desaparecer algo oculto con no pedirle todo al servidor en cada visita. Se invalida en un filtro de la API, así Application no depende de ASP.NET. | Doc 07, 10 |
| D-58 | El cliente de la API del front se genera con Orval desde una copia versionada del OpenAPI (`frontend/packages/api-client/openapi.json`), y el código generado también se versiona. Cada endpoint tiene su nombre (`[EndpointName]`), que es su `operationId`, y un test de arquitectura lo exige. Todos los pedidos pasan por un único fetch, que suma el token antiforgery y convierte los errores en `ErrorApi`. | Generar no depende de que la API esté levantada, y los cambios del contrato se ven en cada pull request. Con nombres propios, el cliente se lee en castellano (`useListarPublicaciones`) en lugar de los que Orval arma con la ruta (`getApiPublicacionesId`). Se descartó generar desde la API corriendo en cada build. | README, «Frontend» |
| D-59 | Fotos en el panel: se achican en el navegador a 2048 px de lado, en JPEG, antes de subirlas; se suben de a una, cada una con la versión que devolvió la anterior; y se ordenan con botones ↑ y ↓ en lugar de arrastrar. Una foto que el navegador no puede leer (HEIC en algunos Android) se sube como está y la API la acepta o la rechaza con su mensaje. | Casi todo se carga desde el celular y con datos móviles, y la API guarda como máximo 2048 px de todos modos. De a una, porque cada subida usa la versión de la anterior (concurrencia optimista) y dos a la vez chocarían entre sí. Los botones andan mejor que arrastrar en una pantalla táctil. Se descartó una barra de porcentaje: `fetch` no informa cuánto se subió, y `XMLHttpRequest` sería un camino aparte del cliente de la API. | Doc 07, 8 |
| D-60 | La versión 1 no tiene una fecha nueva: lo que falta se ordena por prioridad y dependencia, en el doc 09. Modifica D-46. | La fecha del 17/11/2026 venció. Comprometer otra no ayuda a terminar; ordenar lo que falta y destrabar lo que bloquea, sí. | Doc 09 |
| D-61 | Hasta que el producto esté terminado, todo corre en local, en la PC del desarrollador, con Docker Compose (SQL Server Express, API y Caddy). No se contrata hosting ni dominio, ni se usan servicios en la nube, tampoco sus capas gratuitas. El estudio piloto prueba desde el celular con un túnel temporal gratuito (Cloudflare Quick Tunnel, sin cuenta ni dominio: la dirección es pública pero al azar, y el panel pide iniciar sesión. No admite restringir el acceso por mail, que exige un túnel con nombre y un dominio). P-18 queda en pausa y se reabre cuando la app sea vendible y el estudio piloto la haya probado. | No pagar mientras no haya un producto para vender. El bloque 4 se hace igual, así que el mismo compose sirve para el servidor que se elija después y no se pierde trabajo. Se descartaron por ahora un VPS, Azure (App Service y Azure SQL, también con el crédito para estudiantes) y Vercel para el front: Vercel no corre la API .NET ni SQL Server, y las ofertas gratuitas de la nube vencen o pausan la base. Consecuencias: el sitio no está abierto al público hasta reabrir P-18, y el túnel solo anda con la PC prendida y cambia de dirección cada vez. Modifica el «cuanto antes» del primer despliegue (doc 07, sección 11). | Doc 09 |
| D-62 | Las claves de Data Protection, que cifran la cookie de sesión, se guardan en una carpeta montada como volumen (`DataProtection:CarpetaClaves`), que entra en los backups. En producción es obligatoria: si falta, la API no arranca. | Sin claves persistentes, cada despliegue cierra todas las sesiones. Guardarlas en la base suma un paquete y una migración, y con un solo servidor no gana nada. Quedan sin cifrar en el disco: las protegen los permisos del equipo. | README, «Configuración» |
| D-63 | Las migraciones se aplican con un bundle de EF Core (`efbundle`), que sale de la misma imagen que la API y se corre a mano antes de levantar una versión nueva: `docker compose run --rm migraciones`. La API nunca migra al arrancar. | Un solo comando, sin instalar .NET ni `dotnet-ef` donde corre. Si la API migrara al arrancar, un error de migración la dejaría caída, y dos instancias competirían. Se descartó el script idempotente: hay que regenerarlo en cada versión y correrlo con `sqlcmd`. | Doc 08 |
| D-64 | Backups: completo una vez por día y del registro cada hora, con la base en modelo de recuperación completo. Se programan fuera de SQL Server, que en Express no trae SQL Server Agent: con el Programador de tareas mientras todo corre en la PC (D-61) y con cron en un servidor. `sqlcmd` corre en un contenedor aparte, porque la imagen de SQL Server no lo trae. Quedan 7 días en el volumen, y rclone copia los backups, las fotos y las claves de Data Protection fuera de los volúmenes, sin borrar nunca nada: por ahora, a una carpeta de otro disco; al reabrir P-18, a un bucket fuera del servidor. `restaurar.sh` aplica el completo y los del registro, en orden. | Cumple D-44: perder como máximo una hora de datos y restaurar en menos de cuatro horas. La carpeta de otro disco es lo que permite D-61, sin servicios en la nube: protege de perder los volúmenes de Docker, pero no de perder la PC entera. | Doc 08 |
| D-65 | Una publicación se puede eliminar, en cualquier estado: se borran la publicación, sus fotos y sus archivos, y no se puede deshacer. Pide confirmar, lleva la versión y lo puede hacer quien puede publicarla u ocultarla (D-51). Es la excepción a «sin borrados operativos»: Ocultar sigue siendo la forma de sacarla del sitio sin perderla (RN-BLG-06). | Si un cliente retira su permiso, una publicación oculta seguía guardando sus fotos. También sirve para borrar pruebas y errores de carga. | RN-BLG-06 |
| D-66 | El consentimiento del cliente (RN-BLG-03) se pide solo para publicar un trabajo. Una entrada del blog se publica sin él, y una entrada publicada sin consentimiento no puede pasar a ser un trabajo. Modifica D-54. | Una entrada del blog no muestra necesariamente el trabajo de un cliente: un aviso de dónde se va a tatuar no tiene a quién pedirle permiso. Riesgo aceptado: una entrada con la foto del tatuaje de un cliente queda sin ese resguardo. | RN-BLG-03 |
| D-67 | Las vistas previas: Caddy reconoce a los robots que arman la tarjeta de un link (WhatsApp, `facebookexternalhit` de Instagram y Facebook, Twitter, Telegram y otros) por su User-Agent, y solo a ellos les pasa el HTML con Open Graph que arma la API. Las personas reciben el sitio de siempre. Las direcciones de la tarjeta salen del dominio con el que llegó el pedido. | Esos robots no ejecutan JavaScript. Entregarle a todos la página completa desde la API la ataba a cómo se compila el front. Google no va en la lista: ejecuta JavaScript y ve el sitio como una persona. Si aparece un robot nuevo, se suma al `Caddyfile`. | Doc 07, 7.5 |
| D-68 | La foto de la vista previa sale en JPEG, convertida en el momento desde la versión de galería, con caché de una hora. Lo transparente queda blanco. | WhatsApp no muestra bien WebP. Convertirla en el momento no cambia cómo se suben las fotos ni obliga a procesar las que ya están, y solo la piden los robots. Se descartó guardar un cuarto tamaño al subir. | Doc 07, 7.5 |
| D-69 | Un usuario se puede suspender y reactivar por consola, por ejemplo si no paga el mantenimiento. Por ahora, un usuario suspendido no puede iniciar sesión en el panel, y sus páginas siguen visibles en el sitio. Más adelante se puede pasar a ocultar también sus páginas. | Con pocos clientes y recién empezando, conviene no castigar la página pública por un atraso. La suspensión queda guardada como un estado del usuario, así que endurecerla después es un cambio chico. | Doc 01, 4 |
| D-70 | El diseño visual de cada página es un tema hecho a medida con su dueño: colores, tipografías, adornos, fondos y forma de los botones. Cambia el aspecto, no la estructura ni las funciones. Cada página guarda qué tema usa, y se lo asigna el desarrollador por consola; quien no tiene uno propio usa el tema base. Las tipografías y las imágenes tienen licencia libre o las compra el cliente, y en cada tema se revisa que se lea bien (contraste). Actualiza D-49. | Es lo que se vende además del usuario (doc 01, 4). Si cada diseño pudiera cambiar la estructura, cada cliente sería un sitio distinto y cada novedad habría que hacerla una vez por cliente. Mientras sean pocos clientes, cada tema nuevo es un PR chico; si son muchos, se piensa un editor de temas. | R-14 |
| D-71 | La versión 1 suma, antes de la prueba con el estudio piloto: los comandos de consola para administrar (D-76), el formato de texto (D-72), el mapa (D-73), las visitas (D-74), la suspensión de usuarios (D-69), los tatuadores en varios estudios (D-75) y los temas a medida (D-70), en ese orden. Amplía D-48. | Es lo que hace vendible el producto para los tatuadores (doc 01, 4). Corre la versión 1 varias semanas, pero el estudio piloto puede empezar a cargar contenido con lo que hay: lo nuevo le llega como actualización, sin perder lo cargado. | Doc 07, 3.1 y 11 |
| D-72 | Los textos largos (el de las publicaciones, la bio, el «Sobre» y los horarios) admiten negrita y cursiva como en WhatsApp: `*negrita*` y `_cursiva_`. En el panel, dos botones las agregan alrededor del texto elegido. Se guarda texto común con esas marcas: el sitio las muestra con formato, y la vista previa las saca. Los títulos, los nombres y la ubicación no llevan formato. Los emojis ya funcionan. | Es el formato que el estudio y sus clientes ya usan. Guardar texto común evita que alguien pueda meter código, no cambia el límite de 2200 caracteres y no suma paquetes. Se descartó un editor tipo Word: suma una librería, guarda HTML que hay que limpiar y es incómodo en el celular. | RN-BLG-17 |
| D-73 | Cada página, la del estudio y la de cada artista, puede tener un link de Google Maps además del texto de la ubicación. Al guardarlo, la API saca las coordenadas, y el sitio muestra un mapa chico del lugar con el botón **Abrir en Google Maps**. Qué tan exacto es lo decide cada uno con el link: un local o una ciudad. Los artistas tienen también ubicación y horarios, como el estudio. | Hay tatuadores que trabajan en su casa o solos, y también necesitan mostrar dónde. Google Maps es el que todos reconocen. Riesgo aceptado: el mapa carga contenido de Google en la página del visitante, y la política de seguridad del sitio (CSP) tiene que permitirlo. Se descartó OpenStreetMap, que no rastrea pero es menos conocido. | Doc 07, 7.4 |
| D-74 | Cada publicación muestra cuántas veces se vio, con un ojito, sobre su foto en la grilla y en el detalle, en el sitio y en el panel. El número es público, como en Instagram o TikTok. Una visita es abrir la publicación, y el mismo navegador suma una sola vez cada 24 horas: lo recuerda el propio navegador del visitante, y en el servidor no se guarda nada de quién la vio. Los robots no cuentan. Ampliada por D-77. | Es lo que los tatuadores conocen de Instagram, y les muestra qué trabajos interesan. Contar una vez por día y por navegador evita que recargar infle un número que es público, sin guardar datos personales. Se descartó contar personas, porque exige identificar al visitante. | RN-BLG-14 |
| D-75 | Un tatuador tiene su cuenta y su página propias, que son solo suyas, y puede pertenecer a varios estudios a la vez: se suma a uno con un link de invitación que genera el estudio. Un trabajo publicado en la página de un estudio indica qué tatuadores lo hicieron, uno o más, elegidos al subirlo entre los del estudio. Si un tatuador deja el estudio, el trabajo queda en la página del estudio con su crédito. Si quiere, el tatuador publica el mismo trabajo en su página como una publicación aparte. Cierra P-29. Cambia el aislamiento por estudio (D-42) para la cuenta y la página del tatuador, y los permisos por página (D-51): el modelo se diseña antes del código (R-17). Detallada por D-78. | Es como trabajan los tatuadores: muchos pasan por varios estudios, o tatúan para un estudio comercial y no quieren mostrar ese trabajo en su perfil. La cuenta y la página son lo que compra el tatuador, así que no pueden depender de un estudio. | RN-BLG-15, RN-BLG-16 |
| D-76 | Las cuentas las sigue creando el desarrollador por consola (D-55): en la versión 1 no hay registro abierto. Al tatuador se le vende su usuario, con un pago inicial y después un mantenimiento chico, y aparte el diseño a medida de su página (D-70). Para administrar hay comandos de consola: listar y editar estudios y usuarios, cambiar la contraseña, y suspender y reactivar. | Abrir el registro exige mandar mails (para confirmar la cuenta y para «Olvidé mi contraseña»), frenar cuentas falsas, moderar (P-30) y una política de privacidad. Con pocos clientes alcanza con que el desarrollador cree las cuentas y cambie las contraseñas olvidadas. | Doc 01, 4 |
| D-77 | Cada visita queda en un registro: qué se abrió, la fecha y la hora, el país y desde dónde llegó (Instagram, WhatsApp, Google, otra web o directo). Cuentan las visitas a cada publicación y también a cada página. Los registros se borran a los 6 meses. El total de cada publicación, el del ojito, va en un contador aparte que nunca baja. En el sitio, el ojito aparece desde la primera visita; en el panel, siempre. La pantalla de métricas se hace después de la versión 1. Amplía D-74. | Los tatuadores van a querer métricas, y son algo para vender (P-31): lo que no se registra ahora no se recupera después. El borrado a los 6 meses le pone un techo a la tabla, y el contador aparte hace que no afecte al número público. Del país se guarda solo el código, nunca la IP, y nada de quién fue. Límite conocido: WhatsApp casi nunca avisa que el link viene de ahí, así que muchas de esas visitas quedan como directas, salvo que el link lleve `?de=wsp`. Se descartaron un total sin registros, que no permite métricas, y un total por día, que no dice desde dónde llegaron. | RN-BLG-14 |
| D-78 | Cada tatuador tiene su propio **espacio**, que en la base es un estudio de una sola persona: ahí están su página, sus publicaciones, sus fotos y sus visitas. Una cuenta puede ser integrante de varios espacios, con un rol en cada uno, y en el panel elige en cuál está. La invitación a un estudio es un link que genera un Dueño, sirve una sola vez y vence a los 7 días; el tatuador la acepta con su sesión iniciada. Se va cuando quiere, o lo saca un Dueño, y los trabajos quedan en el estudio con su crédito. El crédito es opcional: el panel lo pide, pero deja publicar sin él. Para mostrar en su página un trabajo del estudio, el tatuador lo sube de nuevo: por ahora no hay un botón que lo copie. Detalla D-75. Modificada por D-79: cada cuenta maneja un solo espacio, sin elegir. | El aislamiento por estudio (D-42) queda como está: lo del tatuador está en su espacio, y ningún estudio lo ve ni lo toca. Se descartó sacar la cuenta y la página del tatuador de ese aislamiento, porque obligaba a revisar una por una las consultas, que es donde se filtran datos. El crédito es opcional porque solo se puede elegir entre los tatuadores del estudio que están en Tato: si trabajó alguien sin cuenta, obligarlo haría que el trabajo no se pueda publicar, o que lleve el nombre de otro. | RN-BLG-15, RN-BLG-16 |
| D-79 | Una cuenta es de un estudio o de un tatuador, nunca de los dos. La de un estudio es de un Dueño o de un Administrativo, y maneja solo la página del estudio. La de un tatuador maneja solo su página. Cada cuenta entra directo a su única página, así que el panel no tiene un selector de espacios. Quien es dueño de un estudio y además tatúa tiene dos cuentas, con emails distintos. Un tatuador que se suma a un estudio no entra a la página del estudio: los trabajos los sube el estudio, que elige quién los hizo. El perfil de tatuador se elimina: su nombre, su bio y su Instagram son los de su página. Modifica D-78, D-51 y, en la versión 1, D-03. | Un estudio va a tener funciones que un tatuador no, y separarlas deja claro qué ve cada uno. Si el estudio se vende o cierra, la cuenta y la página del tatuador siguen siendo suyas. Se descartó una cuenta que maneja las dos cosas con un selector: suma una elección al entrar y el riesgo de publicar en la página equivocada. Límite conocido: el dueño que tatúa usa dos emails. | RN-BLG-12, RN-BLG-16 |
| D-80 | El panel tiene el botón **Ver página**, que abre en el sitio la página de la cuenta, y cada publicación publicada, **Verla en el sitio**. Aparecen solo si la página se ve en el sitio: oculta o sin crear, no están. Abren otra pestaña con una marca en el link (`?de=panel`): el sitio la borra de la dirección, y ese navegador no suma visitas durante una hora. El link que se copia, del botón o de la dirección, va sin la marca. En la versión 1, el Administrativo no ve los botones, porque la API no le da la página (D-51). Amplía D-74 y D-77. | Quien carga el contenido mira seguido su página, y eso no tiene que inflar un número que es público. Se marca el navegador y no la IP: el WiFi del estudio la comparte con los clientes, cambia al pasar a los datos, y D-77 dice que nunca se guarda. Que la marca no quede en lo que se copia hace que, si alguien comparte ese link, esas visitas cuenten. Límites conocidos: si se entra escribiendo la dirección, o con «Abrir en una pestaña nueva», la visita cuenta; y desde los links de los túneles el botón no anda hasta que haya dominio (D-61). Se descartó que, con la página oculta, el botón lleve a «Mi página»: el mismo botón haría dos cosas distintas. | RN-BLG-14, doc 07, 8 |

---

## 2. Glosario

> **Atención:** «En proceso», «Finalizado» y «Cancelado» existen como estados del turno y del tatuaje, con significados distintos. Indicar siempre a cuál se refiere.

| Término | Definición |
| --- | --- |
| Estudio | Cliente de la plataforma (tenant). Sus datos están aislados de los de otros estudios. |
| Usuario | Cuenta de acceso de una persona del estudio. Ocupa un asiento. |
| Asiento | Unidad de facturación: un usuario. |
| Dueño | Rol superusuario; puede acumular los perfiles de Tatuador y Administrativo. |
| Tatuador | Rol exclusivo de quien tatúa. |
| Administrativo | Rol exclusivo de gestión operativa, sin acceso a acumulados financieros. |
| Artista | En el blog, un usuario con perfil de Tatuador que tiene su propia página pública. |
| Visitante | Persona sin cuenta que ve las páginas públicas. Existe desde la versión 1 del blog. |
| Cliente | Persona que se tatúa o consulta. Pertenece al estudio, no a un tatuador. |
| Tatuaje | Proyecto sobre un cliente; puede requerir varias sesiones. Estados: En Proceso, Finalizado, Cancelado. |
| Sesión | Instancia concreta de trabajo sobre un tatuaje, con fecha real, monto cobrado y fotos de avance. |
| Turno | Bloque agendado en el calendario, originado por una seña. Estados: En espera, En proceso, Finalizado, Cancelado, Indefinido. |
| Seña | Pago anticipado, único y no reembolsable que origina un turno. Es un porcentaje del monto total, vence según el plazo del estudio (por defecto, 14 días) y se puede transferir hasta el máximo configurado (por defecto, 2 veces). |
| Walk-in | Sesión sin turno previo ni seña: el cliente llega sin agendar. |
| Reagendamiento | Cambio de fecha u horario del mismo turno. Consume una de las transferencias permitidas de la seña. |
| Indefinido | Estado automático del turno que indica que la seña se perdió. |
| Tatuador principal | Tatuador al que pertenece un turno. |
| Tatuador responsable | Tatuador a cargo de un tatuaje; define los porcentajes de los co-tatuadores. |
| Co-tatuador | Tatuador que colabora en el turno o el tatuaje de otro y recibe un porcentaje. |
| Bloqueo de co-tatuación | Franja del calendario del co-tatuador en la que no puede agendar turnos nuevos. |
| Ficha completa | Tatuaje con todos los campos obligatorios cargados (RN-TAT-06). |
| Tatuajes incompletos | Pestaña fija del Administrativo con las fichas que faltan completar. |
| Monto acordado | Precio pactado al agendar. Vive en el turno y no cambia. |
| Monto total | Precio vigente del tatuaje. Se hereda del turno y puede renegociarse. |
| Monto cobrado | Lo que se cobra en cada sesión, aparte de la seña. |
| Saldo pendiente | Monto total − seña − montos cobrados. Se calcula, no se guarda. |
| Configuración del estudio | Parámetros de negocio propios de cada estudio, como el plazo de la seña, el máximo de reagendamientos y el máximo de fotos por publicación, con valores por defecto. |
| Página pública | Página del sitio de un estudio o de un artista, con su encabezado, sus publicaciones y su «Sobre». |
| Tema | Diseño visual de una página pública: colores, tipografías, adornos, fondos y forma de los botones. Se hace a medida con su dueño, y quien no tiene uno usa el tema base (D-70). |
| Visita | Cada vez que alguien abre una publicación o una página, una vez por navegador cada 24 horas. El total de cada publicación se muestra con un ojito (D-74), y cada visita se guarda 6 meses, sin datos de quién fue (D-77). No cuentan las de un navegador que abrió el sitio desde el panel, durante una hora (D-80). |
| Espacio | Lo que está aislado del resto: un estudio, o el lugar propio de un tatuador, con su página y sus publicaciones (D-78). |
| Integrante | Una cuenta que es parte de un espacio, con un rol en él. Un tatuador es el Dueño de su espacio, y además puede ser parte de varios estudios, sin entrar a sus páginas (D-78, D-79). |
| Invitación | Link que genera un Dueño para que un tatuador con cuenta se sume a su estudio. Sirve una sola vez y vence a los 7 días (D-75, D-78). |
| Crédito | Los tatuadores que hicieron un trabajo publicado en la página de un estudio. Es opcional (D-75, D-78). |
| Suspensión | Estado de un usuario que no puede iniciar sesión, por ejemplo por no pagar el mantenimiento. Se pone y se saca por consola (D-69). |
| Dirección pública | La parte de la dirección web que identifica una página, por ejemplo `/inkmortal`. Es única en toda la plataforma. |
| Publicación | Contenido de una página pública, con fotos y texto. Tipos: Trabajo (pestaña Trabajos) y Blog (pestaña Blog). Estados: Borrador, Publicada y Oculta. |
| Portada | La primera foto de una publicación. Es la que se ve en la grilla y en las vistas previas. |
| Fijada | Publicación que aparece primero en su página, como las publicaciones fijadas de Instagram. |
| Consentimiento de difusión | Confirmación de que el cliente aceptó que se publiquen las fotos. Se registra quién la confirmó y cuándo. |
| Versión | Marca que cambia cada vez que se guarda una publicación. El panel la manda al guardar: si alguien guardó antes, el cambio se rechaza en lugar de pisar el otro. |
| Puerto | Interfaz que define el sistema para comunicarse con algo externo: pagos, mensajería o archivos. |
| Adaptador | Implementación de un puerto para un proveedor concreto, como Mercado Pago o WhatsApp. |
| Outbox | Tabla donde se guardan los mensajes salientes en la misma transacción, para enviarlos después con reintentos. |
| Webhook | Aviso que un proveedor externo envía al sistema cuando ocurre algo, por ejemplo un pago aprobado. |
| Row-Level Security | Filtro del propio SQL Server que limita las filas que ve cada consulta al estudio del usuario. Es la segunda línea de defensa del aislamiento. |
| UTC | Hora universal en la que se guardan las fechas; se convierte a la hora del estudio para mostrarla. |

---

## 3. Pendientes

| ID | Tema | Detalle | Estado |
| --- | --- | --- | --- |
| P-01 | Modelo de datos | Revisión general: el modelo actual no convence. Ver R-01 a R-16 (doc 04). | Abierto |
| P-02 | Cancelado y reagendamiento | Confirmar que un turno Cancelado se reactiva reagendándolo (consume un reagendamiento) y que, si no se reactiva, pasa a Indefinido al vencer la seña. Surge de combinar D-23 con D-24. | Abierto |
| P-03 | Plazo de la seña frente a la fecha del turno | ¿La fecha del turno y la de cada reagendamiento deben caer dentro del plazo de la seña? Si no, el turno vencería antes de realizarse. | Abierto |
| P-04 | Disparadores de estado del turno | Confirmar que En espera → En proceso y En proceso → Finalizado son manuales (la detección de ausencias depende de eso) y quién los marca. | Abierto |
| P-05 | Horarios del turno | Definir si la hora de fin es estimada (inicio + duración aproximada) o real (se registra al terminar). | Abierto |
| P-06 | Señas en tatuajes de varias sesiones | ¿Cada turno lleva seña? ¿El porcentaje se calcula sobre el total del tatuaje o sobre el valor de la sesión? Generalizar la fórmula del saldo para sumar todas las señas. | Abierto |
| P-07 | Continuación de un tatuaje | Flujo para agregar sesiones a un tatuaje En Proceso desde un turno nuevo o un walk-in. | Abierto |
| P-08 | Disponibilidad del co-tatuador | Confirmar la interpretación de RN-COT-03: libre al inicio del turno, respetando sus turnos preexistentes. | Abierto |
| P-09 | Matriz de permisos | Completar las celdas «A definir» (doc 01), incluido qué puede editar un co-tatuador. | Abierto |
| P-10 | Parametrización por estudio | Plazo de la seña y máximo de reagendamientos configurables por estudio, con 14 días y 2 por defecto. | Resuelto (D-34) |
| P-11 | Interfaz de Agenda | Pantalla de registro de seña y creación de turno, detalle del turno, cómo se ven los bloqueos y los walk-ins en la vista mensual, filtros. | Abierto |
| P-12 | Validaciones de agenda | Superposición de turnos, a prueba de dos usuarios agendando a la vez, y demás validaciones del calendario. | Abierto |
| P-13 | Módulo Clientes | Campos de la ficha, datos médicos, consentimiento informado, qué clientes ve un tatuador, búsqueda y filtros. Los datos de salud son sensibles según la Ley 25.326: definir qué se guarda y con qué consentimiento (doc 06, 7.3). | Abierto |
| P-14 | Requisitos no funcionales | Metas iniciales de capacidad, rendimiento, disponibilidad y backups definidas en el doc 06 (8.1). | Resuelto (D-44) |
| P-15 | Arquitectura y stack | Stack (D-33) y Clean Architecture como base (D-37). Detalle en el doc 06. | Resuelto |
| P-16 | Aislamiento multi-tenant | Base compartida con EstudioId, filtros de EF Core y Row-Level Security (doc 06, sección 4). | Resuelto (D-42) |
| P-17 | Puntos a confirmar del doc 06 | Validación completa: monolito modular, sesión, interfaz, doble factor, Row-Level Security, fechas y metas (doc 06, sección 11). | Resuelto (D-38 a D-45) |
| P-18 | Hosting y dominio | **En pausa por D-61:** hasta que la app sea vendible y el estudio piloto la haya probado, todo corre en local. Al reabrirlo falta elegir el nombre de la plataforma, que define el dominio (D-52), y contratar el servidor. Presupuesto: hasta 30.000 ARS por mes. Opciones: servidor alquilado (VPS) con SQL Server Express, más barato y con mantenimiento propio, o servicios gestionados, más cómodos y más caros. La cuota gratuita de Azure SQL no alcanza para el uso diario (ver planilla). Las cotizaciones de la planilla son del 2/10/2026: hay que recotizar, porque la renovación pagada con tarjeta en pesos se pasaba del presupuesto. | En pausa (D-61) |
| P-19 | Alta de usuarios en la versión 1 | ¿Alcanza con que el desarrollador cree el estudio piloto y sus usuarios? | Resuelto (D-55) |
| P-20 | Panel para el celular | El doc 07 1.0 lo citaba sin listarlo en sus preguntas. Queda confirmado: el panel se diseña primero para el celular. | Resuelto (doc 07, 8) |
| P-21 | ¿Quién publica en el blog? | Solo los Dueños, o cada tatuador sus propios trabajos, directo o con aprobación. | Resuelto (D-51) |
| P-22 | Diseños disponibles | ¿Muestran precio? ¿En qué moneda? ¿Son únicos o se pueden tatuar varias veces? | Postergado: fuera de la versión 1 (D-48) |
| P-23 | Próximas fechas | Sección para anunciar viajes, con ciudad y fechas. | Postergado: fuera de la versión 1 (D-48) |
| P-24 | Dirección del sitio | ¿Ruta dentro de la plataforma o dominio propio desde el inicio? | Resuelto (D-52) |
| P-25 | Marca de agua | ¿Las fotos llevan marca de agua? | Abierto |
| P-26 | Permiso de los clientes | ¿Cómo se registra hoy el permiso de los clientes para publicar sus fotos? ¿Alcanza con lo que ya publican en Instagram? Mientras tanto, el panel pide confirmarlo con una casilla (RN-BLG-03). | Abierto |
| P-27 | Contacto | ¿Solo WhatsApp, o también Instagram y un formulario? | Resuelto (D-53) |
| P-28 | Aplicaciones de front | ¿Dos aplicaciones (sitio y panel) o una sola? | Resuelto (D-56) |
| P-29 | Artista sin estudio | Cómo se modela un artista independiente cuando haya alta por autoservicio. | Resuelto (D-75): el tatuador tiene su cuenta y su página propias, y puede pertenecer a varios estudios |
| P-30 | Moderación de páginas de artistas | ¿Un Dueño puede ocultar contenido de la página de un artista de su estudio? Hoy no: cada página es solo de su artista (D-51). | Abierto (cuando haya artistas que no sean Dueños) |
| P-31 | Precios y cobro | ¿Cuánto salen el usuario, el mantenimiento y un diseño a medida? Un dueño que también tatúa, con sus dos cuentas (D-79), ¿paga las dos? ¿Cómo se cobra: a mano, por transferencia o con Mercado Pago? | Abierto (antes de empezar a cobrar) |

---

## 4. Próximos pasos sugeridos

El orden detallado, con el estado de cada parte, está en el doc 09 (D-60). En resumen:

1. Hecho: el panel con «Mi página», la preparación para producción en local (D-61), el sitio público y las vistas previas con el sitemap.
2. La ampliación de la versión 1 (D-71), en este orden: los comandos de consola (D-76), el formato de texto (D-72), el mapa (D-73), las visitas (D-74), la suspensión (D-69), los tatuadores en varios estudios (D-75) y los temas a medida (D-70). Hechos: los comandos de consola y la suspensión, en el mismo bloque, el formato de texto, el mapa y las visitas.
3. En paralelo, el estudio piloto carga su contenido con lo que hay, y se definen los precios y el cobro (P-31).
4. Prueba del estudio piloto, desde el celular, con el túnel temporal.
5. Con la app vendible y probada, reabrir P-18: el nombre de la plataforma, el dominio y el servidor.
6. Después de la versión 1: retomar el MVP. Con las respuestas del estudio piloto, cerrar P-02 a P-08 y P-13, revisar el modelo de datos (P-01) y completar la matriz de permisos (P-09).

---

## 5. Historial de versiones

| Versión | Fecha | Cambios |
| --- | --- | --- |
| 1.21 | 21/12/2026 | Decisión D-80: **Ver página** y **Verla en el sitio** en el panel, sin sumar visitas durante una hora. Glosario: visita. |
| 1.20 | 21/12/2026 | Decisión D-79: una cuenta es de un estudio o de un tatuador. Modifica D-78, D-51 y D-03. |
| 1.19 | 21/12/2026 | Decisión D-78: el diseño de los tatuadores en varios estudios. Glosario: espacio, integrante, invitación y crédito. |
| 1.18 | 21/12/2026 | Decisión D-77: un registro por visita, que se borra a los 6 meses, con el total aparte. Glosario: visita. Próximos pasos: las visitas, hechas. |
| 1.17 | 20/12/2026 | Próximos pasos: el mapa (D-73), hecho. |
| 1.16 | 20/12/2026 | Próximos pasos: el formato de texto (D-72), hecho. |
| 1.15 | 17/12/2026 | Próximos pasos: los comandos de consola (D-76) y la suspensión (D-69), hechos. |
| 1.14 | 17/12/2026 | Decisiones D-69 a D-76: la ampliación de la versión 1 (D-71), con la suspensión de usuarios, los temas a medida, el formato de texto, el mapa, las visitas, los tatuadores en varios estudios y las cuentas por consola con el modelo de venta. Se resuelve P-29 y se suma P-31 (precios y cobro). Glosario: tema, visita, invitación, crédito y suspensión. |
| 1.13 | 12/12/2026 | Decisiones D-67 (los robots de las vistas previas, por su User-Agent) y D-68 (la foto de la vista previa en JPEG). |
| 1.12 | 12/12/2026 | Decisión D-65: eliminar una publicación, con sus fotos y sus archivos. |
| 1.11 | 12/12/2026 | Decisión D-66: el consentimiento del cliente, solo para los trabajos. Modifica D-54. D-65 queda tomada para borrar publicaciones y se registra con su cambio. |
| 1.10 | 11/12/2026 | Decisiones D-63 (migraciones con un bundle, a mano antes de cada versión) y D-64 (backups por día y por hora, con copia fuera de los volúmenes). |
| 1.9 | 11/12/2026 | Decisión D-62: las claves de Data Protection, en una carpeta persistente. |
| 1.8 | 11/12/2026 | Decisión D-61: hasta que el producto esté terminado, todo corre en local con Docker y P-18 queda en pausa. Los próximos pasos, al día. |
| 1.7 | 11/12/2026 | Decisión D-60: la versión 1 no tiene fecha nueva, y lo que falta se ordena en el doc 09. P-18 y los próximos pasos, al día. Los docs 01, 02, 03 y 06 pasan a `docs/` del repositorio. |
| 1.6 | 23/11/2026 | Decisión D-59: las fotos en el panel se achican en el navegador, se suben de a una y se ordenan con botones. |
| 1.5 | 17/11/2026 | Decisión D-58: el cliente de la API del front, generado con Orval desde una copia versionada del OpenAPI, con un nombre para cada endpoint. |
| 1.4 | 29/10/2026 | Decisión D-57: la caché del sitio público y cuánto puede seguir viéndose algo después de ocultarlo. |
| 1.3 | 16/10/2026 | Cierre de las preguntas del documento 07: decisiones D-46 a D-56 (blog como primera entrega, alcance tipo Instagram, páginas por estudio y por artista, una sola entidad Publicación, permisos por página, dirección por página, contacto, consentimiento, alta por consola y dos aplicaciones de front). Se suman P-19 a P-30: se resuelven P-19, P-20, P-21, P-24, P-27 y P-28, se postergan P-22 y P-23, y quedan abiertos P-25, P-26, P-29 y P-30. P-18 suma el presupuesto. Glosario del blog. Pasa a Markdown, en `docs/` del repositorio. |
| 1.2 | 4/10/2026 | Validación del documento 06: decisiones D-38 a D-45 (monolito modular, sesión con cookie, Tailwind con shadcn/ui, doble factor fuera del MVP, multi-tenancy con Row-Level Security, fechas en UTC con hora argentina, metas medibles y aprobación del resto del stack). Se cierran P-14, P-16 y P-17. Se actualizan los documentos 01, 04 y 06 y la planilla. |
| 1.1 | 4/10/2026 | Se suma el documento 06 (stack y arquitectura). Decisiones D-33 a D-37: stack, parámetros configurables por estudio, calidad sobre velocidad, patrones de diseño y Clean Architecture. Se cierran P-10 y P-15, P-16 pasa a propuesta y se suman P-17 y P-18. Se actualizan los documentos 01, 03 y 04. |
| 1.0 | 3/10/2026 | Consolidación inicial en cinco documentos: visión y roles, reglas generales, módulo Agenda y Turnos (incluye las cuatro definiciones aprobadas: Cancelado frente a Indefinido, reagendamiento con contador, ubicación de los montos y visibilidad al hacer clic), modelo de datos en borrador, decisiones, glosario y pendientes. Reemplaza a especificacion_saas_estudio_tatuajes.md y al resumen en Word. |
