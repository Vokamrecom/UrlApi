# UrlShortener - Сервис сокращения URL

Веб-приложение для сокращения URL, разработанное на ASP.NET Core 10.0 с использованием MySQL/MariaDB.

## Быстрый старт

### Использование Docker (1ый шаг для докера иначе начинать со второго шага)

1. **Запустите MySQL через Docker**

   ```bash
   docker-compose up -d
   ```

   Это создаст контейнер MySQL с предустановленной базой данных `UrlShortenerDb`.

2. **Настройте строку подключения**

   Откройте файл `src/UrlShortener/appsettings.json` - строка подключения уже настроена для Docker:

   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Server=localhost;Database=UrlShortenerDb;User=urluser;Password=urlpassword;Port=3306;"
   }
   ```

   Если вы используете локальную установку MySQL, измените параметры подключения на свои.

3. **Запустите приложение**

При первом запуске база данных будет создана автоматически с применением миграций.

## Работа с базой данных через Docker

### Способ 1: Подключение через командную строку внутри контейнера

```bash
# Подключиться к MySQL контейнеру
docker exec -it urlshortener-mysql mysql -u urluser -purlpassword UrlShortenerDb

# После подключения можно выполнять SQL запросы:
SELECT * FROM ShortUrls;
SELECT * FROM ShortUrls WHERE ClickCount > 10;
SELECT OriginalUrl, ShortCode, ClickCount FROM ShortUrls ORDER BY CreatedAt DESC;
```

### Способ 2: Выполнение одной команды без интерактивного режима

```bash
# Выполнить SELECT запрос напрямую
docker exec -it urlshortener-mysql mysql -u urluser -purlpassword UrlShortenerDb -e "SELECT * FROM ShortUrls;"

```
