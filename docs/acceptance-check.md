# Сквозная проверка и критерии приёмки (ЛР12–ЛР13)

Проверка проводится на одном экземпляре записи, созданном через UI. Не подменяйте данные моками или отдельным запросом Swagger. Фактические значения заносите после запуска стенда; пустые поля не являются доказательством прохождения.

## Подготовка стенда
- [ ] PostgreSQL запущен.
- [ ] Backend зависимости восстановлены, миграции применены.
- [ ] GET http://localhost:5000/health возвращает 200 (процесс запущен).
- [ ] GET http://localhost:5000/ready возвращает 200 (PostgreSQL доступен).
- [ ] Frontend работает на http://localhost:5173.
- [ ] В frontend/.env задано VITE_USE_MOCK=false и VITE_API_BASE_URL=http://localhost:5000.
- [ ] Открыта вкладка DevTools → Network.

## Три обязательных критерия
| Критерий | Дано | Когда | Тогда | Где фиксировать факт |
|---|---|---|---|---|
| Создать | Student вошёл в систему | Заполнил форму и отправил её | POST возвращает 201, создана запись со статусом New | UI, Network → Response, SQL |
| Назначить | Существует запись New | Manager выбрал Reviewer и подтвердил назначение | assigneeUserId сохранён, статус остался New | UI, PATCH /assignee, SQL |
| В работу | Назначенный Reviewer вошёл | Перевёл эту же запись в InProgress | PATCH возвращает 200, статус изменён | UI, PATCH /status, SQL |

## Сквозной сценарий
1. [ ] Войти как andrey.student и создать активность через форму UI.
2. [ ] Записать серверные значения: id = ______, number = ______.
3. [ ] В Network проверить POST /api/tickets, статус 201 и тот же id в Response.
4. [ ] Выйти и войти как maria.manager.
5. [ ] Для записи с записанным id назначить ivan.reviewer.
6. [ ] Убедиться, что назначение сохранилось, а статус остался New.
7. [ ] Выйти и войти как ivan.reviewer.
8. [ ] Для этой же записи выполнить переход New → InProgress.
9. [ ] Проверить PATCH /api/tickets/{id}/status, ответ 200 и значение InProgress.
10. [ ] Выполнить SQL-запрос ниже и сверить тот же id, номер, статус и assignee_user_id.
11. [ ] Перезапустить backend, обновить список и убедиться, что запись не исчезла.

## Безопасность
- [ ] POST /api/tickets без действующей HttpOnly cookie возвращает 401.
- [ ] Запрос изменения статуса от пользователя с ролью Student/Manager возвращает 403.
- [ ] PATCH /api/tickets/{id}/status от Reviewer, который не назначен на эту запись, возвращает 403.

Последний пункт требует двух разных пользователей с ролью Reviewer: одного назначенного и одного постороннего. В текущем db/seed.sql указан только один Reviewer (ivan.reviewer), поэтому полноценную проверку «чужой записи» нельзя считать выполненной до подготовки второго тестового Reviewer. Не подменяйте её проверкой 403 из-за неверной роли.

## Контрольный SQL
~~~sql
SELECT
    a.id,
    a.number,
    a.title,
    a.status,
    a.created_by_user_id,
    a.assignee_user_id,
    creator.login AS created_by,
    reviewer.login AS assigned_to
FROM activities AS a
JOIN users AS creator ON creator.id = a.created_by_user_id
LEFT JOIN users AS reviewer ON reviewer.id = a.assignee_user_id
WHERE a.id = <ID_ИЗ_UI>;
~~~

## Фактический результат
| Проверка | Фактическое значение |
|---|---|
| UI | id: ______ / number: ______ |
| Network, POST | HTTP: ______ / id: ______ |
| Network, PATCH assignee | HTTP: ______ / assignee_user_id: ______ |
| Network, PATCH status | HTTP: ______ / status: ______ |
| PostgreSQL | id: ______ / number: ______ / status: ______ |
| POST без cookie | HTTP: ______ |
| Чужая запись | HTTP: ______ / тестовые пользователи: ______ |
| После рестарта API | запись найдена: да / нет |
