#!/bin/sh
# Backups (D-64). Mientras todo corre en la PC (D-61), los programa el Programador de tareas de Windows (doc 08):
#   backup.sh completo    una vez por día
#   backup.sh registro    cada hora
# Hace el backup en el volumen de SQL Server, copia los backups, las fotos y las claves a CARPETA_COPIA (otro
# disco), y borra del volumen los backups de más de 7 días. En CARPETA_COPIA no se borra nada.
set -eu
cd "$(dirname "$0")"

# En Windows (Git Bash o MSYS2), que no convierta /sql/... en rutas de Windows al llamar a docker.
export MSYS_NO_PATHCONV=1 MSYS2_ARG_CONV_EXCL='*'

tipo=${1:-}
fecha=$(date -u +%Y%m%d-%H%M%S)
carpeta=/var/opt/mssql/backup

case "$tipo" in
  completo)
    sentencia="BACKUP DATABASE Tato TO DISK = '$carpeta/Tato-$fecha-completo.bak' WITH CHECKSUM"
    # Una vez por día se compara todo con la copia.
    filtro="" ;;
  registro)
    sentencia="BACKUP LOG Tato TO DISK = '$carpeta/Tato-$fecha-registro.trn' WITH CHECKSUM"
    # Cada hora, solo lo nuevo y sin recorrer la copia entera.
    filtro="--max-age 2h --no-traverse" ;;
  *)
    echo "Uso: backup.sh completo | registro" >&2
    exit 2 ;;
esac

docker compose exec -T sql mkdir -p "$carpeta"
docker compose run --rm -T sqlcmd -Q "$sentencia"

# copy y no sync: lo que se borre en el volumen nunca se borra en la copia.
for origen in sql/backup fotos claves; do
  # shellcheck disable=SC2086 # filtro son varias opciones a propósito.
  docker compose run --rm -T rclone copy $filtro "/$origen" "/copia/${origen%%/*}"
done

docker compose exec -T sql find "$carpeta" -type f -mtime +7 -delete
