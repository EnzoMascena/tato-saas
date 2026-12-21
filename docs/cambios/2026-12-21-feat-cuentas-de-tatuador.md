# La cuenta y la página propias de cada tatuador

21/12/2026 · rama `feat/cuentas-de-tatuador` · PR: #44 · Decisión: [D-79](../05_Decisiones_Glosario_y_Pendientes.md), D-78, D-49, R-15 y R-17

## Por qué

Un tatuador era un perfil adentro de un estudio, y desde la misma cuenta se manejaban su página y la del estudio. Pero un estudio y un tatuador son cuentas distintas (D-79): cada una entra a su única página. Es el segundo de los cuatro PR de los tatuadores en varios estudios (doc 09, 10).

## Qué cambia y dónde

- **Alta (`AltaTatuador` y el comando `alta-tatuador`):** crea la cuenta junto con su espacio, que es un `Estudio` de tipo `Tatuador`. `alta-usuario` y `editar-usuario` quedan para las cuentas de un estudio.
- **Una página por espacio (`PaginaPublica`, `Publicacion`):** ya no tienen `TatuadorId`. Las publicaciones de una página son las de su espacio, y `EsDelEstudio` dice de quién es la página.
- **Permisos (`PermisosPaginas`, `PermisosPublicaciones`):** dependen solo del rol. Un tatuador es el Dueño de su espacio, y el rol Tatuador no se combina con otro (`Integrante`).
- **API:** `yo` devuelve `esTatuador` en lugar de `tatuadorId`. Crear una página y listar publicaciones ya no piden de qué página son.
- **Panel:** se va el botón «Mi página / Estudio» de las tres pantallas.
- **Base:** `TipoDeEspacio`, `UnaPaginaPorEspacio` y `SinPerfilDeTatuador`, que elimina la tabla `Tatuadores`.

## Decisiones

- D-79: una cuenta es de un estudio o de un tatuador. Se descartó una cuenta con las dos cosas y un selector.
- El perfil de tatuador se elimina, y su nombre, su bio y su Instagram son los de la página (R-15).
- Cada página guarda si es de un estudio, aunque el espacio ya lo diga, porque un módulo no usa las clases del otro.

## Cómo probarlo

- `dotnet test`, desde `backend/`, y `pnpm test`, desde `frontend/`. Los que importan: `PanelPermisosPorPaginaTests` (quién puede qué, y que un estudio y un tatuador no se ven entre sí) y `AdministracionPorConsolaTests` (las altas).
- Las migraciones se probaron, de ida y de vuelta, sobre una copia de la base del compose, y conservan todo.
- A mano: `deploy/tato.sh actualizar` y `deploy/tato.sh admin alta-tatuador`. Con esa cuenta, crear la página, publicar un trabajo y verlo en el sitio. Con la del estudio, comprobar que nada de eso aparece.

## Riesgos y deuda

- Mientras corre `actualizar`, entre las migraciones y el reinicio, el sitio y el panel fallan unos segundos: la API vieja busca columnas que ya no están.
- `UnaPaginaPorEspacio` se frena, antes de borrar nada, si la base tiene perfiles de tatuador: sin `TatuadorId`, lo suyo quedaría en la página del estudio. Hay que pasar antes cada uno a su propia cuenta.
- El dueño que también tatúa necesita dos emails. Si paga las dos cuentas, se define con los precios (P-31).
- El borrador del MVP asigna los turnos y los tatuajes al perfil que se eliminó (R-21).

## Fuera de alcance

- Sumar un tatuador a un estudio con una invitación (tercer PR), y el crédito en los trabajos con los links entre las páginas (cuarto). Hasta entonces, el «Sobre» no muestra tatuadores ni estudios.
- El botón «Ver página» del panel, que no suma visitas propias: va en un PR aparte.
