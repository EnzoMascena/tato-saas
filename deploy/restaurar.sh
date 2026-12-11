#!/bin/sh
# Restaura la base desde un backup completo y todos los del registro que le siguen (D-64, doc 08):
#   docker compose stop api
#   ./restaurar.sh Tato-20261211-040000-completo.bak
#   docker compose start api
# Pisa la base actual. Los archivos tienen que estar en el volumen de SQL Server (/var/opt/mssql/backup).
set -eu
cd "$(dirname "$0")"

# En Windows (Git Bash o MSYS2), que no convierta /var/opt/... en rutas de Windows al llamar a docker.
export MSYS_NO_PATHCONV=1 MSYS2_ARG_CONV_EXCL='*'

completo=${1:?Uso: restaurar.sh <backup completo .bak>}
carpeta=/var/opt/mssql/backup

docker compose run --rm -T sqlcmd -Q "RESTORE DATABASE Tato FROM DISK = '$carpeta/$completo' WITH REPLACE, NORECOVERY"

# Los nombres empiezan con la fecha: ordenados por nombre, quedan en el orden en que se hicieron.
for registro in $(docker compose exec -T sql ls "$carpeta" | grep -- '-registro\.trn$' | sort | awk -v desde="$completo" '$0 > desde'); do
  echo "Registro: $registro"
  docker compose run --rm -T sqlcmd -Q "RESTORE LOG Tato FROM DISK = '$carpeta/$registro' WITH NORECOVERY"
done

docker compose run --rm -T sqlcmd -Q "RESTORE DATABASE Tato WITH RECOVERY"

# En un servidor nuevo, el login tato tiene otro identificador: se vuelve a asociar con el usuario de la base.
docker compose run --rm -T sqlcmd -d Tato -Q "ALTER USER tato WITH LOGIN = tato"
