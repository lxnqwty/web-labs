# Контракт REST API

Базовый адрес: http://localhost:5000. Формат обмена — JSON. Клиент Vue обращается к ASP.NET Core API, API работает с PostgreSQL через EF Core. Записи хранятся в таблице activities.

## Диагностика

- GET /health — liveness-проверка процесса, возвращает 200 OK и ok.
- GET /ready — readiness-проверка PostgreSQL; возвращает 200 OK при доступной БД и 503 Service Unavailable, если подключение невозможно.

## Аутентификация

| Метод и путь | Назначение | Успешный ответ | Ошибки |
|---|---|---|---|
| POST /api/auth/login | Вход по логину и паролю | 200 OK, сведения о пользователе; сервер устанавливает cookie | 401 |
| GET /api/auth/me | Получение текущего пользователя | 200 OK, сведения о пользователе | 401 |
| POST /api/auth/logout | Завершение сессии | 204 No Content; cookie удаляется | — |

Пример тела входа:

~~~json
{ "login": "andrey.student", "password": "Student123!" }
~~~

После успешного входа сервер устанавливает подписанную cookie `.WebLabs.Auth` с атрибутами HttpOnly и SameSite=Lax. В production при HTTPS cookie также получает атрибут Secure. Браузер автоматически отправляет cookie при запросах к API; клиентский код не может прочитать её содержимое.

Frontend использует `fetch(..., { credentials: 'include' })`. CORS разрешает credential-запросы только с локальных адресов Vue dev-сервера: `http://localhost:5173` и `http://127.0.0.1:5173`. JWT в sessionStorage и заголовок Authorization не используются. Идентификатор и роль берутся из claims подписанной cookie. Заголовок X-User-Id не используется и не является способом аутентификации.

## Ресурс активности

| Метод и путь | Доступ | Тело запроса | Успешный ответ | Основные ошибки |
|---|---|---|---|---|
| GET /api/tickets | Любой вошедший пользователь | — | 200 OK, массив | 401 |
| GET /api/tickets/{id} | Любой вошедший пользователь | — | 200 OK, одна запись | 401, 404 |
| GET /api/tickets/reviewers | Manager | — | 200 OK, список проверяющих | 401, 403 |
| POST /api/tickets | Student | title, categoryId, description | 201 Created, запись с id, number, status New | 400, 401, 403 |
| PATCH /api/tickets/{id}/assignee | Manager | assigneeUserId | 200 OK, обновлённая запись | 400, 401, 403, 404 |
| PATCH /api/tickets/{id}/status | Назначенный Reviewer | status | 200 OK, обновлённая запись | 400, 401, 403, 404, 409 |

Удаление не предусмотрено. Назначение исполнителя и смена статуса — отдельные операции.

## Создание

POST /api/tickets

~~~json
{
  "title": "Разработка командного веб-проекта",
  "categoryId": 3,
  "description": "Создание прототипа цифрового сервиса в рамках проектной деятельности."
}
~~~

Сервер сам создаёт id и number, устанавливает status New и assigneeUserId null. Клиент не может назначить эти поля при создании. Ограничения: title — 5–80 символов; description — 10–500 символов; categoryId — положительное целое число.

## Назначение исполнителя

Сначала Manager получает список пользователей с ролью Reviewer через GET /api/tickets/reviewers, затем отправляет:

~~~json
{ "assigneeUserId": 2 }
~~~

Сервер проверяет, что указанный пользователь существует и имеет роль Reviewer. Если запись находилась в статусе New, после назначения сервер автоматически переводит её в InProgress.

## Изменение статуса

Назначенный Reviewer отправляет PATCH /api/tickets/{id}/status:

~~~json
{ "status": "Closed" }
~~~

Допустимые переходы: New → InProgress; InProgress → Closed; New или InProgress → Cancelled. Изменять статус может только пользователь, чей id совпадает с assigneeUserId записи. Идентификатор берётся из claims подписанной HttpOnly cookie, а не из параметра клиента. Если запись не найдена, возвращается 404 Not Found; если исполнитель не назначен или переход недопустим — 409 Conflict; если запись назначена другому проверяющему — 403 Forbidden.

Ответ API включает categoryName, assigneeFullName, createdByUserId, createdByFullName и createdAt вместе с идентификаторами и основными полями активности.

## Словарь статусов

| Код | Подпись |
|---|---|
| New | Новая |
| InProgress | На проверке |
| Closed | Подтверждена |
| Cancelled | Отклонена |
