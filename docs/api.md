# API HTTP

A interface e a API usam a mesma origem. Para descobrir a origem local, execute `docker compose port web 8080` e acrescente `http://` ao endereço exibido.

| Método e rota | Parâmetros | Resposta de sucesso |
| --- | --- | --- |
| `GET /api/suggest` | `q` com o prefixo | Até seis sugestões distintas ordenadas por peso. Prefixo em branco devolve `[]` |
| `GET /api/search` | `q` com a consulta | Destinos ordenados por relevância e peso. Consulta em branco lista o catálogo por peso |
| `GET /api/featured` | — | Até três destinos com ilustração, ordenados por peso |
| `GET /api/health` | — | `{"status":"ok"}` quando o índice está disponível |
| `GET /api/health/live` | — | `{"status":"ok"}` enquanto a aplicação responde |

Todos os endpoints retornam JSON. `q` é opcional, tem espaços nas extremidades removidos e aceita até 120 unidades UTF-16. O campo opcional `image` contém o nome-base do arquivo WebP e é omitido quando não há ilustração. Os IDs são estáveis e correspondem aos IDs do catálogo.

```sh
ATLAS_URL="http://$(docker compose port web 8080)"
curl -fsS -G "$ATLAS_URL/api/suggest" --data-urlencode 'q=cha'
curl -fsS -G "$ATLAS_URL/api/search" --data-urlencode 'q=maranhao'
```

Sugestões incluem `id`, `name`, `state`, `uf` e `category`. As buscas e os destaques incluem também `region`, `summary`, `detail` e, quando disponível, `image`.

Uma consulta acima do limite recebe HTTP 400 com `{"error":"Use até 120 caracteres."}`. Uma falha no Elasticsearch retorna HTTP 503. As rotas de busca usam o campo `error` e a sonda do índice responde com `{"status":"indisponível"}`. Erros internos inesperados recebem HTTP 500 com mensagem genérica. Os detalhes ficam nos logs do backend.
