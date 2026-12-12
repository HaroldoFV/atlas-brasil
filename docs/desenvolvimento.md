# Desenvolvimento local

Use Docker com Compose v2. Para editar com recarregamento local, instale também Node.js 24 e o SDK .NET 10. Execute os comandos a partir da raiz do repositório.

## Execute a aplicação completa

```sh
docker compose up -d --build --wait
docker compose ps
ATLAS_URL="http://$(docker compose port web 8080)"
curl -fsS "$ATLAS_URL/api/health"
```

O contêiner `web` executa a API e serve a interface compilada na mesma origem. O volume `indice` guarda os dados do Elasticsearch entre inicializações. `docker compose stop` para os serviços e `docker compose up -d --wait` os retoma.

## Edite com recarregamento local

Suba o Elasticsearch e execute o backend em um terminal.

```sh
docker compose up -d --wait elastic
dotnet restore backend/Atlas.Api.csproj --locked-mode
Elasticsearch__Url="http://$(docker compose port elastic 9200)" \
  dotnet watch --project backend/Atlas.Api.csproj run --no-launch-profile -- --urls http://127.0.0.1:8080
```

Execute a interface em outro terminal.

```sh
npm ci --prefix frontend
npm --prefix frontend run dev
```

Abra a URL impressa pelo Vite. O servidor de desenvolvimento encaminha `/api` para `http://127.0.0.1:8080`. Se a API rodar em outra porta, inicie o Vite com `ATLAS_API_URL` apontando para o novo endereço.

## Valide uma mudança

```sh
npm ci --prefix frontend
npm --prefix frontend test
npm --prefix frontend run build
dotnet restore backend/Atlas.Api.csproj --locked-mode
dotnet build backend/Atlas.Api.csproj --no-restore -warnaserror
docker compose up -d --build --wait
ATLAS_URL="http://$(docker compose port web 8080)" node --test tests/search.test.mjs
```

A integração contínua no GitHub valida a interface, constrói a imagem Docker e roda os testes HTTP com o Elasticsearch real. Alterações nas dependências devem incluir os respectivos arquivos de lock.

## Diagnostique falhas

- `docker compose ps -a` exibe portas e estado dos contêineres.
- `docker compose logs --tail=100 elastic web` exibe falhas de inicialização, mapeamento ou indexação.
- `/api/health/live` indica se a API responde. `/api/health` também consulta a saúde do índice.
- Se o Vite retornar erro de proxy, confirme a URL da API no terminal em que o backend foi iniciado.

Se o Docker Desktop falhar no build ao executar o SDK .NET, experimente um builder isolado. Crie-o uma vez e reutilize-o nos próximos builds.

```sh
docker buildx create --name atlas-brasil-build --driver docker-container
docker compose build --builder atlas-brasil-build
docker compose up -d --no-build --wait
```
