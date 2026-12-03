# Экзаменационное задание

## 1. Цель задания

Разработать веб-приложение для управления списком пользователей с возможностью импорта данных из CSV-файлов. Приложение должно демонстрировать навыки разделения на слои (библиотека классов и веб-проект), реализации паттерна Repository, работы с in-memory хранилищем, использования `IHostedService` для фоновой инициализации и клиентской фильтрации данных.

## 2. Технологический стек

* **Язык:** C#
* **Платформа:** .NET 9.0 (`net9.0`)
* **Фреймворк:** ASP.NET Core MVC
* **UI/Клиент:** Bootstrap 5, jQuery
* **Хранение данных:** In-memory (без использования СУБД)
* **Формат обмена данными:** CSV

## 3. Структура решения

Решение (`.sln`) должно состоять из двух проектов:

- **`libExam202612`** (Библиотека классов / Ядро) — содержит доменные модели, контракты и реализации бизнес-логики.
- **`Exam202612.Web`** (ASP.NET Core MVC) — содержит контроллеры, представления, сервисы и конфигурацию.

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

Приложение построено по классической трёхуровневой схеме внутри двух проектов.

### 3.1. `libExam202612` (ядро, бизнес-логика)

- **`Models/User`** — сущность: `Id`, `LastName`, `FirstName`, `Patronymic`, `Login`, `Role`.
- **`IRepository<T>`** — обобщённый контракт CRUD:
  `GetAllAsync`, `GetByIdAsync`, `AddAsync`, `UpdateAsync`, `RemoveAsync`.
- **`RepositoryBase<T>`** — базовая абстрактная реализация на `ObservableCollection<T>` (in-memory).
- **`IUserRepository`** — расширяет `IRepository<User>`, добавляет:
  - `GetByRoleAsync(string role)` — выборка пользователей по роли (без учёта регистра);
  - `ImportFromCsvAsync(string filePath)` — импорт данных из CSV-файла.
- **`UserRepository`** — реализация `IUserRepository`: парсинг CSV (учёт кавычек) и запись сущностей в память.
- **`RepositoryContainer`** — контейнер репозиториев; предоставляет доступ к `IUserRepository` и метод `ImportDataAsync` для загрузки данных из CSV.

### 3.2. `Exam202612.Web` (веб-слой)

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

---

## 4. Требования к проекту «Ядро» (`libExam202612`)

### 4.1. Модели
* Создайте сущность **`User`** со следующими свойствами: `Id`, `LastName` (Фамилия), `FirstName` (Имя), `Patronymic` (Отчество), `Login` (Логин), `Role` (Роль).

### 4.2. Инфраструктура (Паттерн Repository)
* **`IRepository<T>`**: Обобщенный интерфейс с асинхронными методами CRUD (`GetAllAsync`, `GetByIdAsync`, `AddAsync`, `UpdateAsync`, `RemoveAsync`).
* **`RepositoryBase<T>`**: Абстрактный базовый класс, реализующий `IRepository<T>`. В качестве хранилища использовать `ObservableCollection<T>` (или аналогичную потокобезопасную коллекцию для in-memory хранения).
* **`IUserRepository`**: Специализированный интерфейс, наследующий `IRepository<User>`. Должен содержать методы:
  * `GetByRoleAsync(string role)` — выборка пользователей по роли (регистронезависимый поиск).
  * `ImportFromCsvAsync(string filePath)` — импорт данных из CSV-файла.
* **`UserRepository`**: Класс-наследник `RepositoryBase<User>` и реализация `IUserRepository`. Должен корректно парсить CSV-файлы (с учетом кавычек и разделителей) и записывать объекты в память.
* **`IRepositoryContainer` и `RepositoryContainer`**: Контейнер, предоставляющий доступ к экземплярам репозиториев и содержащий метод `ImportDataAsync` для пакетной загрузки данных.

---

## 5. Требования к веб-приложению (`Exam202612.Web`)

### 5.1. Конфигурация и DI (`Program.cs`)
* Зарегистрировать `IRepositoryContainer` в контейнере зависимостей как **Singleton** (данные должны сохраняться в памяти на протяжении всего времени работы приложения).
* Настроить лимит размера загружаемых файлов (multipart/form-data) до **20 МБ**.
* Подключить middleware для обработки ошибок и перенаправления на отдельную страницу `Error`.

### 5.2. Фоновые задачи (`IHostedService`)
* Реализовать сервис **`DataInitializerService`**, наследующий `IHostedService`.
* При старте приложения сервис должен автоматически сканировать директорию `wwwroot/uploads/` и импортировать все найденные там CSV-файлы в репозиторий.

### 5.3. Модели представления (ViewModels)
* **`UserViewModel`**: `Id`, `FullName` (ФИО одной строкой), `Login`, `Role`, `ImageUrl` (ссылка на аватар/изображение).
* **`UploadViewModel`**: Содержит свойство `File` типа `IFormFile` с обязательной валидацией `[Required]`.

### 5.4. Контроллер `HomeController`
* **`Index`**: Получает всех пользователей и уникальный список ролей, передает их в представление (список ролей через `ViewBag.Roles`).
* **`Upload` (GET/POST)**: Отображает форму загрузки и принимает CSV-файл. При POST-запросе файл сохраняется во временную или постоянную папку, после чего вызывается метод импорта репозитория. Обязательно использовать проверку `ModelState.IsValid`.
* **`Privacy`** и **`Error`**: Стандартные информационные страницы.

### 5.5. Представления (Razor Views)
* **`Index.cshtml`**:
  * Отображает таблицу пользователей (Изображение, ФИО, Логин, Роль).
  * Содержит выпадающий список (dropdown) для выбора роли.
* **Клиентская фильтрация**: с помощью jQuery реализовать скрытие/отображение строк таблицы в зависимости от выбранной роли в выпадающем списке без перезагрузки страницы.
* **`Upload.cshtml`**: Форма с атрибутом `enctype="multipart/form-data"`. Должна отображать ошибки валидации (например, если файл не выбран).

---

## 6. Требования к данным (CSV)
* В папке `wwwroot/uploads/` должен лежать тестовый файл `Users_import.csv`.
* **Формат CSV:**

  ```csv
  Id,LastName,FirstName,Patronymic,Login,Role
  1,Ivanov,Ivan,Ivanovich,ivanov,User
  2,Petrov,Petr,Petrovich,petrov,Admin
  3,Sidorov,Alexey,Sidorovich,sidorov,User
  ```

---

## 7. Критерии приемки (Checklist)
1. [ ] Решение компилируется и запускается с помощью `dotnet run`.
2. [ ] При первом запуске данные из `wwwroot/uploads/*.csv` автоматически загружаются в память.
3. [ ] На главной странице отображается таблица с пользователями.
4. [ ] Выпадающий список ролей формируется динамически из загруженных данных (без дубликатов).
5. [ ] Фильтрация таблицы по ролям работает на клиенте (jQuery) без обращения к серверу.
6. [ ] Форма загрузки файла принимает `.csv`, валидирует его наличие и корректно добавляет новых пользователей в общую таблицу.
7. [ ] Используется DI (Singleton для репозитория), асинхронность (`async/await`) во всех операциях ввода-вывода.
8. [ ] Данные теряются только после принудительной остановки приложения (in-memory).

---

