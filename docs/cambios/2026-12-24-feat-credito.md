# El crédito en los trabajos y los links entre las páginas

24/12/2026 · rama `feat/credito` · PR: — · Decisión: [D-82](../05_Decisiones_Glosario_y_Pendientes.md), D-75, D-78, RN-BLG-15 y R-17

## Por qué

Un tatuador ya se podía sumar a un estudio, pero en el sitio no se notaba. Es el último de los cuatro PR de los tatuadores en varios estudios (doc 09, 10): el estudio dice quién hizo cada trabajo, y las páginas se enlazan entre sí.

## Qué cambia y dónde

- **Dominio y base:** `Credito`, adentro de `Publicacion`, como sus fotos. Una entrada del blog no lleva. La migración `Creditos` solo suma una tabla.
- **API del panel** (`/api/publicaciones`): `tatuadores` al crear y al editar, solo entre los que están hoy en el estudio. El que ya tenía el crédito lo conserva aunque se haya ido. La lista de `/api/tatuadores` la ve también el Administrativo.
- **API del sitio** (`ConsultasDelSitio`): `tatuadores` en el detalle, y `artistas` y `estudios` en la página. `estudio`, que siempre venía vacío, pasa a ser una lista. Portfolio le pregunta a Estudios quién está con quién por `IVinculosEntreEspacios`, que devuelve solo Ids.
- **Panel:** «¿Quién lo hizo?», con una casilla por tatuador (`QuienLoHizo.tsx`).
- **Sitio:** «Hecho por» en el detalle, y «Artistas» y «Trabaja en» en «Sobre», con la misma tarjeta (`Tarjetas.tsx`).

## Decisiones

- Suma [D-82](../05_Decisiones_Glosario_y_Pendientes.md): en el sitio se ven solo los tatuadores con la página visible, y el Administrativo ve la lista.
- Descartado: mostrar el nombre de la cuenta, sin link, cuando la página está oculta.

## Cómo probarlo

- `dotnet test` en `backend/` y `pnpm test` en `frontend/`. Los que importan: `PublicacionCreditosTests`, `PanelCreditosTests`, `CreditosDelSitioTests` y `QuienLoHizo.test.tsx`.
- La migración se probó, de ida y de vuelta, sobre una copia de la base del compose.
- A mano, con el compose (`deploy/tato.sh actualizar`) y un tatuador ya sumado al estudio, con su página visible:
  1. Con la cuenta del estudio, crear un trabajo, marcar al tatuador en «¿Quién lo hizo?» y publicarlo.
  2. En el sitio, abrir el trabajo: «Hecho por» lleva a la página del tatuador. Su «Sobre mí» dice «Trabaja en», y el «Sobre nosotros» del estudio lo muestra en «Artistas».
  3. Ocultar la página del tatuador: desaparece de los dos lugares. Mostrarla otra vez: vuelve.
  4. Sacarlo del estudio: se van las tarjetas, y el trabajo conserva el crédito.

## Riesgos y deuda

- En el panel se elige por el nombre de la cuenta, y en el sitio sale el de la página, que puede ser otro.
- El panel no avisa cuáles de los tatuadores tienen la página oculta: hay un texto general abajo de las casillas.
- Un tatuador no puede sacarse solo de un crédito: se lo pide al estudio.
- El navegador guarda los datos un minuto (D-57). En el minuto siguiente a actualizar, quien tenía abierto el sitio puede ver un error en «Sobre» o en un trabajo; se va al recargar pasado ese minuto.

## Fuera de alcance

- Un botón para copiar un trabajo a la página del tatuador (D-78), el Instagram en las tarjetas y el nombre del tatuador en la vista previa de WhatsApp. Quedan anotados acá, para después.
