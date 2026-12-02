# WT-7 — Music Library API / PostgreSQL

Продолжение WT-6, вариант 13. .NET 8, Npgsql, EF Core, Code First. CRUD через AppDbContext, OpenAPI: `/openapi/v1.json`, Swagger UI: `/swagger`.

## Запуск
Локальная БД `wt_lab7`, Docker Compose, порт хоста 5434. Создать локальный `.env` с `WT7_DB_PASSWORD` (случайный пароль). Не коммитить файл. Настроить переменную окружения `ConnectionStrings__DefaultConnection` для запуска вне Docker. Выполнить `dotnet tool restore`, `dotnet ef database update`, `dotnet run`. Для Docker: `docker compose up -d --build` (после генерации миграций по инструкции комплекта). Не удалять volume после проверки.

Миграции: InitialCreate, AddCreatedAt, SeedTracks, затем AddDescription после первой публикации. Автоматически применяются при запуске. Реальные файлы миграций создаются dotnet ef, а не SQL вручную.

| Метод | URL | Назначение |
|---|---|---|
| GET | `/`, `/api/info` | Проверка, сведения |
| GET | `/api/tracks` | Список |
| GET | `/api/tracks/{id}` | Трек |
| GET | `/api/tracks/search?search=City` | Поиск LINQ |
| GET | `/api/tracks?search=City` | Совместимость с WT-6 |
| POST | `/api/tracks` | Создание, 201 + Location |
| PUT | `/api/tracks/{id}` | Изменение, 200 |
| DELETE | `/api/tracks/{id}` | Удаление, 204 |
| GET | `/api/tracks/long?min=200` | Фильтрация |
| GET | `/api/tracks/sorted` | Сортировка |
| GET | `/api/tracks/available` | Доступные треки |
| GET | `/api/tracks/statistics` | Группировка по жанру |

400 — некорректные данные; 404 — неизвестный Id. Примеры тела JSON в `.http`. После второго Deploy поддерживается поле `description` (до 300 символов).

## Render
Docker Web Service; ветка main, PORT (по умолчанию 10000). Отдельная Render PostgreSQL в том же регионе. `DATABASE_URL` — секретный Internal Database URL; `DB_INTERNAL=true` только для внутренней сети. Не помещать строки подключения в README, логи и скриншоты. GitHub и публичный URL уточнить после публикации. Учебный API без авторизации, не хранить личные данные.
