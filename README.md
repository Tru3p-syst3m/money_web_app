# MoneyApp

Fullstack веб-приложение для учета личных финансов: контроль доходов и расходов с регистрацией пользователей, JWT-аутентификацией и автоматическим пересчетом баланса.

## Демонстрация

**Главный экран (Дашборд)**
![Дашборд](screenshots/dashboard.png)

| Вход | Регистрация |
| :---: | :---: |
| ![Вход](screenshots/login.png) | ![Регистрация](screenshots/register.png) |

## Функционал

- **Аутентификация:** регистрация и вход по email и паролю, хеширование паролей (SHA-256), защита API-эндпоинтов и клиентских маршрутов через JWT-токены.
- **Учет транзакций:** создание записей о доходах и расходах с описанием и датой, удаление операций с автоматическим пересчетом баланса пользователя.
- **Фильтрация:** на стороне API реализована выборка транзакций за заданный временной период.

## Стек

**Backend:**
- C# / ASP.NET Core Web API
- Entity Framework Core + SQLite
- JWT Bearer Authentication

**Frontend:**
- React (Vite)
- React Router DOM
- Axios (interceptors для передачи токена и обработки 401 ответа)
- CSS3

## Структура репозитория

```text
money_web_app/
├── MoneyApp/                  # Backend (ASP.NET Core Web API)
│   ├── Controllers/           # API-контроллеры (Auth, Transaction, User)
│   ├── Data/                  # Контекст БД (BudgetDbContext)
│   ├── Models/                # Модели данных (User, Transaction)
│   └── Service/               # Сервисы бизнес-логики
├── money-app-frontend/        # Frontend (React + Vite)
│   └── src/
│       ├── components/        # Страницы и компоненты маршрутизации
│       └── services/          # Клиент для работы с API
└── screenshots/               # Скриншоты интерфейса
```

## Запуск локально

### 1. Клонирование
```bash
git clone https://github.com<ваш-ник>/money_web_app.git
cd money_web_app
```

### 2. Backend
1. Откройте решение `MoneyApp/MoneyApp.slnx` в Visual Studio.
2. Проверьте наличие параметров `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience` в `appsettings.json`.
3. Запустите проект (`F5` или `dotnet run` из директории `MoneyApp`). Сервер поднимется на `http://localhost:5210`, файл базы данных `budget.db` создастся автоматически при первом запросе.

### 3. Frontend
В отдельном терминале перейдите в папку фронтенда и запустите dev-сервер:
```bash
cd money-app-frontend
npm install
npm run dev
```
После сборки приложение откроется на локальном порту Vite (по умолчанию `http://localhost:5173`).

## API

| Метод | Эндпоинт | Описание | Авторизация |
| :--- | :--- | :--- | :--- |
| `POST` | `/api/auth/register` | Регистрация пользователя | Нет |
| `POST` | `/api/auth/login` | Вход и выдача JWT | Нет |
| `GET` | `/api/user/profile` | Данные текущего пользователя | Да |
| `GET` | `/api/user/balance` | Текущий баланс | Да |
| `GET` | `/api/transactions` | Список транзакций пользователя | Да |
| `POST` | `/api/transactions` | Добавление транзакции | Да |
| `DELETE` | `/api/transactions/{id}` | Удаление транзакции | Да |
| `GET` | `/api/transactions/period` | Транзакции за период (`startDate`, `endDate`) | Да |
