# Estimate Calculator API

Микросервис для расчёта смет на ремонтно-строительные работы. Выполняет один бизнес-процесс — расчёт стоимости материалов и работ по заданным параметрам, а также (опционально) запрашивает у сервиса **Work Planner Room (W)** время выполнения работ и добавляет его в смету.

## Назначение и целевая аудитория

Сервис предназначен для использования другими сервисами и веб-интерфейсом: frontend платформы «Отделка комнаты», сервис хранения смет, сервис PDF-отчётов. Он не хранит данные пользователей и не выполняет аутентификацию — это задачи других микросервисов.

**Решаемая задача:** автоматизировать расчёт сметы, избавив мастера от ручного пересчёта в Excel и ошибок в формулах; при необходимости — объединить стоимость с планом работ (время) от соседнего сервиса.

## Функции

| Метод | Маршрут | Назначение |
|---|---|---|
| `GET` | `/api/v1/Materials` | Справочник материалов (опционально фильтр `?category=`) |
| `GET` | `/api/v1/Materials/{id}` | Материал по идентификатору |
| `GET` | `/api/v1/WorkTypes` | Справочник типов работ |
| `POST` | `/api/v1/Estimate/calculate` | Расчёт сметы (опционально — с планом работ от W) |

## Интеграция с Work Planner Room (W)

Если в запросе `includePlan = true`, сервис вызывает W:

```
POST {Peers:WorkPlannerUrl}/api/v1/workplan/calculate
```

и получает `totalMinutes` (время работ). Результат добавляется в ответ E:

- `estimatedMinutes` — время работ в минутах;
- `laborCost` — стоимость работ с учётом времени (если задан `hourlyRate`);
- `planSource` — `"W"` (данные получены), `"fallback"` (W недоступен), `"not_requested"` (план не запрашивался).

При недоступности W смета всё равно формируется — с `planSource = "fallback"`, без падения сервиса.

### Пример запроса на расчёт с планом

```http
POST /api/v1/Estimate/calculate
Content-Type: application/json
```

```json
{
  "roomArea": 12,
  "workType": "tiling",
  "materialId": 1,
  "quantity": 13.2,
  "urgency": "low",
  "includePlan": true,
  "hourlyRate": 500
}
```

### Пример ответа (W доступен)

```json
{
  "materialsCost": 11220,
  "workCost": 7200,
  "urgencyCoefficient": 1.0,
  "estimatedMinutes": 432,
  "laborCost": 3600,
  "planSource": "W",
  "total": 22020,
  "details": {
    "workType": "tiling",
    "pricePerUnit": 600,
    "materialQuantity": 13.2,
    "materialUnitPrice": 850
  }
}
```

### Пример ответа (W недоступен)

```json
{
  "materialsCost": 11220,
  "workCost": 7200,
  "urgencyCoefficient": 1.0,
  "estimatedMinutes": null,
  "laborCost": null,
  "planSource": "fallback",
  "total": 18420,
  "details": { }
}
```

## Формулы расчёта

- **Стоимость материалов:** `materialsCost = quantity × material.BasePrice`
- **Стоимость работ:** `workCost = roomArea × workType.PricePerUnit`
- **Коэффициент срочности:** `low = 1.0`, `normal = 1.1`, `high = 1.25`
- **Стоимость работ по времени (опционально):** `laborCost = totalMinutes / 60 × hourlyRate`
- **Итог:** `total = (materialsCost + workCost) × urgencyCoefficient + laborCost` (если `laborCost` задан), округление до 2 знаков

## Архитектура и технологии

- **Язык / платформа:** C#, ASP.NET Core (.NET 11)
- **Документация API:** Swagger / Swashbuckle.AspNetCore 11.0.1
- **Хранилище:** справочники в памяти (in-memory), БД не используется
- **Интеграция:** `HttpClient` к W (`IWorkPlannerClient`), таймаут 5 с, обработка ошибок с `fallback`
- **Контейнеризация:** Docker (`Dockerfile` в корне)
- **Структура:** `Controllers` (точки входа), `Services` (бизнес-логика и клиент к W), `Models` (DTO)

## Конфигурация

`appsettings.json`:

```json
{
  "Peers": {
    "WorkPlannerUrl": "http://192.168.1.12:5042"
  }
}
```

В Amvera адрес W задаётся переменной окружения:

```
Peers__WorkPlannerUrl = https://<адрес W>.amvera.tech
```

## Запуск локально

Требуется .NET SDK 11.

```bash
dotnet restore
dotnet build
dotnet run --no-launch-profile --urls http://localhost:5030
```

Swagger: `http://localhost:5030/swagger`

> Если приложение слушает `http://0.0.0.0:5000` (из-за `PORT`/`app.Urls`), Swagger будет на `http://localhost:5000/swagger`. Чтобы задать порт 5030: `$env:PORT="5030"; dotnet run --no-launch-profile`.

## Запуск через Docker

```bash
docker build -t estimate-calculator .
docker run -p 8080:80 estimate-calculator
```

Swagger: `http://localhost:8080/swagger`

## Развёртывание

Сервис развёрнут в облаке Amvera:

```
https://estimate-calculator-agores.msk1.amvera.tech
```

Swagger:
```
https://estimate-calculator-agores.msk1.amvera.tech/swagger
```

Сборка — по `Dockerfile`, конфигурация — `amvera.yml`.

## Примеры использования

```bash
# справочник материалов
curl https://estimate-calculator-agores.msk1.amvera.tech/api/v1/Materials

# материал по id
curl https://estimate-calculator-agores.msk1.amvera.tech/api/v1/Materials/1

# типы работ
curl https://estimate-calculator-agores.msk1.amvera.tech/api/v1/WorkTypes

# расчёт сметы с планом работ
curl -X POST https://estimate-calculator-agores.msk1.amvera.tech/api/v1/Estimate/calculate \
  -H "Content-Type: application/json" \
  -d '{"roomArea":12,"workType":"tiling","materialId":1,"quantity":13.2,"urgency":"low","includePlan":true,"hourlyRate":500}'
```