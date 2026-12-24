# Las invitaciones a un estudio

22/12/2026 · rama `feat/invitaciones` · PR: #46 · Decisión: [D-81](../05_Decisiones_Glosario_y_Pendientes.md), D-78, D-79, RN-BLG-16 y R-17

## Por qué

Un tatuador ya tenía su propia cuenta, pero no podía sumarse a un estudio. Es el tercero de los cuatro PR de los tatuadores en varios estudios (doc 09, 10): el estudio invita con un link, el tatuador lo acepta desde su cuenta, y cualquiera de los dos corta la relación.

## Qué cambia y dónde

- **Sesión (`FabricaClaimsCuenta`, `RegistroEstudios`):** toma siempre el espacio propio, el único donde la cuenta no es Tatuador. Antes buscaba «el único» integrante del usuario, y con dos fallaba.
- **Dominio:** `Invitacion` sirve una vez, vence a los 7 días, y el espacio de un tatuador no invita. `Integrante` suma `SeSumoEn` y `SeFueEn`: irse no borra, y volver reactiva la misma fila.
- **Base:** la migración `Invitaciones`, con la tabla (huella del código única) y las dos fechas del integrante. Los integrantes que ya existían quedan con la fecha de la migración.
- **API del Dueño** (`TatuadoresDelEstudio`, `/api/tatuadores`): invitar, listar y sacar, todo dentro del estudio de la sesión.
- **API del tatuador** (`EstudiosDelTatuador`, `/api/invitaciones` y `/api/estudios`): ver y aceptar la invitación, ver sus estudios e irse. Lo que guarda en un estudio pasa por `EstudioAjeno`, un contexto propio con ese estudio en lugar del de la sesión.
- **Panel:** «Tatuadores» para el Dueño de un estudio, y «Estudios» y la pantalla `/invitacion/:codigo` para el tatuador. Después de iniciar sesión vuelve a la pantalla pedida, así el link sirve aunque no haya sesión. Las fechas pasan a `lib/fechas.ts`.

## Decisiones

- Suma [D-81](../05_Decisiones_Glosario_y_Pendientes.md): el código al azar con su huella, el contexto limitado a un estudio, la sesión en el espacio propio y dónde van las pantallas. Detalla D-78.
- Descartados: apagar el control de `SaveChanges` al guardar desde la cuenta del tatuador, y poner las pantallas adentro de «Mi página».

## Cómo probarlo

- `dotnet test` en `backend/` y `pnpm test` en `frontend/`. Los que importan:
  - `TatuadoresDelEstudioTests`: lo del Dueño.
  - `EstudiosDelTatuadorTests`: lo del tatuador, incluido que desde el contexto de un estudio no se guarda nada de otro y que el mismo link no sirve dos veces.
  - `AdministracionPorConsolaTests`: la sesión de un tatuador que está en un estudio.
- La migración se probó, de ida y de vuelta, sobre una copia de la base del compose.
- A mano, con el compose (`deploy/tato.sh actualizar`):
  1. Con la cuenta de un estudio, en «Tatuadores», tocar «Invitar a un tatuador» y copiar el link.
  2. Abrirlo con la cuenta de un tatuador y tocar «Sumarme». El estudio lo ve en «Tatuadores», y el tatuador ve el estudio en «Estudios».
  3. Probar «Irme» y «Sacar del estudio».
  4. Abrir el mismo link otra vez: avisa que ya se usó.

  El link se arma con la dirección del panel, así que también anda desde el túnel.

## Riesgos y deuda

- Un link perdido sirve hasta que venza o se use, porque no hay cómo anularlo.
- «Tatuadores» muestra el nombre de la cuenta del tatuador, no el de su página: el módulo Estudios no lee las páginas. Las tarjetas del sitio, en el cuarto PR, van a usar la página.
- Los integrantes de antes de la migración llevan como fecha en que se sumaron la de la migración.
- El estudio no recibe un aviso cuando el tatuador acepta, porque no hay mails.

## Fuera de alcance

- El crédito en los trabajos y las tarjetas de «Sobre» con los links entre las páginas: el cuarto PR (doc 09, 10).
- Anular invitaciones pendientes, y que «Ver» avise si el tatuador ya es parte del estudio: quedan anotados acá, para después.
