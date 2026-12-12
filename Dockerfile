FROM node:24-alpine AS frontend
WORKDIR /src
COPY frontend/package.json frontend/package-lock.json ./
RUN npm ci --no-audit --no-fund
COPY frontend/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS backend
WORKDIR /src
COPY backend/Atlas.Api.csproj backend/packages.lock.json backend/
RUN dotnet restore backend/Atlas.Api.csproj --locked-mode --verbosity minimal \
    && test -s backend/obj/project.assets.json
COPY backend/ backend/
COPY data/catalogo.json data/
RUN dotnet publish backend/Atlas.Api.csproj -c Release --no-restore -o /out -p:UseAppHost=false -warnaserror \
    && test -s /out/Atlas.Api.dll

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
WORKDIR /app
COPY --from=backend /out/ ./
COPY --from=frontend /src/dist/ ./wwwroot/
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Atlas.Api.dll"]
