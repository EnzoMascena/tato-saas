# Eliminar una publicación

12/12/2026 · rama `feat/borrar-publicacion` · PR: #32 · Decisión: [D-65](../05_Decisiones_Glosario_y_Pendientes.md)

## Por qué

No había forma de borrar una publicación: solo de ocultarla. Si un cliente retira su permiso, sus fotos seguían guardadas. También hacía falta para borrar pruebas y errores de carga.

## Qué cambia y dónde

- **Application (`EliminarPublicacion.cs`):** borra la publicación con sus fotos y sus archivos, en cualquier estado. Pide los permisos de publicar u ocultar (D-51) y la versión que tenía el panel. Primero la base y después los archivos: si falla la base, no se pierde nada; si fallan los archivos, quedan archivos que nadie muestra.
- **Infrastructure (`RepositorioPublicaciones.EliminarAsync`):** el DELETE compara la versión, como un guardado: si alguien la cambió, 409 y no borra nada. Las fotos se borran con la publicación.
- **API:** `POST /api/publicaciones/{id}/eliminar`, con la versión en el cuerpo, como quitar una foto. Responde `204`. El cliente se regeneró.
- **Panel (`AccionesPublicacion.tsx`, `EditarPublicacion.tsx`):** **Eliminar la publicación**, con confirmación, para quien puede publicar u ocultar. Después vuelve a la lista, sin preguntar por los cambios sin guardar.
- **Docs:** D-65 en los docs 05 y 07, la excepción a «sin borrados operativos» en el README, el doc 04 y RN-BLG-06, la tabla de la API y las capturas del panel.

## Decisiones

- **D-65:** eliminar una publicación, con sus fotos y sus archivos. Es la excepción a «sin borrados operativos» para el portfolio.
- Se descartó un estado «Eliminada» que la escondiera del panel: las fotos seguirían guardadas, que es justo lo que había que evitar.

## Cómo probarlo

- `cd backend && dotnet test` y `cd frontend && pnpm test`.
- En el panel: abrir una publicación, **Eliminar la publicación**, **Cancelar** (no pasa nada), y después **Sí, eliminar**: vuelve a la lista y ya no está, ni en el sitio.

## Riesgos y deuda

- No se puede deshacer. La confirmación avisa, y para sacarla sin perderla está Ocultar.
- Si falla el borrado de los archivos, quedan archivos huérfanos que nadie muestra. No hay una limpieza periódica.
