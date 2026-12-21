# Los atajos de deploy/tato.sh

20/12/2026 · rama `chore/atajos` · PR: #38 · Usa [D-61, D-64 y D-76](../05_Decisiones_Glosario_y_Pendientes.md)

## Por qué

Los comandos del compose de la PC son largos y se repiten todos los días: levantar, sacar los links de los túneles, actualizar después de un merge y, desde D-76, administrar las cuentas por consola. Sacar los links era lo más incómodo: los registros guardan también los de arranques anteriores, que ya no andan.

## Qué cambia y dónde

- `deploy/tato.sh`: un script de Git Bash que corre desde cualquier carpeta. Sin nada, muestra la lista de atajos, que se arma sola con el comentario `##` de cada uno.
  - `up`, `stop` (con los túneles), `estado` y `logs [servicio]`.
  - `tuneles`, `tuneles-off` y `links`. Los links salen solo del último arranque de cada túnel, y al prenderlos espera hasta 30 segundos a que aparezcan.
  - `actualizar`: backup, imágenes nuevas, migraciones y reinicio, los pasos del doc 08 (8) después del `git pull`. `backup` hace uno completo.
  - `admin <comando>`: cualquier comando de consola de la API.
- El doc 08 (4, 5 y 8) y el README lo mencionan.

## Decisiones

- No hay un atajo para borrar los volúmenes: `docker compose down -v` borra la base, las fotos y las claves.
- Descartado: un Makefile, porque Git Bash no trae `make` y habría que instalarlo en cada PC.

## Cómo probarlo

```bash
deploy/tato.sh
deploy/tato.sh estado
deploy/tato.sh tuneles
deploy/tato.sh links
deploy/tato.sh tuneles-off
```

## Riesgos y deuda

- `admin` pasa el comando tal cual, sin validarlo. Si el nombre está mal, la API no lo reconoce como comando e intenta arrancar el servidor otra vez adentro del contenedor (`Program.cs`): cortalo con Ctrl+C y revisá el nombre en el README.
- En la ventana de Git Bash (mintty), los comandos que piden datos necesitan `winpty sh deploy/tato.sh admin <comando>`. En la terminal de VS Code no hace falta.
