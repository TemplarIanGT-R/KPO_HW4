# VyshMarket — KPO HW4 (Асинхронное межсервисное взаимодействие)

Микросервисное приложение интернет-магазина «ВышМаркет» на **.NET 10** и **PostgreSQL**.

## Архитектура

Решение разделено на два независимых микросервиса без перекрёстных ссылок между ними (общие контракты событий вынесены в проект `Event`):

* **OrdersService** (порт `5001`):
  * `POST /orders` — создание заказа (статус `New`) и атомарная запись события `PaymentRequestedEvent` в таблицу `OutboxMessages`.
  * `GET /orders/{id}` — получение статуса заказа.
  * `GET /orders?userId={guid}` — список заказов пользователя.
* **PaymentService** (порт `5002`):
  * `POST /payments/accounts` — создание счёта пользователя.
  * `POST /payments/accounts/deposit` — пополнение баланса.
  * `GET /payments/accounts/{userId}` — просмотр баланса.

## Отказоустойчивость и паттерны

1. **Transactional Outbox (OrdersService):**
   * При создании заказа в рамках одной транзакции БД сохраняются сущность `Order` и сообщение `OutboxMessage` (событие `PaymentRequestedEvent`).
   * Таблица `InboxMessages` в `OrdersService` не используется, так как смена статуса заказа (`New -> Finished / Cancelled`) идемпотентна.
2. **Transactional Inbox + Outbox (PaymentService):**
   * При обработке `PaymentRequestedEvent` сначала проверяется уникальность `MessageId` в `InboxMessages`, что обеспечивает семантику **effectively exactly once** при дублировании сообщений.
   * В рамках одной транзакции выполняется списание средств (при наличии счёта и достаточного баланса), запись результата `PaymentResultEvent` в `OutboxMessages` и отметка `ProcessedAt` в `InboxMessages`.

## Запуск

```bash
docker compose up --build
```
