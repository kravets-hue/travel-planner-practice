# TravelPlanner

A travel planning web API for travelers: manage saved places and use local LLM features (AI route generation, RAG over notes, and an AI agent with tools).

![Main screen](docs/screenshots/main.png)

## Features
- CRUD for places (name, city, notes) with validation and A–Z city sorting
- AI: generate a one-day travel route from free text as structured JSON (AI-1)
- AI: answer questions over saved place notes using RAG with embeddings and pgvector (AI-2)
- AI: AI agent with tools (`get_today`, `list_places`, `create_place`; max 5 iterations) (AI-3)
- Reliability: timeouts, retries, circuit breaker, rate limiting (10/min), prompt-injection protection, eval set `/ai/eval`

## Architecture

```mermaid
flowchart LR
    User[User / Browser] --> App[ASP.NET Core app, .NET 10]
    App --> Agent[Agent Framework: AI-1, AI-2, AI-3]
    App --> Ollama[Ollama chat model: qwen3:4b-instruct]
    App --> Embed[Embedding model: embeddinggemma]
    App --> Db[(PostgreSQL + pgvector)]