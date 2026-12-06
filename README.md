# Цифровой профиль студента

**Автор:** Карабаев Андрей Маратович · **Группа:** ТРИС-1-23 · **КГЭУ**

Учебный веб-проект для ведения цифрового профиля студента.

**Технологии:** Vue 3, Vite, Vue Router, ASP.NET Core Web API (.NET 8), EF Core 8, PostgreSQL.

## Запуск frontend

Требуется Node.js и npm.

    cd frontend
    npm install
    npm run dev

Откройте http://localhost:5173. Production-сборка: npm run build.

## Запуск backend

Требуется .NET SDK 8.0 и PostgreSQL. Создайте базу course_profile_app и задайте строку подключения и JWT secret длиной не менее 32 байт.

PowerShell:

    $env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=course_profile_app;Username=postgres;Password=ВАШ_ПАРОЛЬ"
    $env:Jwt__Key="LOCAL_ONLY_CHANGE_THIS_TO_A_RANDOM_SECRET_32_BYTES_MIN"

Bash:

    export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=course_profile_app;Username=postgres;Password=ВАШ_ПАРОЛЬ"
    export Jwt__Key="LOCAL_ONLY_CHANGE_THIS_TO_A_RANDOM_SECRET_32_BYTES_MIN"

Из каталога backend:

    dotnet restore
    dotnet tool install --global dotnet-ef --version 8.0.11
    dotnet ef database update
    dotnet run

Не добавляйте секреты и реальные пароли в Git. Swagger в Development доступен по /swagger.

## Учебные аккаунты

| Логин | Пароль | Роль |
|---|---|---|
| andrey.student | Student123! | Student |
| ivan.reviewer | Reviewer123! | Reviewer |
| maria.manager | Manager123! | Manager |

Пароли только для локального стенда; в БД хранятся хэши ASP.NET Identity PasswordHasher.

## Функциональность

- просмотр активностей;
- создание записи студентом;
- назначение проверяющего менеджером;
- изменение статуса назначенным проверяющим;
- JWT-вход и серверная проверка ролей;
- хранение в PostgreSQL через EF Core.

## Документация

Отчёты ЛР1–ЛР11 и проектные материалы: [docs/README.md](docs/README.md).
