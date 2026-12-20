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
docker run -d --name ragdb -e POSTGRES_PASSWORD=<your-local-password> -p 5433:5432 pgvector/pgvector:pg17
docker exec ragdb psql -U postgres -c "CREATE EXTENSION IF NOT EXISTS vector;"
docker exec ragdb psql -U postgres -c "CREATE TABLE record_embeddings (record_id uuid PRIMARY KEY, content text NOT NULL, embedding vector(768) NOT NULL);"

## AI-3 (Agent)
Агент працює через `POST /ai/agent` і має 3 інструменти:
- `get_today` — повертає поточну дату;
- `list_places(city)` — перелік місць (з фільтром за містом);
- `create_place(title, city, notes)` — створення нового місця з перевіркою (назва й місто обов'язкові).

Цикл агента обмежено 5 ітераціями (`MaximumIterationsPerRequest = 5`).

## Надійність і безпека AI
- Секрети в User Secrets, Ollama слухає localhost.
- Таймаути, 2 повторні спроби та circuit breaker (Http.Resilience).
- Ліміти: 1000 символів на ввід, MaxOutputTokens = 500, 10 запитів/хв на AI.
- Логування часу й токенів без персональних даних.
- Prompt injection: дані обгортаються в теги `<user_text>`, `<context>`, `<question>`, `<user_request>`, `<tool_result>`; у промптах блок SECURITY.
- Набір оцінювання `/ai/eval` з 5 кейсів для AI-1.