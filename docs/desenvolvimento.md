# Local development

Use Docker with Compose v2. For local development with hot reload, also install Node.js 24 and the .NET 10 SDK. Run these commands from the repository root.

## Run the full application

```sh
docker compose up -d --build --wait
docker compose ps
ATLAS_URL="http://$(docker compose port web 8080)"
curl -fsS "$ATLAS_URL/api/health"
```

The `web` container runs the API and serves the compiled frontend from the same origin. The `indice` volume stores Elasticsearch data between runs. Use `docker compose stop` to stop the services and `docker compose up -d --wait` to restart them.

## Develop with hot reload

Start Elasticsearch and run the backend in a terminal.

```sh
docker compose up -d --wait elastic
dotnet restore backend/Atlas.Api.csproj --locked-mode
Elasticsearch__Url="http://$(docker compose port elastic 9200)" \
  dotnet watch --project backend/Atlas.Api.csproj run --no-launch-profile -- --urls http://127.0.0.1:8080
```

Run the frontend in another terminal.

```sh
npm ci --prefix frontend
npm --prefix frontend run dev
```

Open the URL that Vite prints. The development server proxies `/api` to `http://127.0.0.1:8080`. If the API uses another port, set `ATLAS_API_URL` to the API address when you start Vite.

## Validate changes

```sh
npm ci --prefix frontend
npm --prefix frontend test
npm --prefix frontend run build
dotnet restore backend/Atlas.Api.csproj --locked-mode
dotnet build backend/Atlas.Api.csproj --no-restore -warnaserror
docker compose up -d --build --wait
ATLAS_URL="http://$(docker compose port web 8080)" node --test tests/search.test.mjs
```

GitHub Actions tests the frontend, builds the Docker image, and runs the HTTP integration tests against Elasticsearch. Include the corresponding lockfiles when you change dependencies.

## Troubleshoot

- `docker compose ps -a` shows container status and published ports.
- `docker compose logs --tail=100 elastic web` shows startup, mapping, and indexing errors.
- `/api/health/live` checks whether the API process responds. `/api/health` also checks index health.
- If Vite reports a proxy error, check the API's listening address in the backend terminal.

If Docker Desktop fails while running the .NET SDK during the build, try an isolated builder. Create it once and reuse it for subsequent builds.

```sh
docker buildx create --name atlas-brasil-build --driver docker-container
docker compose build --builder atlas-brasil-build
docker compose up -d --no-build --wait
```
