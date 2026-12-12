# Arquitetura

```mermaid
flowchart LR
    Browser["Navegador · Vue"] -->|HTTPS ou HTTP local| Web["ASP.NET Core · interface e API"]
    Web -->|Cliente .NET| Elastic["Elasticsearch · índice de destinos"]
    Catalog["data/catalogo.json"] -->|Validação e indexação na inicialização| Web
```

`backend/Program.cs` monta a aplicação. `Endpoints/` trata parâmetros, códigos HTTP e sondas de saúde. `Catalogs/` carrega e valida os dados editoriais. `Search/` configura o cliente, prepara o índice e traduz os casos de uso em consultas tipadas do Elasticsearch.

`frontend/src/pages/` contém Explorar e Como funciona. `components/` contém a caixa de busca e a lista de destinos. `search/` concentra o cliente HTTP, o estado dos resultados e a sincronização com a URL. A consulta em `/?q=chapada` pode ser compartilhada, e os botões de voltar e avançar do navegador restauram a tela correspondente.

O Docker compila a interface com Vite e publica o backend com os arquivos de lock. A imagem final reúne os arquivos estáticos e o runtime ASP.NET, executado por um usuário sem privilégios.

## Fluxo da busca

```mermaid
sequenceDiagram
    actor Pessoa
    participant Vue
    participant API
    participant Elastic as Elasticsearch
    Pessoa->>Vue: Digita cha
    Vue->>Vue: Aguarda 150 ms
    Vue->>API: GET /api/suggest?q=cha
    API->>Elastic: Completion por prefixo
    Elastic-->>API: Opções ranqueadas por peso
    API-->>Vue: Até seis destinos distintos
    Pessoa->>Vue: Confirma a busca
    Vue->>API: GET /api/search?q=...
    API->>Elastic: Consulta textual
    Elastic-->>Vue: Resultados via API
```

Uma nova digitação cancela a requisição anterior de sugestões. Uma mudança de URL cancela a busca de resultados em andamento. A caixa de pesquisa oferece setas, Enter e Escape para operar a lista pelo teclado.
