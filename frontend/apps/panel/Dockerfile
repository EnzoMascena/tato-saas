# El panel compilado, servido por Caddy, que además le pasa /api a la API (deploy/Caddyfile).
# Se construye desde frontend/: docker build -f apps/panel/Dockerfile .

FROM node:24-slim AS build
WORKDIR /src
RUN corepack enable

# Primero solo lo que define los paquetes: si no cambia, la instalación queda en la caché de Docker.
COPY package.json pnpm-lock.yaml pnpm-workspace.yaml ./
COPY apps/panel/package.json apps/panel/
COPY packages/api-client/package.json packages/api-client/
RUN pnpm install --frozen-lockfile --filter @tato/panel...

COPY apps/panel/ apps/panel/
COPY packages/api-client/ packages/api-client/

# La dirección del sitio, para «Verla en el sitio». Es pública: termina en el código que baja el navegador.
ARG VITE_URL_SITIO=
RUN pnpm --filter @tato/panel build

FROM caddy:2
COPY --from=build /src/apps/panel/dist /srv/panel
