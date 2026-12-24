# Wireframe del sitio público

Borrador para revisar con los dos artistas del estudio piloto. Muestra qué hay en cada pantalla y qué hace cada botón, en grises y sin diseño visual (doc 07, sección 7). El diseño visual viene después, con un tema común para las tres páginas (doc 07, sección 11).

Hay dos versiones de las mismas 8 pantallas, cada una en su carpeta:

| Carpeta | Versión | Ancho |
| --- | --- | --- |
| [`celular/`](celular/) | Celular. Es la principal: casi todas las visitas llegan desde el link de la bio de Instagram (doc 07, sección 7). | 390 px |
| [`escritorio/`](escritorio/) | Escritorio, para la computadora. La misma estructura, en una columna centrada. | Se acomoda al ancho de la ventana; las capturas son a 1440 px |

En las dos carpetas, los `.html` son las pantallas y `capturas/` tiene una imagen de cada una. Los archivos se llaman igual en las dos: la carpeta dice si son del celular o del escritorio.

El original es privado: esta carpeta es una copia exportada del canvas, el celular el 17/11/2026 y el escritorio el 12/12/2026.

**Cómo verlo:** para el celular, abrí `celular/artista-trabajos.html` en el navegador, en el modo celular de las herramientas de desarrollo, y navegá desde ahí. Para el escritorio, abrí `escritorio/artista-trabajos.html` con la ventana entera.

**El HTML es solo de referencia.** El sitio de verdad se arma con React, Tailwind CSS y shadcn/ui (doc 06), no copiando este HTML ni sus estilos en línea.

## Pantallas

| Pantalla | Celular | Escritorio | Doc 07 |
| --- | --- | --- | --- |
| Artista · Trabajos | [HTML](celular/artista-trabajos.html) · [captura](celular/capturas/artista-trabajos.png) | [HTML](escritorio/artista-trabajos.html) · [captura](escritorio/capturas/artista-trabajos.png) | 7.1 y 7.2 |
| Artista · Blog | [HTML](celular/artista-blog.html) · [captura](celular/capturas/artista-blog.png) | [HTML](escritorio/artista-blog.html) · [captura](escritorio/capturas/artista-blog.png) | 7.2 |
| Artista · Sobre mí | [HTML](celular/artista-sobre.html) · [captura](celular/capturas/artista-sobre.png) | [HTML](escritorio/artista-sobre.html) · [captura](escritorio/capturas/artista-sobre.png) | 7.4 |
| Detalle de un trabajo | [HTML](celular/detalle-trabajo.html) · [captura](celular/capturas/detalle-trabajo.png) | [HTML](escritorio/detalle-trabajo.html) · [captura](escritorio/capturas/detalle-trabajo.png) | 7.3 |
| Entrada del blog | [HTML](celular/entrada-blog.html) · [captura](celular/capturas/entrada-blog.png) | [HTML](escritorio/entrada-blog.html) · [captura](escritorio/capturas/entrada-blog.png) | 7.3 |
| Estudio · Trabajos | [HTML](celular/estudio-trabajos.html) · [captura](celular/capturas/estudio-trabajos.png) | [HTML](escritorio/estudio-trabajos.html) · [captura](escritorio/capturas/estudio-trabajos.png) | 7.1 y 7.2 |
| Estudio · Blog | [HTML](celular/estudio-blog.html) · [captura](celular/capturas/estudio-blog.png) | [HTML](escritorio/estudio-blog.html) · [captura](escritorio/capturas/estudio-blog.png) | 7.2 |
| Estudio · Sobre nosotros | [HTML](celular/estudio-sobre.html) · [captura](celular/capturas/estudio-sobre.png) | [HTML](escritorio/estudio-sobre.html) · [captura](escritorio/capturas/estudio-sobre.png) | 7.4 |

## Navegación

Es la misma en las dos versiones:

- **Pestañas:** Trabajos, Blog y «Sobre mí» (o «Sobre nosotros», en la del estudio), dentro de la misma página.
- **Grilla:** cada foto abre el detalle de ese trabajo. En la pestaña Blog, cada entrada abre la entrada completa.
- **Ver más:** carga más publicaciones en la misma lista.
- **Detalle:** Volver lleva a donde estaba la persona; Compartir comparte el link de la publicación.
- **Encabezado:** Instagram y WhatsApp abren los links de la página (D-53).
- **«Sobre»:** en la de un artista, la tarjeta del estudio lleva a la página del estudio. En la del estudio, la tarjeta de cada artista lleva a su página.

En este prototipo, Volver siempre lleva a la página de Ink Mortal, y la tarjeta de Emma abre esa misma página de ejemplo. En el sitio, cada uno va a donde corresponde.

## Qué cambia en el escritorio

- El contenido va en una columna centrada de hasta 960 px.
- En el encabezado, la foto es más grande, y el nombre, la bio y los botones van a su costado.
- El detalle y «Sobre» van en dos columnas: la foto a la izquierda y el texto a la derecha.
- En el detalle, las fotos se pasan con flechas, porque en la computadora no se desliza. Volver queda arriba y Compartir, debajo del texto.

## Para confirmar con los artistas

Estas decisiones son del wireframe, no del doc 07:

- La grilla tiene tres columnas con celdas verticales (4:5), para que las fotos no se recorten.
- Las publicaciones fijadas van primero (RN-BLG-13) y llevan un alfiler.
- En el celular, Volver y Compartir van en una barra arriba del detalle.
- En el escritorio, la columna centrada y el detalle y «Sobre» en dos columnas.
- Los textos entre corchetes son de ejemplo. Los nombres y los Instagram de Ink Mortal y de Alkimya son los reales; el de Emma falta.

## Fuera de este wireframe

- La portada de la plataforma, en la raíz del dominio (doc 07, sección 4).
- La página de error, cuando una página o una publicación no existe o no se ve. En el sitio dice «Esta página no existe», sin más.

## Diferencias con el sitio implementado

El sitio (`frontend/apps/sitio`) sigue este wireframe, con tres diferencias:

- En «Sobre nosotros», la tarjeta de cada artista muestra su foto y su nombre, como dice el doc 07 (7.4), sin el Instagram que dibuja el wireframe. La del estudio, en «Sobre mí», es igual, con el título «Trabaja en».
- El detalle de un trabajo de un estudio suma «Hecho por», con las tarjetas de quienes lo hicieron (doc 07, 7.3).
- Mientras carga o si falla la conexión, muestra «Cargando…» o un aviso con **Reintentar**.

Las capturas del panel, que no tiene wireframe, están en [`../panel/`](../panel/README.md).
