# Las cuentas y sus espacios

21/12/2026 · rama `feat/cuentas-y-espacios` · PR: #43 · Decisión: [D-78](../05_Decisiones_Glosario_y_Pendientes.md), D-75, D-42 y R-17

## Por qué

Un tatuador puede trabajar en varios estudios (D-75), pero cada usuario tenía escrito un solo estudio, con sus roles. Es el primero de los cuatro PR que lo resuelven (doc 09, 10): separa la cuenta del lugar donde se usa. En pantalla no cambia nada.

## Qué cambia y dónde

- **El diseño completo (D-78)**, en los docs 04, 05, 07 y 09: cada tatuador va a tener su propio espacio, y una cuenta va a poder ser integrante de varios.
- **Dominio (`Estudios/Integrante.cs`):** un usuario en un estudio, con sus roles. Las reglas de qué roles se combinan (D-03) pasaron de `Usuario` a esta clase, sin cambios. `Usuario` queda con el email, el nombre y la suspensión.
- **Base:** la migración `Integrantes` crea la tabla y copia el estudio y los roles de cada usuario. `UsuariosSinEstudioNiRoles` borra después las columnas viejas.
- **Aislamiento (`TatoDbContext`):** `Usuario` ya no tiene `EstudioId`, así que lleva su propio filtro por estudio: con la sesión de uno, se ven solo sus integrantes.
- **Sesión (`FabricaClaimsCuenta`) y comandos (`RegistroEstudios`, `AltaUsuario`, `AdministracionPorConsola`):** toman el estudio y los roles de `Integrantes`. Los comandos se usan igual que antes.

## Decisiones

- D-78: el espacio propio de cada tatuador, la invitación, irse de un estudio y el crédito opcional. Se descartó sacar la cuenta y la página del tatuador del aislamiento por estudio: obligaba a revisar una por una las consultas.
- Dos migraciones y no una: primero se copian los datos y después se borran las columnas.

## Cómo probarlo

- `dotnet test`, desde `backend/`. Los tests que importan: `IntegranteTests` (los roles), `AislamientoEntreEstudiosTests` (no se ve ni se guarda nada de otro estudio) y `AdministracionPorConsolaTests` (la sesión toma los roles nuevos, y un alta que falla no deja nada).
- Las dos migraciones se probaron, de ida y de vuelta, sobre una copia de la base del compose: quedaron los mismos usuarios, con el mismo estudio y los mismos roles.
- A mano: `deploy/tato.sh actualizar`, entrar al panel con una cuenta que ya existía y ver sus publicaciones. Después, `deploy/tato.sh admin listar-usuarios`: cada uno, con su estudio y sus roles.

## Riesgos y deuda

- Mientras corre `actualizar`, entre las migraciones y el reinicio, la API vieja no puede iniciar sesiones: busca columnas que ya no están. Las que están abiertas siguen.
- `SaveChanges` controla que no se guarden datos de otro estudio en lo que tiene `EstudioId`, y `Usuario` ya no lo tiene. Hoy los usuarios se cambian solo por consola; si el panel llega a editarlos, hay que sumar ese control.

## Fuera de alcance

- Estar en dos espacios a la vez: llega con el espacio propio del tatuador y el selector del panel (segundo PR), y con las invitaciones (tercero). El crédito en los trabajos va en el cuarto (doc 09, 10).
