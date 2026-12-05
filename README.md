# Event API

REST API сервис для управления мероприятиями и бронированиями.
Проект реализован на ASP.NET Core Web API.
Данные хранятся в PostgreSQL.

## Структура проекта

* `EventApi.Domain` - сущности и доменные исключения.
* `EventApi.Application` - сервисы, интерфейсы, DTO, фоновый обработчик броней.
* `EventApi.Infrastructure` - работа с базой данных, репозитории, транзакции и миграции EF Core.
* `EventApi.Middleware` - глобальный обработчик исключений и времени ответа.
* `EventApi.Web` - контроллеры и `Program.cs` с подключением зависимостей.

## Запуск проекта

Для запуска требуется:
* .NET 10 SDK или выше
* PostgreSQL 17 или выше.

1. Клонируйте репозиторий:

```bash
git clone https://github.com/dpqb658/EventApi.git
```

2. Перейдите в директорию проекта:

```bash
cd EventApi
```

3. Настройте подключение к PostgreSQL в `EventApi.Web/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=eventapi;Username=postgres"
  }
}
```

При необходимости измените хост, порт, имя базы данных, имя пользователя и пароль.
Пароль можно указать:

* Локально через user secrets в Dev среде:

```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=eventapi;Username=postgres;Password=<пароль>" --project EventApi.Web
```

* Через окружение, CI/CD или vault с помощью переменной `ConnectionStrings__DefaultConnection`:

```bash
export ConnectionStrings__DefaultConnection="Host=<хост>;Port=5432;Database=eventapi;Username=postgres;Password=<пароль>"
```

База данных и схемы `eventapi` создаются и применяются через миграции EF Core при каждом запуске приложения через `Migrate()`.

4. Восстановите зависимости:

```bash
dotnet restore
```

5. Соберите проект:

```bash
dotnet build
```

6. Запустите приложение:

```bash
dotnet run --project EventApi.Web
```

После запуска Swagger доступен по адресу:

```text
http://localhost:5232/swagger
https://localhost:7128/swagger
```

## Запуск тестов

Для запуска требуется xUnit и Docker.
Юнит-тесты `EventApi.Tests` используют EF Core InMemory-провайдер.
Для каждого теста создаётся уникальная InMemory-база, поэтому тесты не влияют друг на друга.

Интеграционные тесты `EventApi.IntegrationTests` используют PostgreSQL в Docker через Testcontainers.
Запускается один контейнер PostgreSQL на все тесты, а база данных очищается с помощью `TRUNCATE TABLE` перед каждым тестом.

1. Запустите в директории проекта:

```bash
dotnet test
```

## API Мероприятия

### Модель Event

Структура:

* Уникальный идентификатор `Id` генерируется автоматически;
* Заголовок `Title` обязателен для заполнения;
* Описание `Description`;
* Дата начала `StartAt` обязателен для заполнения;
* Дата завершения `EndAt` обязателен для заполнения;
* Общее количество мест `TotalSeats` обязателен для заполнения;
* Количество свободных мест `AvailableSeats` при создании равен TotalSeats;

### GET /events

Получить список мероприятий.

Query-параметры:

* Заголовок `Title` регистронезависимый, ищет по частичному совпадению;
* Дата начала `From` не раньше указанной даты;
* Дата окончания `To` не позже указанной даты;
* Номер страницы `Page` начинается с 1;
* Количество элементов на странице `PageSize`;

Все переданные фильтры применяются одновременно по логике И.

Примеры:

```text
GET /events
GET /events?title=Мероприятие
GET /events?from=2026-09-01
GET /events?to=2026-09-30
GET /events?title=Мероприятие&from=2026-09-01&to=2026-09-30
GET /events?page=2&pageSize=5
GET /events?title=Мероприятие&page=2&pageSize=5
```

Пример ответа:

