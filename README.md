# Atlas Brasil

Explore Brazilian destinations with autocomplete and relevance-ranked search. The app includes a guide that explains how each query reaches Elasticsearch. Vue 3 and Vite power the frontend, and an ASP.NET Core 10 API serves the interface and queries Elasticsearch. The starter catalog contains 16 destinations.

## Run with Docker

You need Docker with Compose v2.

```sh
git clone https://github.com/HaroldoFV/atlas-brasil.git
cd atlas-brasil
docker compose up -d --build --wait
printf 'Atlas Brasil: http://%s\n' "$(docker compose port web 8080)"
```

Open the address shown and try searching for `cha` or `maranhao`. Compose assigns ports on `127.0.0.1`. Check the port again if you recreate a container. Use `docker compose stop` to stop the services and keep the index.

## Project structure

| Directory | Responsibility |
| --- | --- |
| [backend/](backend/) | HTTP endpoints, catalog validation, and Elasticsearch integration |
| [frontend/](frontend/) | Vue pages, components, and search flow |
| [data/](data/) | Curated destination catalog used to populate the index |
| [tests/](tests/) | Integration tests against the running application |
| [docs/](docs/) | Development, architecture, API, and Elasticsearch guides |

## Documentation

- [Local development and testing](docs/desenvolvimento.md)
- [Architecture and search flow](docs/arquitetura.md)
- [HTTP API reference](docs/api.md)
- [Elasticsearch configuration and operations](docs/elasticsearch.md)
