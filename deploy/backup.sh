#!/bin/sh
# Backups (D-64). Los corre el cron del servidor (doc 08), en UTC:
#   0 4 * * *   /opt/tato/deploy/backup.sh completo    todos los días, a la 1 de Argentina
#   15 * * * *  /opt/tato/deploy/backup.sh registro    cada hora
# Hace el backup en el volumen de SQL Server, copia los backups, las fotos y las claves al bucket, y borra del
# servidor los backups de más de 7 días. La retención de 30 días en el bucket es una regla del bucket.
set -eu
cd "$(dirname "$0")"

tipo=${1:-}
fecha=$(date -u +%Y%m%d-%H%M%S)
carpeta=/var/opt/mssql/backup

case "$tipo" in
  completo)
    sentencia="BACKUP DATABASE Tato TO DISK = '$carpeta/Tato-$fecha-completo.bak' WITH CHECKSUM"
    # Una vez por día se compara todo con el bucket.
    filtro="" ;;
  registro)
    sentencia="BACKUP LOG Tato TO DISK = '$carpeta/Tato-$fecha-registro.trn' WITH CHECKSUM"
    # Cada hora, solo lo nuevo y sin listar el bucket entero.
    filtro="--max-age 2h --no-traverse" ;;
  *)
    echo "Uso: backup.sh completo | registro" >&2
    exit 2 ;;
esac

docker compose exec -T sql mkdir -p "$carpeta"
docker compose run --rm -T sqlcmd -Q "$sentencia"

# copy y no sync: lo que se borre en el servidor nunca se borra en el bucket.
for origen in sql/backup fotos claves; do
  # shellcheck disable=SC2086 # filtro son varias opciones a propósito.
  docker compose run --rm -T rclone copy $filtro "/$origen" "bucket:${origen%%/*}"
done

docker compose exec -T sql find "$carpeta" -type f -mtime +7 -delete
