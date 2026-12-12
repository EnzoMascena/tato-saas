# Capturas del panel

El panel no tiene wireframe: se armó directo sobre el doc 07, sección 8. Estas capturas muestran cómo quedó, sin diseño visual, y son el punto de partida para el diseño de alta fidelidad.

Se sacaron el 12/12/2026 de la rama `feat/panel-escritorio`, con la API simulada y datos de ejemplo. Las fotos son grises de relleno.

| Pantalla | Celular (390 px) | Escritorio (1440 px) | Doc 07 |
| --- | --- | --- | --- |
| Inicio de sesión | [captura](celular/ingresar.png) | [captura](escritorio/ingresar.png) | 8 |
| Mis publicaciones | [captura](celular/publicaciones.png) | [captura](escritorio/publicaciones.png) | 8 |
| Editar una publicación | [captura](celular/publicacion.png) | [captura](escritorio/publicacion.png) | 8 |
| Mi página | [captura](celular/mi-pagina.png) | [captura](escritorio/mi-pagina.png) | 8 |

## Qué cambia entre el celular y el escritorio

- **La barra de arriba** queda fija al bajar, con la foto y el nombre de quien entró, y **Cerrar sesión**.
- **Las secciones** (Publicaciones y Mi página): en el celular, abajo, al alcance del pulgar; en el escritorio, en la barra de arriba.
- **El contenido** va en una columna centrada de hasta 960 px. Los formularios, más angostos.
- **Mis publicaciones:** grilla de tarjetas, de dos columnas en el celular y de cuatro en el escritorio. En el celular, los filtros ocupan todo el ancho.

## Para la alta fidelidad

- Los íconos de las fijadas, uno para los trabajos y otro para el blog (próximo PR).
- Borrar una publicación (D-65) y el consentimiento solo en los trabajos (D-66) cambian la pantalla de edición: las capturas se actualizan con esos PR.
