# Estimate Calculator API

Микросервис для расчёта смет на ремонтно-строительные работы. Выполняет один бизнес-процесс — расчёт стоимости материалов и работ по заданным параметрам, при необходимости учитывая доставку и курс валют.

## Назначение и целевая аудитория

Сервис предназначен для использования другими сервисами и веб-интерфейсом: frontend платформы, сервис хранения смет, сервис PDF-отчётов. Он не хранит данные пользователей и не выполняет аутентификацию — это задачи других микросервисов.

**Решаемая задача:** автоматизировать расчёт сметы, избавив мастера от ручного пересчёта в Excel и ошибок в формулах.

## Функции

| Метод | Маршрут | Назначение |
|---|---|---|
| `GET` | `/api/v1/Materials` | Справочник материалов (опционально фильтр `?category=`) |
| `GET` | `/api/v1/Materials/{id}` | Материал по идентификатору |
| `GET` | `/api/v1/WorkTypes` | Справочник типов работ |
| `POST` | `/api/v1/Estimate/calculate` | Расчёт сметы |

### Пример запроса на расчёт

```http
POST /api/v1/Estimate/calculate
Content-Type: application/json
```

```json
{
  "roomArea": 45.5,
  "workType": "tiling",
  "materialId": 1,
  "quantity": 120,
  "urgency": "high",
  "includeDelivery": true,
  "deliveryAddress": "г. Москва, ул. Ленина, д. 10",
  "targetCurrency": "RUB"
}
```

### Пример ответа

```json
{
  "materialsCost": 102000,
  "workCost": 27300,
  "urgencyCoefficient": 1.25,
  "deliveryCost": 2100,
  "deliveryAvailable": true,
  "currency": "RUB",
  "total": 164250,
  "details": {
    "workType": "tiling",
    "pricePerUnit": 600,
    "materialQuantity": 120,
    "materialUnitPrice": 850
  }
}
```

## Формулы расчёта

- **Стоимость материалов:** `materialsCost = quantity × material.BasePrice`
- **Стоимость работ:** `workCost = roomArea × workType.PricePerUnit`
- **Коэффициент срочности:** `low = 1.0`, `normal = 1.1`, `high = 1.25`
- **Доставка (заглушка):** `deliveryCost = 1500 + ceil(quantity / 100) × 300`
- **Курс валют (заглушка):** `RUB = 1`, `USD = 0.011`, `EUR = 0.010`
- **Итог:** `total = (materialsCost + workCost + deliveryCost) × urgencyCoefficient × rate`, округление до 2 знаков

Если внешний API доставки или валют недоступен (в текущей версии — заглушки), смета всё равно формируется, а в ответе выставляются флаги `deliveryAvailable: false` / `currencyFallback: true`.

## Архитектура и технологии

- **Язык / платформа:** C#, ASP.NET Core (.NET 11)
- **Документация API:** Swagger / Swashbuckle.AspNetCore 11.0.1
- **Хранилище:** справочники в памяти (in-memory), БД не используется
- **Контейнеризация:** Docker (`Dockerfile` в корне)
- **Структура:** `Controllers` (точки входа), `Services` (бизнес-логика), `Models` (DTO)

## Запуск локально

Требуется .NET SDK 11.

```bash
# восстановить зависимости
dotnet restore

# собрать
dotnet build

# запустить
dotnet run
```

После запуска Swagger доступен по адресу:
```
http://localhost:5030/swagger
```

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

Swagger на развёрнутом сервисе:
```
https://estimate-calculator-agores.msk1.amvera.tech/swagger
```

Сборка выполняется по `Dockerfile`, конфигурация — `amvera.yml`.

## Примеры использования

```bash
# получить справочник материалов
curl https://estimate-calculator-agores.msk1.amvera.tech/api/v1/Materials

# получить материал по id
curl https://estimate-calculator-agores.msk1.amvera.tech/api/v1/Materials/1

# получить типы работ
curl https://estimate-calculator-agores.msk1.amvera.tech/api/v1/WorkTypes

# рассчитать смету
curl -X POST https://estimate-calculator-agores.msk1.amvera.tech/api/v1/Estimate/calculate \
  -H "Content-Type: application/json" \
  -d '{"roomArea":45.5,"workType":"tiling","materialId":1,"quantity":120,"urgency":"high","includeDelivery":true,"deliveryAddress":"г. Москва","targetCurrency":"RUB"}'
```