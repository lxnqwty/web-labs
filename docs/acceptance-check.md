# Сквозная проверка ЛР12

Проверка проводится на одном экземпляре записи. Не подменяйте данные моками или отдельным запросом Swagger.

## Подготовка

- [ ] PostgreSQL запущен, миграции применены.
- [ ] Backend отвечает на http://localhost:5000/health и /ready.
- [ ] Frontend работает на http://localhost:5173.
- [ ] В frontend/.env задано VITE_USE_MOCK=false.
- [ ] Открыта вкладка DevTools → Network.

## Сквозной сценарий

1. [ ] Войти как andrey.student и создать активность через форму UI.
2. [ ] Записать значения, назначенные сервером: id = ______, number = ______.
3. [ ] В Network проверить POST /api/tickets, статус 201 и тот же id в Response.
4. [ ] Выйти и войти как maria.manager.
5. [ ] Для записи с записанным id выбрать Ивана Петрова и нажать «Назначить».
6. [ ] Убедиться, что назначение сохранилось, а статус остался New.
7. [ ] Выйти и войти как ivan.reviewer.
8. [ ] Для этой же записи нажать «Взять в работу».
9. [ ] Проверить PATCH /api/tickets/{id}/status, ответ 200 и значение InProgress.
10. [ ] Выполнить SQL-запрос ниже и сверить тот же id, номер, статус и assignee_user_id.
11. [ ] Перезапустить backend, обновить список и убедиться, что запись не исчезла.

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

## Результат

| Где проверено | Фактическое значение |
|---|---|
| UI | id: ______ / number: ______ |
| Network, POST | HTTP: ______ / id: ______ |
| Network, PATCH assignee | HTTP: ______ / assignee_user_id: ______ |
| Network, PATCH status | HTTP: ______ / status: ______ |
| PostgreSQL | id: ______ / number: ______ / status: ______ |
| После рестарта API | запись найдена: да / нет |

Заполняйте фактическими значениями после локального запуска. Не отмечайте пункты выполненными только по наличию кода.
