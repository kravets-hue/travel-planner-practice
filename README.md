# TravelPlanner

A travel planning web API for travelers: manage saved places and use local LLM features (AI route generation, RAG over notes, and an AI agent with tools).

![Main screen](docs/screenshots/main.png)

## Features
- CRUD for places (name, city, notes) with validation and A–Z city sorting
- AI: generate a one-day travel route from free text as structured JSON (AI-1)
- AI: answer questions over saved place notes using RAG with embeddings and pgvector (AI-2)
- AI: AI agent with tools (`get_today`, `list_places`, `create_place`; max 5 iterations) (AI-3)
- Reliability: timeouts, retries, circuit breaker, rate limiting (10/min), prompt-injection protection, eval set `/ai/eval`

## Tech stack
C#, .NET 10, ASP.NET Core Web API, PostgreSQL + pgvector, Docker, Ollama (`qwen3:4b-instruct`, `embeddinggemma`), xUnit, Swagger/OpenAPI

## How to run
1. Start PostgreSQL with pgvector:
   ```bash
   docker run -d --name ragdb -e POSTGRES_PASSWORD=<your-password> -p 5433:5432 pgvector/pgvector:pg17
   docker exec ragdb psql -U postgres -c "CREATE EXTENSION IF NOT EXISTS vector;"
   docker exec ragdb psql -U postgres -c "CREATE TABLE record_embeddings (record_id uuid PRIMARY KEY, content text NOT NULL, embedding vector(768) NOT NULL);"
   ```

2. Configure the connection string via User Secrets:
   ```bash
   dotnet user-secrets set "ConnectionStrings:Rag" "Host=localhost;Port=5433;Username=postgres;Password=<your-password>" --project src/src.csproj
   ```

3. Pull Ollama models and run the API:
   ```bash
   ollama pull qwen3:4b-instruct
   ollama pull embeddinggemma
   dotnet run --project src
   ```

Swagger UI is available at `http://localhost:5025/swagger` after startup.

## Tests
```bash
dotnet test tests/TravelPlanner.Tests
```

## What I learned
- Designing a layered ASP.NET Core Web API with validation, refactoring and unit tests
- Integrating local LLMs via Microsoft Agent Framework: structured output, RAG with pgvector, and tool-calling agents
- Hardening AI features: resilience, rate limiting, logging, evaluation and prompt-injection protection

## Author
Yurii Kravets - [GitHub](https://github.com/kravets-hue) - [Portfolio](https://kravets-hue.github.io)