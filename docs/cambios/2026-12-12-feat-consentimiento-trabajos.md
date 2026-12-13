# El consentimiento, solo para los trabajos

12/12/2026 · rama `feat/consentimiento-trabajos` · PR: #31 · Decisión: [D-66](../05_Decisiones_Glosario_y_Pendientes.md), que modifica D-54

## Por qué

Una entrada del blog, como un aviso de dónde se va a estar tatuando, no muestra el trabajo de ningún cliente: pedir que el cliente dio su consentimiento no tenía sentido.

## Qué cambia y dónde

- **Dominio (`Publicacion.cs`):** `Publicar()` pide el consentimiento solo si es un trabajo. `Editar()` no deja que una entrada publicada sin consentimiento pase a ser un trabajo: quedaría un trabajo publicado sin él.
- **Panel (`AccionesPublicacion.tsx`):** la casilla del consentimiento aparece solo en los trabajos, y «Para publicar falta» ya no la nombra en el blog.
- **Docs:** D-66 en los docs 05 y 07, RN-BLG-03 reescrita, y el README y el doc 09 al día.

## Decisiones

- **D-66:** el consentimiento, solo para los trabajos. Modifica D-54.
- Se descartó dejar la casilla opcional en el blog: nadie la iba a usar, y el resguardo que da es registrar quién confirmó y cuándo.

## Cómo probarlo

- `cd backend && dotnet test` y `cd frontend && pnpm test`.
- En el panel: crear una entrada del blog, agregarle una foto y publicarla sin la casilla. Un trabajo la sigue pidiendo.

## Riesgos y deuda

- Una entrada del blog con la foto del tatuaje de un cliente («así quedó la sesión de ayer») se publica sin consentimiento. Es un riesgo aceptado: si pasa seguido, se revisa D-66.
- D-65 (borrar publicaciones) ya está tomada y se registra con su PR: por eso esta es D-66.
