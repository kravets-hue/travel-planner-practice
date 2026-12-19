# TravelPlanner

Short description: Застосунок для мандрівників, який допомагає планувати подорожі та зберігати нотатки про місця в одному місці.

## MVP features
- Додати запис про місце (назва, місто, нотатки)
- Переглянути список записів
- Редагувати запис
- Видалити запис

## AI features (planned)
- AI-1: з вільного тексту створює маршрут на день у вигляді списку пунктів
- AI-2: відповідає на запитання за нотатками про місця
- AI-3: за запитом «Сплануй вихідні в ...» вибирає місця й створює поїздку

## Technologies
- Client: C# (WPF / ASP.NET Core)
- Server: C# (ASP.NET Core Web API)
- Database: SQL Server (або SQLite)
- AI: OpenAI API (LLM)

## How to run
Will be added later.

## AI Setup
Для роботи AI-функцій потрібно встановити Ollama та завантажити модель:
ollama pull qwen3:4b-instruct

## RAG / PostgreSQL (pgvector)
Запуск бази даних:
```bash
docker run -d --name ragdb -e POSTGRES_PASSWORD=postgres -p 5433:5432 pgvector/pgvector:pg17
docker exec ragdb psql -U postgres -c "CREATE EXTENSION IF NOT EXISTS vector;"
docker exec ragdb psql -U postgres -c "CREATE TABLE record_embeddings (record_id uuid PRIMARY KEY, content text NOT NULL, embedding vector(768) NOT NULL);"