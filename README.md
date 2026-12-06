# Цифровой профиль студента

**Автор:** Карабаев Андрей Маратович · **Группа:** ТРИС-1-23 · **КГЭУ**

Учебный веб-проект для ведения цифрового профиля студента и учёта его образовательной, научной и проектной активности. Студент добавляет записи об активности, а преподаватель или проверяющий может назначить исполнителя и обработать запись с помощью статусов.

**Технологии:** Vue 3, Vite, Vue Router, ASP.NET Core Web API (.NET 8), Entity Framework Core 8, PostgreSQL.

## Запуск frontend

Требуется Node.js и npm.

```bash
cd frontend
npm install
npm run dev
```

Откройте адрес Vite: [http://localhost:5173](http://localhost:5173). Проверка production-сборки:

```bash
npm run build
```

## Запуск backend

Требуется .NET SDK 8.0 и PostgreSQL. Перед запуском создайте базу `course_profile_app` (например, командой `CREATE DATABASE course_profile_app;` в SQL-клиенте) и задайте строку подключения через переменную окружения.

**PowerShell:**

```powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=course_profile_app;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

**Bash:**

```bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=course_profile_app;Username=postgres;Password=ВАШ_ПАРОЛЬ"
```

Затем выполните:

```bash
cd backend
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update
dotnet run
```

Если `dotnet-ef` уже установлен, повторная установка не требуется. Backend запускается по адресу, указанному в выводе `dotnet run`; Swagger в Development доступен по пути `/swagger`. Для локального хранения секрета можно использовать .NET User Secrets. Не добавляйте пароли в Git.

## Функциональность

- просмотр списка активностей;
- создание записи с названием, категорией и описанием;
- назначение проверяющего;
- изменение статуса с проверкой допустимых переходов;
- хранение данных в PostgreSQL через EF Core.

## Архитектура и структура

Frontend на Vue обращается к REST API ASP.NET Core. Backend использует EF Core для чтения и изменения данных PostgreSQL. SQL-схема и учебные запросы находятся в `db/`, конфигурация модели EF Core и миграции — в `backend/`, документация — в `docs/`.

## Основные API-маршруты

| Метод | Путь | Назначение |
|---|---|---|
| `GET` | `/api/tickets` | Получить список активностей |
| `GET` | `/api/tickets/{id}` | Получить одну активность |
| `POST` | `/api/tickets` | Создать активность |
| `PATCH` | `/api/tickets/{id}/assignee` | Назначить проверяющего |
| `PATCH` | `/api/tickets/{id}/status` | Изменить статус |

Полные форматы запросов и ответов приведены в [контракте API](docs/api-contract.md).

## Документация и лабораторные работы

Каталог лабораторных работ ЛР1–ЛР10 и проектных документов: [docs/README.md](docs/README.md).

## Текущие ограничения

Заголовок `X-User-Id` используется как учебный идентификатор пользователя и не является полноценной аутентификацией: клиент может подменить его. Не используйте текущую демонстрационную схему как готовую систему разграничения доступа в production. Автоматический ИИ-анализ профиля обозначен как направление дальнейшего развития и не заявляется как реализованная функция.
