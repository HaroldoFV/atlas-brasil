# Elasticsearch

## Connection

| API setting | Default | Purpose |
| --- | --- | --- |
| `Elasticsearch__Url` | `http://127.0.0.1:9200` | HTTP address of the cluster. The Compose web service uses `http://elastic:9200` |
| `Elasticsearch__Index` | `atlas-destinos-v1` | Name of a dedicated index. In the local Compose setup, set `ATLAS_INDEX` to change it |
| `Elasticsearch__Replicas` | `0` | Number of replicas used when creating the index |
| `Elasticsearch__ApiKey` | — | Encoded Elasticsearch API key. Requires an HTTPS URL |

The backend shares one `ElasticsearchClient` instance so it can reuse connections. The Compose setup is for local development. It runs a single Elasticsearch node with security disabled and publishes ports only on the loopback interface. For a secured cluster, configure the HTTPS endpoint and pass the API key through the runtime environment. The key needs permission to check cluster health, search and create the index, and perform bulk writes with refresh. [.NET client connection guide](https://www.elastic.co/docs/reference/elasticsearch/clients/dotnet/connecting) · [Bulk API privileges](https://www.elastic.co/docs/api/elasticsearch/operation/operation-bulk)

## Indexing and relevance

The catalog in `data/catalogo.json` uses stable IDs, location fields, aliases, and positive editorial weights. At startup, the API validates the file, creates the index if needed, and writes the documents in bulk using their IDs. Each write replaces the whole document, so optional fields removed from the catalog also disappear from the indexed document. The API checks individual write failures and waits for a refresh before accepting traffic.

The index uses strict mappings. Search fields use the `portugues_simples` analyzer, which combines the standard tokenizer with the `lowercase` and `asciifolding` filters. For example, `lenc` matches **Lençóis Maranhenses** while the result preserves its accents. The `completion` field uses names, aliases, locations, categories, and weights. Elasticsearch stores those terms in an in-memory prefix structure. [Elasticsearch completion suggester](https://www.elastic.co/docs/reference/elasticsearch/rest-apis/search-suggesters#completion-suggester)

Full-text search combines `cross_fields`, which matches terms across multiple fields, with `phrase_prefix`, which favors phrases and accepts a prefix for the final word. Names and aliases have the highest boosts. The editorial weight breaks ties in text relevance scores.

## Update the catalog and mappings

To add a destination or edit its fields, change `data/catalogo.json` and run `docker compose up -d --build --wait`. Keep the destination ID when editing its content. Add illustrations to `frontend/public/img/` and reference them from the catalog.

Create a new index when you remove a destination, change its ID, or change the analyzer or mappings. Startup indexing replaces the documents that are in the catalog. Documents whose IDs were removed stay in the previous index.

```sh
ATLAS_INDEX=atlas-destinos-v2 docker compose up -d --build --wait
ATLAS_URL="http://$(docker compose port web 8080)" node --test tests/search.test.mjs
```

Set `ATLAS_INDEX` in your environment or local `.env` file to keep using the new index on subsequent runs. The previous index stays in the same volume and can be used for rollback. For a deployment with multiple API instances, point every instance of a given release to the index prepared for that release.

## Inspect the local index

```sh
ELASTIC_URL="http://$(docker compose port elastic 9200)"
INDEX="${ATLAS_INDEX:-atlas-destinos-v1}"
curl -fsS "$ELASTIC_URL/_cluster/health/$INDEX?pretty"
curl -fsS "$ELASTIC_URL/$INDEX/_mapping?pretty"
curl -fsS "$ELASTIC_URL/$INDEX/_count?pretty"
```

The starter catalog contains 16 documents. Search endpoints retrieve only the fields they need and skip total hit counts. The full catalog listing is sized for this small dataset. Before scaling it up, add API pagination and adjust the indexing batch size.
