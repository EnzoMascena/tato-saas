# La API y el bundle de sus migraciones (D-63). Se construye desde backend/:
#   docker build -t tato-api .
#   docker build -t tato-migraciones --target migraciones .

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Primero solo lo que define los paquetes: si no cambia, el restore queda en la caché de Docker.
COPY global.json ./
COPY .config/dotnet-tools.json .config/
COPY src/Tato.Domain/Tato.Domain.csproj src/Tato.Domain/
COPY src/Tato.Application/Tato.Application.csproj src/Tato.Application/
COPY src/Tato.Infrastructure/Tato.Infrastructure.csproj src/Tato.Infrastructure/
COPY src/Tato.Api/Tato.Api.csproj src/Tato.Api/
RUN dotnet restore src/Tato.Api/Tato.Api.csproj -r linux-x64 && dotnet tool restore

COPY src/ src/
RUN dotnet publish src/Tato.Api/Tato.Api.csproj -c Release -r linux-x64 --self-contained false --no-restore -o /publicado
# Para armar el bundle, EF levanta la configuración de la API: le alcanza con valores de mentira, no se conecta.
RUN ConnectionStrings__Tato="Server=ninguno" DataProtection__CarpetaClaves=/tmp/claves \
    dotnet ef migrations bundle --project src/Tato.Infrastructure --startup-project src/Tato.Api \
        -r linux-x64 --configuration Release -o /migraciones/efbundle

# La imagen completa y no la chiseled: Estudio usa las zonas horarias (tzdata, D-43), y NetVips y SqlClient
# necesitan bibliotecas nativas y de globalización que la chiseled no trae.
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base

# Las carpetas de los volúmenes, del usuario de la app: un volumen nuevo hereda el dueño de la carpeta de la imagen.
RUN mkdir -p /datos/fotos /datos/claves && chown -R "$APP_UID" /datos
ENV Almacenamiento__Disco__CarpetaRaiz=/datos/fotos \
    DataProtection__CarpetaClaves=/datos/claves
USER $APP_UID

# El bundle arma la misma configuración que la API para encontrar la base: por eso sale de la misma imagen.
FROM base AS migraciones
WORKDIR /migraciones
COPY --from=build /migraciones/ ./
ENTRYPOINT ["./efbundle"]

FROM base AS api
WORKDIR /app
COPY --from=build /publicado ./
EXPOSE 8080
ENTRYPOINT ["dotnet", "Tato.Api.dll"]
