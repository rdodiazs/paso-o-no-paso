#------------------------------------------------
#
# Etapa 1: Compilacion (build) con SDK de .NET 10
#
#------------------------------------------------

# Imagenes:
# - https://hub.docker.com/r/microsoft/dotnet-sdk
# - https://mcr.microsoft.com/en-us/artifact/mar/dotnet/sdk/about
#
# Tags:
# - https://mcr.microsoft.com/en-us/artifact/mar/dotnet/sdk/tags
FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine3.25 AS build
WORKDIR /api

# Se copian los archivos global.json, proyecto (.csproj) y se restauran
# las dependencias.
COPY global.json ./
COPY src/Api.csproj ./src/
RUN dotnet restore ./src/Api.csproj

# Compilacion
COPY src/ ./src/
WORKDIR /api/src
RUN dotnet publish Api.csproj \
    --configuration Release \
    --output app \
    --no-restore \
    --no-self-contained


#-----------------------------------
#
# Etapa 2: Ejecucion con ASP.NET 10
#
#-----------------------------------

# Imagenes:
# - https://hub.docker.com/r/microsoft/dotnet-aspnet
# - https://mcr.microsoft.com/en-us/artifact/mar/dotnet/aspnet/about
#
# Tags:
# - https://mcr.microsoft.com/en-us/artifact/mar/dotnet/aspnet/tags
FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine3.25
WORKDIR /app

# Crea grupo 'api' a nivel de sistema (-S) y user 'api' a nivel de sistema (-S),
# sin password (-D) ni carpeta en Home (-H) y se asocia al grupo 'api'.
#
# Fuentes (Alpine Linux usa dependencia 'BusyBox' para ambos comandos):
# - 'addgroup': https://github.com/brgl/busybox/blob/master/loginutils/addgroup.c
# - 'adduser': https://github.com/brgl/busybox/blob/master/loginutils/adduser.c
RUN addgroup -S api && adduser -S -D -H -G api api

ENV ASPNETCORE_HTTP_PORTS=5077

# Se copian los archivos de compilacion de la etapa 1 que se almacenaron en /api/src/app
COPY --from=build --chown=api:api /api/src/app/ /app

# Se define un usuario non-root
USER api
EXPOSE 5077

# Se ejecuta la API
ENTRYPOINT ["dotnet", "Api.dll"]

