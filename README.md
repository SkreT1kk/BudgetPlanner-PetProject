- Что делает: считает остаток бюджета, сохраняет расчёты и показывает историю за выбранный месяц.
- Стек: C#, ASP.NET Core Razor Pages, EF Core, SQLite.
- Как запустить: версию .NET возьми из TargetFramework в .csproj. Дальше укажи dotnet ef database update для создания локальной базы и dotnet run для запуска.

![Budget Planner: расчёт бюджета и история](docs/screenshot.png)

## REST API

В проекте реализован REST API на ASP.NET Core для управления записями бюджета. Данные хранятся в SQLite с использованием Entity Framework Core.

| Метод | Маршрут | Описание |
| --- | --- | --- |
| GET | `/api/budget` | Получение всех записей |
| GET | `/api/budget/{id}` | Получение записи по ID |
| POST | `/api/budget` | Создание записи |
| PUT | `/api/budget/{id}` | Обновление записи |
| DELETE | `/api/budget/{id}` | Удаление записи |

### Пример JSON для POST и PUT

```json
{
  "income": 5000,
  "expenses": 1000,
  "savings": 500,
  "foodExpenses": 200,
  "transportExpenses": 100
}
```

### Особенности реализации

- CRUD-операции через веб-интерфейс и REST API.
- Валидация входных данных с использованием DTO и Data Annotations.
- Внедрение зависимостей (Dependency Injection).
- Обработка HTTP-статусов: 200, 201, 204, 400 и 404.
- Сохранение изменений в базе данных SQLite.