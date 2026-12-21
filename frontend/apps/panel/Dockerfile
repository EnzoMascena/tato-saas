# El panel y el sitio compilados, servidos por Caddy, que además le pasa /api a la API (deploy/Caddyfile).
# Se construye desde frontend/: docker build -f apps/panel/Dockerfile .

FROM node:24-slim AS build
WORKDIR /src
RUN corepack enable

# Primero solo lo que define los paquetes: si no cambia, la instalación queda en la caché de Docker.
COPY package.json pnpm-lock.yaml pnpm-workspace.yaml ./
COPY apps/panel/package.json apps/panel/
COPY apps/sitio/package.json apps/sitio/
COPY packages/api-client/package.json packages/api-client/
COPY packages/formato/package.json packages/formato/
RUN pnpm install --frozen-lockfile --filter @tato/panel... --filter @tato/sitio...

COPY apps/panel/ apps/panel/
COPY apps/sitio/ apps/sitio/
COPY packages/api-client/ packages/api-client/
COPY packages/formato/ packages/formato/

# La dirección del sitio, para «Ver página» y «Verla en el sitio» (D-80). Es pública: termina en el código que baja el navegador.
ARG VITE_URL_SITIO=
RUN pnpm --filter @tato/panel build && pnpm --filter @tato/sitio build

FROM caddy:2
COPY --from=build /src/apps/panel/dist /srv/panel
COPY --from=build /src/apps/sitio/dist /srv/sitio
