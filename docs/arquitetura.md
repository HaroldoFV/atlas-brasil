# Architecture

```mermaid
flowchart LR
    Browser["Browser · Vue"] -->|HTTPS or local HTTP| Web["ASP.NET Core · frontend and API"]
    Web -->|.NET client| Elastic["Elasticsearch · destination index"]
    Catalog["data/catalogo.json"] -->|Validation and indexing at startup| Web
```

`backend/Program.cs` wires up the application. `Endpoints/` handles request parameters, HTTP status codes, and health probes. `Catalogs/` loads and validates the curated data. `Search/` configures the client, prepares the index, and implements application search operations using typed Elasticsearch queries.

`frontend/src/pages/` contains the Explore and How it works pages. `components/` contains the search box and destination list. `search/` manages the HTTP client, result state, and URL synchronization. You can share a search such as `/?q=chapada` and use the browser's Back and Forward buttons to restore the corresponding view.

Docker builds the frontend with Vite and publishes the backend using locked dependencies. The final image includes the static files and the ASP.NET runtime, which runs as a non-root user.

## Search flow

```mermaid
sequenceDiagram
    actor User
    participant Vue
    participant API
    participant Elastic as Elasticsearch
    User->>Vue: Types cha
    Vue->>Vue: Waits 150 ms
    Vue->>API: GET /api/suggest?q=cha
    API->>Elastic: Prefix completion
    Elastic-->>API: Options ranked by weight
    API-->>Vue: Up to six distinct destinations
    User->>Vue: Submits the search
    Vue->>API: GET /api/search?q=...
    API->>Elastic: Full-text query
    Elastic-->>API: Search results
    API-->>Vue: Search results
```

Typing again cancels the previous suggestion request. A URL change cancels any in-flight results request. Use the arrow keys, Enter, and Escape to navigate the suggestions by keyboard.
