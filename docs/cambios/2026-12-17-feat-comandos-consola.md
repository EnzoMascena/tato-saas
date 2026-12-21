# Los comandos de consola y la suspensión

17/12/2026 · rama `feat/comandos-consola` · PR: #37 · Decisiones: [D-76 y D-69](../05_Decisiones_Glosario_y_Pendientes.md), RN-BLG-18 y R-20

## Por qué

Las cuentas las crea y las administra el desarrollador por consola (D-76): antes solo existían las altas. Hacía falta corregir datos, poner una contraseña nueva cuando alguien se olvida la suya y suspender al que no paga el mantenimiento (D-69). Es el primer bloque de la ampliación de la versión 1 (D-71).

## Qué cambia y dónde

- **Dominio** (`Tato.Domain/Estudios`): `Usuario` cambia el email y el nombre, y se suspende y se reactiva. `Estudio` cambia el nombre, el plan y la zona horaria. Crear y editar usan las mismas validaciones.
- **Base:** la columna `Usuarios.Suspendido`, con la migración `SuspensionUsuarios` (`false` para los que ya existen).
- **Casos de uso** (`AdministracionPorConsola`): listar y editar estudios y usuarios, cambiar la contraseña, suspender y reactivar. El puerto `IRegistroEstudios` suma lo que necesitan y lo implementa `RegistroEstudios`, con EF Core e Identity:
  - La cuenta de Identity sigue al email del usuario. Todo se guarda en un único `SaveChanges`: si el email es de otro o no es válido, no cambia nada.
  - La contraseña nueva se pone en una transacción: si no sirve (por ejemplo, es corta), queda la anterior.
  - Suspender y cambiar la contraseña cambian el «security stamp» de la cuenta: Identity cierra las sesiones abiertas en hasta 30 minutos.
- **Login** (`SignInManagerTato`, `AutenticacionController`): la suspensión se controla después de la contraseña. Con una incorrecta, la respuesta es el 401 de siempre, así nadie averigua qué cuentas están suspendidas, y el bloqueo por intentos sigue andando. Con la correcta, responde 403 con el motivo, que el panel ya muestra. Las páginas del suspendido siguen visibles.
- **Comandos** (`ComandosEstudios`): `listar-estudios`, `editar-estudio`, `listar-usuarios`, `editar-usuario`, `cambiar-contrasenia`, `suspender-usuario` y `reactivar-usuario`. Al editar, Enter deja cada dato como está. Si un usuario pasa a tener el rol Tatuador, el comando pide el nombre artístico para crearle el perfil.

## Decisiones

- Usa D-76 (las cuentas por consola) y D-69 (la suspensión: no puede entrar y la página sigue visible). Cierra R-20 e implementa RN-BLG-18.
- La suspensión entró en el mismo bloque que los comandos, antes que el formato de texto: necesita sus propios comandos y es chica.
- Descartado: suspender con el bloqueo de Identity (`LockoutEnd`), porque se mezcla con el bloqueo por intentos fallidos y deja la suspensión fuera del dominio, que la va a necesitar si después se ocultan las páginas (D-69).

## Cómo probarlo

```bash
cd backend
dotnet ef database update --project src/Tato.Infrastructure --startup-project src/Tato.Api
dotnet test
dotnet run --project src/Tato.Api -- listar-usuarios
dotnet run --project src/Tato.Api -- suspender-usuario
```

Con la API y el panel levantados, iniciá sesión con el usuario suspendido: con la contraseña correcta aparece «Tu cuenta está suspendida», y con otra, el aviso de siempre. Con `reactivar-usuario` vuelve a entrar. En Docker, los mismos comandos van con `docker compose exec api dotnet Tato.Api.dll <comando>` (doc 08, 4).

## Riesgos y deuda

- Las sesiones abiertas de un suspendido duran hasta 30 minutos más, hasta la próxima validación de la cookie.
- Si a alguien se le saca el rol Tatuador, su perfil y su página quedan, y la sigue pudiendo gestionar. Se ordena con los tatuadores en varios estudios (D-75).
- Los errores de Identity (email repetido, contraseña corta) salen en inglés en la consola. Solo los ve el desarrollador.

## Fuera de alcance

- Ocultar las páginas de un suspendido: queda como opción de D-69.
- El registro abierto y «Olvidé mi contraseña»: después de la versión 1 (D-76).
