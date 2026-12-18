# LibrarySystem — ИС «Библиотека»

[![CI](https://github.com/RoxxxyS1703/LibrarySystem/actions/workflows/ci.yml/badge.svg)](https://github.com/RoxxxyS1703/LibrarySystem/actions/workflows/ci.yml)

Учебный проект по дисциплине «Коллективная разработка приложений» (Университет «Синергия»).
Автор: Симонян Роберт Арутюнович, группа ДБИБ-401бкс.

Информационная система библиотеки: каталог книг и экземпляров, читатели и читательские билеты,
выдача и возврат книг, продление, штрафы за просрочку, учётные записи пользователей.

## Стек

| Компонент | Выбор |
| --- | --- |
| Язык | C# 12 |
| Платформа | .NET 8 |
| Веб-API | ASP.NET Core Web API + Swagger |
| ORM / БД | Entity Framework Core 8 + SQLite (легко меняется на MS SQL Server) |
| Тесты | xUnit, Moq, coverlet |
| CI | GitHub Actions |
| IDE | Visual Studio 2022 / VS Code |

## Структура решения (многослойная архитектура)

```
LibrarySystem.sln
├── src/
│   ├── Library.DAL/        — слой доступа к данным: сущности, LibraryDbContext, IRepository<T>, Repository<T>, UnitOfWork
│   ├── Library.BLL/        — бизнес-логика: LoanService, FineCalculator, CatalogService, UserService, PasswordHasher
│   ├── Library.Api/        — REST API (контроллеры /user, /api/books, /api/loans), Swagger
│   └── Lab2.Interfaces/    — ЛР2, часть 1: задачи на интерфейсы C#
├── tests/Library.Tests/    — модульные (xUnit + Moq) и интеграционные (SQLite in-memory) тесты
├── docs/                   — диаграммы (ER, UML, IDEF0) и их исходники PlantUML
├── scripts/api-demo.sh     — проверка REST API запросами curl
└── .github/workflows/ci.yml — сборка, тесты и покрытие при каждом push и pull request
```

Зависимости: `Library.Api → Library.BLL → Library.DAL → БД`.

## Запуск

```bash
dotnet build
dotnet run --project src/Library.Api          # http://localhost:5080/swagger
dotnet run --project src/Lab2.Interfaces      # консольная демонстрация интерфейсов
bash scripts/api-demo.sh                       # CRUD /user через curl (API должен быть запущен)
```

## Тесты и покрытие

```bash
dotnet test tests/Library.Tests /p:CollectCoverage=true "/p:Include=[Library.BLL]*" /p:Threshold=100
```

80 тестов (модульные xUnit + Moq, интеграционные на SQLite, тест производительности), покрытие слоя бизнес-логики `Library.BLL` — 100% по строкам, ветвям и методам.
Порог 100% проверяется в CI: если покрытие упадёт, сборка станет красной.

## REST API пользователей (ЛР2, часть 3)

| Метод | URL | Действие | Ответ |
| --- | --- | --- | --- |
| POST | /user | создать (`{"Login": "...", "PassHash": "..."}`) | 201 / 400 / 409 |
| GET | /user/{id} | получить | 200 / 404 |
| GET | /user | список | 200 |
| PUT | /user/{id} | изменить | 200 / 400 / 404 / 409 |
| DELETE | /user/{id} | удалить | 204 / 404 |

## Лабораторные работы

| ЛР | Тема | Где в репозитории |
| --- | --- | --- |
| 1 | Структура проекта ИС | `src/Library.DAL`, `src/Library.BLL`, `src/Library.Api`, `docs/er.png`, `docs/components.png`, `docs/usecase.png` |
| 2 | Интерфейсы, «Репозиторий», JSON | `src/Lab2.Interfaces`, `src/Library.DAL/IRepository.cs`, `src/Library.DAL/Repository.cs`, `src/Library.Api/Controllers/UsersController.cs` |
| 3 | IDEF0 и UML/ER | `docs/idef0_*.png`, `docs/classes_*.png` |
| 4 | Рефакторинг, модульные тесты, покрытие, CI | `src/Library.BLL/CatalogService.cs`, `tests/Library.Tests`, `.github/workflows/ci.yml` |
