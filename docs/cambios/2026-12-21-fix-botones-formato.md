# Los botones de negrita y cursiva

21/12/2026 · rama `fix/botones-formato` · PR: #41 · Usa [D-72 y D-73](../05_Decisiones_Glosario_y_Pendientes.md), RN-BLG-17

## Por qué

Los botones ponían las marcas justo donde empezaba y terminaba lo elegido. Si eso caía en la mitad de una palabra o cruzaba de renglón, la marca no contaba (RN-BLG-17) y en el sitio se veían los asteriscos. Además, tocar dos veces **Negrita** no la sacaba, y sin elegir nada quedaban marcas vacías.

## Qué cambia y dónde

- **La regla, en un paquete** (`frontend/packages/formato`): la usan el sitio, para mostrar el formato, y el panel, para poner las marcas. No cambió, y sigue siendo la misma que `FormatoTexto.cs`.
- **Panel** (`lib/formato.ts`): `marcar` lee qué letras tienen cada estilo, cambia las elegidas y vuelve a escribir las marcas solo donde cuentan.
  - Completa la palabra a medio elegir y marca cada renglón por separado.
  - Si todo lo elegido ya está marcado, saca la marca. Si solo una parte lo está, junta todo en una.
  - Sin texto elegido, marca la palabra del cursor. Si no hay ninguna, pone las dos marcas para escribir en el medio.
- **Marcas vacías** (`components/BotonesFormato.tsx`): si no se escribió nada adentro, se van al salir del campo, al guardar o al elegir otro texto y volver a tocar el botón.
- **Sitio** (`Mapa.tsx`): el botón **Abrir en Google Maps** se veía sin borde (D-73).

## Decisiones

- La regla del sitio no se aflojó para aceptar marcas en la mitad de una palabra: rompería usuarios como `@juan_perez_tattoo`.
- Se descartó borrar al guardar todos los `**` y `__` del texto: hay quien los escribe a propósito, como en `** PROMO **`. Solo se sacan los que puso el botón.

## Cómo probarlo

`pnpm test` en `frontend/`. En el panel, elegí desde la mitad de una palabra y tocá **Negrita**: se marca la palabra entera. Tocala de nuevo y se saca.

## Riesgos y deuda

- Los textos que ya se guardaron con marcas sueltas no se corrigen solos: hay que borrarlas a mano.
- Si el texto ya tiene un asterisco o un guion bajo suelto pegado a lo elegido, y la marca nueva lo haría contar, el botón no hace nada.