```json
{
  "items": [
    {
        "id": "9eb37363-3a96-4a87-9388-d0c819c4b4af",
        "title": "Заголовок мероприятия",
        "description": "Описание мероприятия",
        "startAt": "2026-09-15T10:00:00Z",
        "endAt": "2026-09-15T12:00:00Z",
        "totalSeats": 3,
        "availableSeats": 3
    }
  ],
  "page": 1,
  "pageSize": 10,
  "totalCount": 18,
  "totalPages": 2
}
```

### GET /events/{id}

Получить мероприятие по идентификатору.

Пример:

```text
GET /events/9eb37363-3a96-4a87-9388-d0c819c4b4af
```

Если мероприятие найдено:

```text
200 OK
```

Если мероприятие отсутствует:

```text
404 Not Found
```

### POST /events

Создаёт новое мероприятие.
Id мероприятия генерируется автоматически.

Пример:

```json
{
    "title": "Заголовок мероприятия",
    "description": "Описание мероприятия",
    "startAt": "2026-09-15T10:00:00Z",
    "endAt": "2026-09-15T12:00:00Z",
    "totalSeats": 3
}
```

При успешном создании:

```text
201 Created
```

### PUT /events/{id}

Полностью обновляет существующее мероприятие.

Пример:

```text
PUT /events/9eb37363-3a96-4a87-9388-d0c819c4b4af
```

Тело запроса:

```json
{
    "title": "Заголовок мероприятия",
    "description": "Описание мероприятия",
    "startAt": "2026-09-15T11:00:00Z",
    "endAt": "2026-09-15T13:00:00Z"
}
```

При успешном обновлении:

```text
200 OK
```

Если мероприятие отсутствует:

```text
404 Not Found
```

### DELETE /events/{id}

Удаляет мероприятие и каскадно связанные с ним брони.

Пример:

```text
DELETE /events/9eb37363-3a96-4a87-9388-d0c819c4b4af
```

При успешном удалении:

```text
204 No Content
```

Если мероприятие отсутствует:

```text
404 Not Found
```

## API Бронирования

### Модель Booking

Структура:

* Уникальный идентификатор `Id` генерируется автоматически;
* Идентификатор мероприятия `EventId` обязателен для заполнения;
* Текущий статус `Status` при создании `Pending`;
* Дата и время создания `CreatedAt` заполняется автоматически при создании;
* Дата и время обработки `ProcessedAt` заполняется при изменении статуса;

Статусы бронирования:

* `Pending` - бронь создана, ожидает обработки;
* `Confirmed` - бронь подтверждена;
* `Rejected` - бронь отклонена;

### POST /events/{id}/book

Создаёт бронь для мероприятия.
Id брони генерируется автоматически.

Пример:

```text
POST /events/9eb37363-3a96-4a87-9388-d0c819c4b4af/book
```

При успешном создании:

```text
202 Accepted
```

Если мероприятие отсутствует:

```text
404 Not Found
```

Если свободных мест нет:

```text
409 No available seats
```

### GET /bookings/{id}

Возвращает текущее состояние брони.

Пример:

```text
GET /bookings/cb1a45a0-d889-41cb-8115-8a98b74aec68
```

Если бронь найдена:

```text
200 OK
```

Если бронь отсутствует:

```text
404 Not Found
```

Пример ответа:

```json
{
  "id": "cb1a45a0-d889-41cb-8115-8a98b74aec68",
  "eventId": "9eb37363-3a96-4a87-9388-d0c819c4b4af",
  "status": 0,
  "createdAt": "2026-10-04T21:00:00Z",
  "processedAt": null
}
```

## Сервис для параллельной обработки бронирований в фоне

Для обработки используется сервис `BookingProcessingService`, унаследованный от `BackgroundService`.

