| # | File and line | Problem | Category | Fix |
|---|---|---|---|---|
| 1 | src/Controllers/WeatherForecastController.cs (весь файл) | Залишковий код від шаблону Microsoft. | Зайвий код | Видалити файли WeatherForecastController.cs та WeatherForecast.cs |
| 2 | src/Controllers/PlacesController.cs | При редагуванні (PUT) немає перевірки, чи не передали порожній Guid у запиті. | Обробка помилок | Додати перевірку на Guid.Empty |
| 3 | src/Controllers/PlacesController.cs | У разі помилки валідації повертається просто рядок. Краще повертати об'єкт з описом помилки для фронтенду. | Зрозумілість | Повертати об'єкт `{ error = "..." }` |
| 4 | src/Controllers/PlacesController.cs | Логіка валідації розкидана по контролеру. | Зрозумілість | Винести перевірку в окремий метод/клас |
| 5 | src/Controllers/PlacesController.cs | Логіка сортування знаходиться прямо в контролері. | Зрозумілість | Винести сортування в `PlaceStore` |