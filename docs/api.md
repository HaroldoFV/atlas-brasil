# HTTP API

The frontend and API share the same origin. To find the local origin, run `docker compose port web 8080` and prefix the returned address with `http://`.

| Method and endpoint | Parameters | Successful response |
| --- | --- | --- |
| `GET /api/suggest` | `q` is the prefix | Up to six distinct suggestions ranked by weight. A blank prefix returns `[]` |
| `GET /api/search` | `q` is the search query | Destinations ranked by relevance and weight. A blank query lists the catalog by weight |
| `GET /api/featured` | — | Up to three illustrated destinations ranked by weight |
| `GET /api/health` | — | `{"status":"ok"}` when the index is available |
| `GET /api/health/live` | — | `{"status":"ok"}` while the application responds |

All endpoints return JSON. The optional `q` parameter is trimmed and accepts up to 120 UTF-16 code units. The optional `image` field contains the WebP filename without its extension. Responses omit the field when an illustration is unavailable. IDs are stable and match the catalog entries.

```sh
ATLAS_URL="http://$(docker compose port web 8080)"
curl -fsS -G "$ATLAS_URL/api/suggest" --data-urlencode 'q=cha'
curl -fsS -G "$ATLAS_URL/api/search" --data-urlencode 'q=maranhao'
```

Suggestions include `id`, `name`, `state`, `uf`, and `category`. Search results and featured destinations also include `region`, `summary`, `detail`, and `image` when available.

A query above the limit returns HTTP 400 with `{"error":"Use até 120 caracteres."}`. If Elasticsearch is unavailable, the API returns HTTP 503. Search endpoints use the `error` field, and the index health probe returns `{"status":"indisponível"}`. Unexpected failures return HTTP 500 with a generic message. The backend logs contain the details.
