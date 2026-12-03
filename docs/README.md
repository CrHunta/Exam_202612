# Exam202612

Веб-приложение на **ASP.NET Core MVC (C#)**, демонстрирующее работу с репозиторием и импорт данных пользователей из CSV-файла. Решение состоит из двух проектов: библиотеки-ядра и MVC-приложения.

## Содержание

- [Exam202612](#exam202612)
  - [Содержание](#содержание)
  - [Возможности](#возможности)
  - [Технологический стек](#технологический-стек)
  - [Структура решения](#структура-решения)
  - [Архитектура](#архитектура)
    - [1. `libExam202612` (ядро, бизнес-логика)](#1-libexam202612-ядро-бизнес-логика)
    - [2. `Exam202612.Web` (веб-слой)](#2-exam202612web-веб-слой)
  - [Использование](#использование)
    - [Запуск приложения](#запуск-приложения)
    - [Импорт через UI](#импорт-через-ui)
    - [Пример CSV-формата](#пример-csv-формата)
  - [Примечания](#примечания)

## Возможности

- **Список пользователей** — таблица с изображением, ФИО, логином и ролью.
- **Фильтр по ролям** — клиентская фильтрация строк таблицы через выпадающий список.
- **Импорт из CSV** — загрузка данных пользователей из CSV-файла через форму (multipart upload).
- **Автозагрузка данных** — при старте приложения автоматически импортируются все CSV-файлы из папки `wwwroot/uploads`.
- **In-memory репозиторий** — хранение данных в памяти (singleton) до остановки приложения.
- **Реализация паттерна Repository** — обобщённый репозиторий + специализированный `IUserRepository`.
- **Обработка ошибок** — отдельная страница ошибки, `DataAnnotations`, поддержка `IHostedService`.

## Технологический стек

| Компонент | Версия / примечание |
|---|---|
| Язык | C# |
| Целевая платформа | .NET 9.0 (`net9.0`) |
| Фреймворк | ASP.NET Core MVC |
| UI | Bootstrap 5, jQuery |
| Хранение данных | In-memory (без СУБД) |
| Формат данных | CSV |
| Инструмент сборки | `dotnet CLI` (SDK 9.x) |

## Структура решения

```
Exam_202612/
├── Exam_202612.sln                  # Решение Visual Studio
└── src/
    ├── libExam202612/               # Библиотека-ядро (классы, репозиторий)
    │   ├── Models/
    │   │   └── User.cs              # Сущность пользователя
    │   └── Infrastructure/
    │       ├── IRepository.cs              # Обобщённый интерфейс репозитория
    │       ├── IRepositoryContainer.cs     # Контейнер репозиториев
    │       ├── RepositoryBase.cs           # Базовый in-memory репозиторий
    │       ├── IUserRepository.cs          # Специализированный интерфейс
    │       ├── UserRepository.cs           # Импорт CSV, выборка по роли
    │       └── RepositoryContainer.cs      # Контейнер + загрузка данных
    └── Exam202612.Web/              # MVC-приложение (веб-интерфейс)
        ├── Controllers/
        │   └── HomeController.cs      # Index, Upload, Privacy, Error
        ├── Services/
        │   └── DataInitializerService.cs # IHostedService — импорт при старте
        ├── Models/
        │   ├── UserViewModel.cs       # Модель представления пользователя
        │   └── UploadViewModel.cs     # Модель формы загрузки
        ├── Views/
        │   ├── Home/
        │   │   ├── Index.cshtml       # Таблица + фильтр по ролям
        │   │   └── Upload.cshtml      # Форма загрузки CSV
        │   └── Shared/                # _Layout, Error, Privacy
        ├── wwwroot/
        │   ├── css/, js/, images/     # Статика
        │   ├── lib/                   # Bootstrap, jQuery (vendor)
        │   └── uploads/               # CSV-файлы (Users_import.csv)
        ├── Program.cs                 # Точка входа, DI, пайплайн
        ├── appsettings.json           # Конфигурация (Development/Production)
        └── Exam202612.Web.csproj
```

## Архитектура

Приложение построено по классической трёхуровневой схеме внутри двух проектов.

### 1. `libExam202612` (ядро, бизнес-логика)

- **`Models/User`** — сущность: `Id`, `LastName`, `FirstName`, `Patronymic`, `Login`, `Role`.
- **`IRepository<T>`** — обобщённый контракт CRUD:
  `GetAllAsync`, `GetByIdAsync`, `AddAsync`, `UpdateAsync`, `RemoveAsync`.
- **`RepositoryBase<T>`** — базовая абстрактная реализация на `ObservableCollection<T>` (in-memory).
- **`IUserRepository`** — расширяет `IRepository<User>`, добавляет:
  - `GetByRoleAsync(string role)` — выборка пользователей по роли (без учёта регистра);
  - `ImportFromCsvAsync(string filePath)` — импорт данных из CSV-файла.
- **`UserRepository`** — реализация `IUserRepository`: парсинг CSV (учёт кавычек) и запись сущностей в память.
- **`RepositoryContainer`** — контейнер репозиториев; предоставляет доступ к `IUserRepository` и метод `ImportDataAsync` для загрузки данных из CSV.

### 2. `Exam202612.Web` (веб-слой)

- **`Program.cs`** — регистрация сервисов:
  - `IRepositoryContainer` регистрируется как **singleton** (данные живут в памяти до остановки приложения);
  - `DataInitializerService` — **IHostedService**, запускает импорт при старте;
  - лимит multipart-загрузки — 20 МБ.
- **`Services/DataInitializerService`** — при запуске приложения ищет `wwwroot/uploads/*.csv` и импортирует все найденные файлы.
- **`Controllers/HomeController`**:
  - `Index` — отображает таблицу пользователей с возможностью фильтрации по ролям (jQuery-скрипт фильтрует строки таблицы на клиенте);
  - `Upload` (GET/POST) — форма загрузки CSV-файла с валидацией (`IFormFile`, `DataAnnotations`);
  - `Privacy` и `Error` — стандартные страницы.
- **`Models/UserViewModel`** — представление пользователя: `Id`, `FullName` (ФИО), `Login`, `Role`, `ImageUrl`.
- **`Models/UploadViewModel`** — модель загрузки: `File` (`IFormFile`) с атрибутом `[Required]`.
- **`Views/Home/Index.cshtml`** — таблица пользователей + выпадающий список ролей (формируется динамически через `ViewBag.Roles`) + jQuery-скрипт фильтрации.
- **`Views/Home/Upload.cshtml`** — форма загрузки CSV с `multipart/form-data`, валидация ошибок через `ModelState`.
- **`wwwroot/uploads/Users_import.csv`** — пример CSV-файла для импорта.

## Использование

### Запуск приложения

```bash
dotnet run --project src/Exam202612.Web/Exam202612.Web.csproj
```

При первом запуске автоматически импортируются все CSV-файлы из `wwwroot/uploads`.

### Импорт через UI

1. Откройте страницу **Загрузка** (`/Home/Upload`).
2. Выберите CSV-файл и нажмите «Загрузить».
3. Данные будут добавлены в in-memory репозиторий.

### Пример CSV-формата

```
Id,LastName,FirstName,Patronymic,Login,Role
1,Ivanov,Ivan,Ivanovich,ivanov,User
2,Petrov,Petr,Petrovich,petrov,Admin
3,Sidorov,Alexey,Sidorovich,sidorov,User
```

## Примечания

- Роли загружаются из данных (без дублирования) и отображаются в выпадающем списке фильтра.
- Все операции с репозиторием асинхронные (`async/await`).
- При остановке приложения данные теряются (in-memory хранилище).

```