Фоновый сервис каждые 10 секунд проверяет очередь на наличие бронирований со статусом `Pending`.
Каждая запись обрабатывается 2 секунды, после обработки бронь переводится в статус `Confirmed` или `Rejected`, а `ProcessedAt` заполняется текущей датой и временем.
Обработка записей выполняется через `Task.WhenAll`, а `SemaphoreSlim` ограничивает число одновременно выполняемых операций значением `MaxConcurrentBookings` (8) записей.
Метод `EventRepository.ReserveSeatsAsync()` атомарно уменьшает число свободных мест на уровне БД с проверкой условия в SQL запросе, а `EventRepository.ReleaseSeatsAsync()` увеличивает при ошибке или отмене.

## Сценарий использования

1. Создаём мероприятие через `POST /events`.
2. Создаём бронь этому мероприятию через `POST /events/{id}/book`.
3. Получаем ответ, что бронь добавлена в очередь обработки со статусом `Pending`.
4. Проверяем статус через пару секунд `GET /bookings/{bookingId}` статус уже будет `Confirmed`, если есть свободные места, или `Rejected`, если мест нет, а `ProcessedAt` заполнен.

### Проверка овербукинга

1. Создаём мероприятие через `POST /events` на 5 мест.
2. Меняем `EVENT_ID` в примере запроса на `Id` полученный при создании.
3. Создаём брони через curl & xargs.
4. Получаем ответ, что 5 броней подтверждено, а остальные 15 отклонены с кодом ошибки `409 No available seats` и `AvailableSeats` равен `0`.

```bash
BASE_URL="https://localhost:7128"
EVENT_ID="9eb37363-3a96-4a87-9388-d0c819c4b4af"

export BASE_URL EVENT_ID

seq 1 20 | xargs -P 20 -I {} sh -c '
  code=$(curl -ksS -o "/tmp/booking-{}.json" -w "%{http_code}" \
    -X POST "$BASE_URL/events/$EVENT_ID/book" \
    -H "Content-Type: application/json")
  echo "$code"
' | sort | uniq -c
```

## Обработка ошибок

Все необработанные ошибки обрабатываются в `GlobalExceptionHandlingMiddleware`.

Ответ имеет единый JSON-формат:

```json
{
  "type": "/problems/not-found",
  "title": "Ресурс не найден.",
  "status": 404,
  "detail": "Мероприятие с идентификатором «...» не найдено.",
  "instance": "/events/9eb37363-3a96-4a87-9388-d0c819c4b4af"
}
```

Используемые статусы:

* `400 Bad Request` - Ошибка валидации;
* `404 Not Found` - Мероприятие или бронь не найдена;
* `409 No available seats` - Отсутствуют свободные места.
* `500 Internal Server Error` - Непредвиденная ошибка.

## Валидация

Для создания и обновления мероприятия выполняются следующие проверки:

* Заголовок `Title` обязателен для заполнения и длина не должна превышать 250 символов;
* Описание `Description` длина не должна превышать 2000 символов;
* Дата начала `StartAt` обязательна для заполнения;
* Дата завершения `EndAt` обязательна для заполнения;
* Дата завершения `EndAt` должна быть позднее `StartAt`;
* Общее количество мест `TotalSeats` должен быть больше 0;

Для пагинации:

* Номер страницы `Page` должен быть больше 0;
* Количество элементов на странице `PageSize` должен находиться в диапазоне от 1 до 100.

## Хранение данных

В проекте используется Entity Framework Core с провайдером Npgsql для PostgreSQL:

* Контекст `AppDbContext` (`EventApi.Infrastructure/DataAccess`) содержит наборы `Events` и `Bookings`;
* Мероприятия хранятся в таблице `events`, а бронирования в таблице `bookings`;
* Миграции для БД находятся в директории `EventApi.Infrastructure/DataAccess/Migrations`;

Для управления миграциями используется утилита `dotnet ef`, команды выполняются из корня проекта.

Создать миграцию:

```bash
dotnet ef migrations add <Название миграции> --project EventApi.Infrastructure --startup-project EventApi.Web
```

Применить миграции:

```bash
dotnet ef database update --project EventApi.Infrastructure --startup-project EventApi.Web
```
