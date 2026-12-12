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
Секреты и строка подключения не хранятся в Git. Перед запуском задайте переменные окружения.

В PowerShell:

~~~powershell
cd backend
$env:ConnectionStrings__DefaultConnection = "Host=localhost;Port=5432;Database=course_profile_app;Username=postgres;Password=ВАШ_ПАРОЛЬ"
$env:Jwt__Key = "СЛУЧАЙНЫЙ_СЕКРЕТ_НЕ_МЕНЕЕ_32_БАЙТ"
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update
dotnet run
~~~

В Bash:

~~~bash
cd backend
export ConnectionStrings__DefaultConnection='Host=localhost;Port=5432;Database=course_profile_app;Username=postgres;Password=ВАШ_ПАРОЛЬ'
export Jwt__Key='СЛУЧАЙНЫЙ_СЕКРЕТ_НЕ_МЕНЕЕ_32_БАЙТ'
dotnet restore
dotnet tool install --global dotnet-ef --version 8.0.11
dotnet ef database update
dotnet run
~~~

Вместо переменных окружения можно использовать локальный appsettings.Development.json, скопировав пример из appsettings.Development.json.example. Не добавляйте заполненный локальный файл в Git.

Backend запускается на http://localhost:5000.

Swagger доступен по http://localhost:5000/swagger.

Проверка процесса: http://localhost:5000/health.

Проверка доступности PostgreSQL: http://localhost:5000/ready.

## 3. Настройка frontend
Во втором терминале:

~~~powershell
cd frontend
copy .env.example .env
~~~

Затем в том же каталоге frontend выполните:

~~~bash
npm install
npm run dev
~~~

Откройте http://localhost:5173.

## 4. Учебные аккаунты
| Логин | Пароль | Роль |
|---|---|---|
| andrey.student | Student123! | Student |
| ivan.reviewer | Reviewer123! | Reviewer |
| maria.manager | Manager123! | Manager |

Учётные данные предназначены только для локального учебного стенда.

## 5. Документация
- Каталог отчётов ЛР1–ЛР13 и проектных материалов: docs/README.md.
- Техническое задание ЛР1: docs/lab-01-requirements.md.
- Сквозной чеклист и контрольный SQL: docs/acceptance-check.md.
- Чеклист предзащиты и план демо: docs/predefense-check.md.
- Шаблон пояснительной записки: docs/kursovaya-zapiska.md.
- Известные ограничения и открытые несоответствия: docs/known-defects.md.
- Матрица ролей: docs/role-matrix.md.
