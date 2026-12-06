# Цифровой профиль студента

**Автор:** Карабаев Андрей Маратович · **Группа:** ТРИС-1-23 · **КГЭУ**

Учебный веб-проект для ведения цифрового профиля студента и учёта образовательной, научной и проектной активности.

**Стек:** Vue 3, Vite, Vue Router, ASP.NET Core Web API (.NET 8), Entity Framework Core 8, PostgreSQL.

## Требования

- Node.js и npm;
- .NET SDK 8.0;
- PostgreSQL 14 или новее.

## 1. Создание базы данных

Создайте базу course_profile_app:

~~~sql
CREATE DATABASE course_profile_app;
~~~

Таблицы и демонстрационные записи создаются EF Core миграциями.

## 2. Настройка backend

Перед запуском задайте строку подключения и отдельный JWT-секрет длиной не менее 32 байт. Секреты не коммитьте.

PowerShell:

~~~powershell
$env:ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=course_profile_app;Username=postgres;Password=ВАШ_ПАРОЛЬ"
$env:Jwt__Key="LOCAL_ONLY_CHANGE_THIS_TO_A_RANDOM_SECRET_32_BYTES_MIN"
~~~

Bash:

~~~bash
export ConnectionStrings__DefaultConnection="Host=localhost;Port=5432;Database=course_profile_app;Username=postgres;Password=ВАШ_ПАРОЛЬ"
export Jwt__Key="LOCAL_ONLY_CHANGE_THIS_TO_A_RANDOM_SECRET_32_BYTES_MIN"
~~~

В первом терминале:

~~~bash
cd backend
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update
dotnet run
~~~

Если dotnet-ef уже установлен, повторная установка не требуется. Backend запускается на http://localhost:5000. Swagger доступен по http://localhost:5000/swagger. Проверка доступности базы: http://localhost:5000/ready.

## 3. Настройка frontend

Во втором терминале из корня репозитория:

PowerShell:

~~~powershell
cd frontend
Copy-Item .env.example .env
~~~

Bash:

~~~bash
cd frontend
cp .env.example .env
~~~

Убедитесь, что в frontend/.env заданы:

~~~dotenv
VITE_USE_MOCK=false
VITE_API_BASE_URL=http://localhost:5000
~~~

Затем в том же каталоге frontend выполните:

~~~bash
npm install
npm run dev
~~~

Откройте http://localhost:5173. Для production-сборки выполните npm run build.

## 4. Учебные аккаунты

| Логин | Пароль | Роль |
|---|---|---|
| andrey.student | Student123! | Student |
| ivan.reviewer | Reviewer123! | Reviewer |
| maria.manager | Manager123! | Manager |

Учётные данные предназначены только для локального учебного стенда. В PostgreSQL хранятся хэши ASP.NET Identity PasswordHasher.

## 5. Сквозной сценарий ЛР12

1. Войти как andrey.student и создать запись через интерфейс.
2. Записать id и number из созданной строки и ответа POST в Network.
3. Войти как maria.manager и назначить ivan.reviewer для той же записи.
4. Войти как ivan.reviewer и перевести назначенную запись в InProgress.
5. Сверить тот же id, номер, статус и исполнителя в PostgreSQL.
6. Перезапустить backend и убедиться, что запись сохранилась.

SQL для проверки приведён в docs/acceptance-check.md. Не используйте Swagger для подмены действий, которые должны быть показаны через UI.

## 6. Документация

- Каталог отчётов ЛР1–ЛР12 и проектных материалов: docs/README.md.
- Сквозной чеклист с контрольным SQL: docs/acceptance-check.md.
- Известные ограничения: docs/known-defects.md.
- Матрица ролей: docs/role-matrix.md.

## 7. Важные ограничения

Проект предназначен для локального учебного стенда. Не публикуйте реальные пароли, JWT-секреты и строки подключения. Автоматический end-to-end тест и облачное развёртывание не входят в текущую сборку.
