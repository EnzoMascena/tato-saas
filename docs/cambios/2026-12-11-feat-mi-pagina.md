# «Mi página» en el panel

11/12/2026 · rama `feat/mi-pagina` · PR: #25 · Usa [D-51, D-59 y D-61](../05_Decisiones_Glosario_y_Pendientes.md), RN-BLG-07 y R-16

## Por qué

Es el bloque 5. La API de las páginas públicas ya estaba, pero el panel tenía un marcador de lugar. Con esto, cada artista y el estudio pueden cargar su página desde el celular: es lo último que le faltaba al panel para la versión 1.

## Qué cambia y dónde

Todo en `frontend/apps/panel/src/features/paginas/`:
- **`MiPagina.tsx`:** las páginas que gestiona cada uno según la sesión (D-51). Un artista ve la suya, un Dueño también la del estudio (elige con `?de=estudio`), y un Administrativo lo ve dicho, sin que se pida nada a la API. Si la página falta, se crea con el nombre, que define la dirección (RN-BLG-07). Nace oculta.
- **`EdicionPagina.tsx`:**
  - los datos, con `PUT` y `version`, mandando también lo que la pantalla no muestra;
  - el aviso del 409 con **Recargar**;
  - el aviso al salir sin guardar;
  - **Mostrar en el sitio** y **Ocultar**.

  Un solo cambio a la vez, cada uno con la versión que dejó el anterior.
- **`FotosPagina.tsx`:** la foto o logo y la foto de «Sobre mí» o «Sobre nosotros» (R-16). Se achican en el navegador (D-59). Subir otra la reemplaza, y quitar pide confirmar.
- **`DireccionPagina.tsx`:** muestra el link y lo cambia solo a propósito, avisando que los links compartidos dejan de andar. La base sale de `VITE_URL_SITIO`; sin ella (D-61), se muestra solo la ruta.
- **`FormularioPagina.tsx` y `datosPagina.ts`:** los límites del dominio (nombre, bio con contador, «Sobre» con contador, ubicación y horarios). Instagram, WhatsApp y el formato de la dirección los valida la API, y se muestra su mensaje. El «Sobre» se llama «Sobre mí» en la página de un artista y «Sobre nosotros» en la del estudio (doc 07, 7.2).
- El aviso de error, el aviso de salida, `useAvisos` y `Opciones` pasaron de `features/publicaciones` a `src/components`, porque ahora los usan las dos pantallas. El aviso del 409 dice qué se estaba editando.
- **`main.tsx`:** Zod sin JIT. Zod prueba si puede usar `new Function`; la CSP de Caddy se lo bloquea y el navegador anotaba esa prueba como un error en la consola.
- **Doc 08, sección 3:** la primera vez, Windows tiene que confiar en la autoridad de Caddy. Entrar igual desde el aviso servía hasta que Caddy renovaba el certificado, cada 12 horas: desde ahí, el panel no llegaba a la API y no guardaba (`ERR_CERT_AUTHORITY_INVALID`).
- **`backend/tests/.../Api/PaginasApiTests.cs`:** la ruta de las fotos de una página acepta el lugar como lo manda el cliente generado (`Encabezado`) y como lo escribe el README (`sobre`).

## Cómo probarlo

- `cd frontend && pnpm test`: los tests de `features/paginas` cubren elegir y crear, editar, el 409, mostrar y ocultar, las fotos y la dirección.
- `cd backend && dotnet test`, con Docker.
- A mano: `pnpm dev:panel` con la API levantada, o el compose de `deploy/` (doc 08, con la autoridad de Caddy instalada), y en el modo celular de las herramientas de desarrollo:
  1. Con un artista, crear la página, cambiar la bio, subir la foto o logo y mostrarla.
  2. Con un Dueño que también es artista, elegir «Estudio» y cargar la ubicación y los horarios.
  3. Cambiar la dirección y ver el aviso.
  4. Para el 409: abrir la misma página en dos pestañas y guardar en las dos.

## Riesgos y deuda

- La dirección nueva a medio escribir no cuenta para el aviso de salir sin guardar: si se sale, se pierde sin preguntar.
- Los errores se muestran arriba del formulario. En el celular, un error de una foto o de la dirección puede quedar fuera de la vista.

## Fuera de alcance

- El sitio público, que va a mostrar estas páginas: es el próximo bloque.
