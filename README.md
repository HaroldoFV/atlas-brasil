# Atlas Brasil

Busca de destinos brasileiros com autocomplete, relevância textual e uma página que explica o caminho da consulta. A interface usa Vue 3 e Vite. A API ASP.NET Core 10 serve a interface e consulta o Elasticsearch. O catálogo inicial tem 16 destinos.

## Execute com Docker

Pré-requisito: Docker com Compose v2.

```sh
git clone https://github.com/HaroldoFV/atlas-brasil.git
cd atlas-brasil
docker compose up -d --build --wait
printf 'Atlas Brasil: http://%s\n' "$(docker compose port web 8080)"
```

Abra o endereço exibido e experimente buscar `cha` ou `maranhao`. O Compose atribui portas em `127.0.0.1`. Consulte a porta novamente após recriar um contêiner. Use `docker compose stop` para parar os serviços e preservar o índice.

## Explore o código

| Pasta | Responsabilidade |
| --- | --- |
| [backend/](backend/) | Rotas HTTP, catálogo e integração com Elasticsearch |
| [frontend/](frontend/) | Páginas Vue, componentes e fluxo de busca |
| [data/](data/) | Catálogo editorial usado para construir o índice |
| [tests/](tests/) | Testes de integração contra a aplicação em execução |
| [docs/](docs/) | Guias de desenvolvimento, arquitetura, API e Elasticsearch |

## Documentação

- [Desenvolvimento local e testes](docs/desenvolvimento.md)
- [Arquitetura e fluxo da busca](docs/arquitetura.md)
- [Contrato HTTP da API](docs/api.md)
- [Configuração e operação do Elasticsearch](docs/elasticsearch.md)
