#!/bin/sh
# Atajos para el compose de la PC (doc 08), para no escribir los comandos largos. Desde cualquier carpeta:
#   deploy/tato.sh          la ayuda, con todos los atajos
#   deploy/tato.sh links    los links de los túneles
# A propósito no hay un atajo para borrar: `docker compose down -v` borra la base, las fotos y las claves.
set -eu
cd "$(dirname "$0")"

ayuda() {
  echo "Uso: deploy/tato.sh <atajo>"
  # Cada atajo del case de abajo se documenta con su comentario «##».
  sed -n 's/^  \([a-z-]*\)) *## \(.*\)/\1|\2/p' "$(basename "$0")" | awk -F'|' '{ printf "  %-12s %s\n", $1, $2 }'
}

# El link de un túnel prendido. Cambia cada vez que arranca (doc 08, 5): se busca solo desde el último arranque,
# porque los registros guardan los links viejos.
link() {
  id=$(docker compose --profile tunel ps -q --status running "$1")
  [ -n "$id" ] || return 0
  inicio=$(docker inspect -f '{{.State.StartedAt}}' "$id")
  docker logs --since "$inicio" "$id" 2>&1 | grep -o 'https://[a-z0-9-]*\.trycloudflare\.com' | tail -n 1
}

# Muestra los links. Recién prendidos tardan unos segundos: con intentos, espera hasta 3 segundos por intento.
mostrar_links() {
  intentos=${1:-1}
  while :; do
    panel=$(link tunel)
    sitio=$(link tunel-sitio)
    intentos=$((intentos - 1))
    if [ -n "$panel" ] && [ -n "$sitio" ] || [ "$intentos" -le 0 ]; then break; fi
    sleep 3
  done
  echo "Panel: ${panel:-sin link}"
  echo "Sitio: ${sitio:-sin link}  (sumale /<dirección de la página>)"
  if [ -z "$panel" ] || [ -z "$sitio" ]; then
    echo "¿Están prendidos? deploy/tato.sh tuneles. Si siguen sin link: deploy/tato.sh logs tunel (doc 08, 5)."
  fi
}

case "${1:-help}" in
  up)          ## Levanta la base, la API y Caddy
    docker compose up -d ;;
  stop)        ## Apaga todo, túneles incluidos
    docker compose --profile tunel stop ;;
  estado)      ## Qué está corriendo
    docker compose --profile tunel ps ;;
  logs)        ## Los últimos 100 registros de un servicio, por defecto la API (por ejemplo: logs caddy)
    docker compose logs "${2:-api}" --tail 100 ;;
  tuneles)     ## Prende los túneles para el estudio piloto y muestra sus links
    docker compose --profile tunel up -d tunel tunel-sitio
    mostrar_links 10 ;;
  tuneles-off) ## Apaga los túneles: mientras están prendidos, cualquiera con el link entra
    docker compose --profile tunel stop tunel tunel-sitio ;;
  links)       ## Los links de los túneles prendidos
    mostrar_links ;;
  actualizar)  ## Después de git pull: backup, imágenes nuevas, migraciones y reinicio (doc 08, 8)
    ./backup.sh completo
    docker compose build --pull
    docker compose run --rm --build migraciones # build no construye los servicios con perfil, como este
    docker compose up -d ;;
  backup)      ## Un backup completo (doc 08, 6)
    ./backup.sh completo ;;
  admin)       ## Un comando de consola de la API (README, «Backend»), por ejemplo: admin suspender-usuario
    if [ -z "${2:-}" ]; then
      echo "Falta el comando, por ejemplo: deploy/tato.sh admin listar-usuarios" >&2
      exit 1
    fi
    # Si en la ventana de Git Bash dice «the input device is not a TTY»: winpty sh deploy/tato.sh admin <comando>.
    docker compose exec api dotnet Tato.Api.dll "$2" ;;
  help)        ## Esta ayuda
    ayuda ;;
  *)
    ayuda >&2
    exit 1 ;;
esac
