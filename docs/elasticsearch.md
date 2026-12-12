# Elasticsearch

## Conexão

| Configuração da API | Padrão | Uso |
| --- | --- | --- |
| `Elasticsearch__Url` | `http://127.0.0.1:9200` | Endereço HTTP do cluster. No Compose, o serviço web usa `http://elastic:9200` |
| `Elasticsearch__Index` | `atlas-destinos-v1` | Nome de um índice dedicado. No Compose local, altere com `ATLAS_INDEX` |
| `Elasticsearch__Replicas` | `0` | Quantidade de réplicas usada ao criar o índice |
| `Elasticsearch__ApiKey` | — | Chave codificada do Elasticsearch, usada com uma URL HTTPS |

O backend registra um único `ElasticsearchClient` para reutilizar conexões. O Compose deste projeto é voltado ao desenvolvimento local, com Elasticsearch em nó único, segurança desativada e portas publicadas apenas em loopback. Para usar um cluster protegido, forneça HTTPS e a chave por meio do ambiente de execução. A chave precisa de permissões para verificar a saúde do cluster, consultar o índice, criá-lo e fazer a escrita em lote com refresh. [Conexão do cliente .NET](https://www.elastic.co/docs/reference/elasticsearch/clients/dotnet/connecting) · [Privilégios da API Bulk](https://www.elastic.co/docs/api/elasticsearch/operation/operation-bulk)

## Índice e relevância

O catálogo em `data/catalogo.json` usa IDs estáveis, campos de localização, apelidos e pesos editoriais positivos. Na inicialização, a API valida esse arquivo, cria o índice quando necessário e grava os documentos em lote com seus IDs. A gravação substitui o documento por inteiro, inclusive quando um campo opcional foi removido. A API verifica as falhas individuais e aguarda o refresh antes de aceitar tráfego.

O mapeamento é estrito. Os campos de busca usam o analisador `portugues_simples`, com tokenização padrão, lowercase e asciifolding. Assim, `lenc` encontra **Lençóis Maranhenses** e o resultado preserva os acentos. As sugestões usam um campo `completion` alimentado com nomes, apelidos, localizações, categorias e pesos. O Elasticsearch organiza esses termos em uma estrutura de prefixos em memória. [Sugestões por prefixo na documentação da Elastic](https://www.elastic.co/docs/reference/elasticsearch/rest-apis/search-suggesters#completion-suggester)

A busca textual combina `cross_fields`, que encontra termos distribuídos pelos campos, com `phrase_prefix`, que valoriza sequências e permite prefixos na última palavra. Nome e apelidos têm os maiores pesos. Quando a pontuação textual empata, entra o peso editorial.

## Atualize o catálogo e o mapeamento

Para incluir um destino ou editar campos, altere `data/catalogo.json` e execute `docker compose up -d --build --wait`. Preserve o ID ao corrigir o conteúdo de um destino e associe ilustrações a arquivos em `frontend/public/img/`.

Para remover um destino, trocar um ID ou mudar o analisador e o mapeamento, use um índice novo. A inicialização substitui os documentos presentes no catálogo. Documentos com IDs já ausentes permanecem no índice anterior.

```sh
ATLAS_INDEX=atlas-destinos-v2 docker compose up -d --build --wait
ATLAS_URL="http://$(docker compose port web 8080)" node --test tests/search.test.mjs
```

Defina `ATLAS_INDEX` com o novo valor no ambiente ou no arquivo local `.env` para reutilizá-lo nas próximas execuções. O índice anterior permanece no mesmo volume e pode servir de referência para uma reversão. Em uma implantação com várias réplicas da API, aponte todas as instâncias da mesma versão para o índice preparado para aquela versão.

## Inspecione o índice local

```sh
ELASTIC_URL="http://$(docker compose port elastic 9200)"
INDEX="${ATLAS_INDEX:-atlas-destinos-v1}"
curl -fsS "$ELASTIC_URL/_cluster/health/$INDEX?pretty"
curl -fsS "$ELASTIC_URL/$INDEX/_mapping?pretty"
curl -fsS "$ELASTIC_URL/$INDEX/_count?pretty"
```

O catálogo inicial contém 16 documentos. Os endpoints usam projeção de campos e dispensam a contagem total de hits. A listagem completa foi dimensionada para esse catálogo pequeno. Antes de ampliar o volume de dados, defina a paginação da API e ajuste o tamanho dos lotes de indexação.
