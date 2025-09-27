# Library-EF

Консольный проект на C# с использованием **Entity Framework Core** и **PostgreSQL**, демонстрирующий работу с базой данных для управления библиотекой.  
Реализованы CRUD операции, пагинация, транзакции и паттерн **Repository** для работы с книгами, авторами и жанрами.

---

## 📌 Функционал

- **CREATE** — добавление авторов, жанров и книг.  
- **READ** — вывод списка книг с информацией об авторе и жанре.  
- **UPDATE** — редактирование данных авторов, жанров и книг.  
- **DELETE** — удаление элементов из базы.  
- **Pagination** — выборка данных по страницам с сортировкой.  
- **Transaction** — атомарное выполнение нескольких операций с откатом при ошибке.  
- **Repository pattern** — централизованная работа с сущностями через универсальный репозиторий `LibraryRepository<T>`.

---

## 🛠️ Стек технологий

- **C# (.NET 8/7/6)**  
- **Entity Framework Core**  
- **PostgreSQL**  
- **Repository Pattern**  
- **LINQ**, **Transactions**, **AsNoTracking**, **Include**  

---

## ▶️ Запуск проекта

1. Клонируйте репозиторий:  
   ```bash
   git clone https://github.com/username/Library-EF.git ```
2. Настройте строку подключения в LibraryContextFactory:
   ```bash
   "Host=localhost;Port=5432;Database=LibraryDB;Username=postgres;Password=postgres"
    ```
3. Создайте миграции и обновите базу:
    ```bash
    dotnet ef migrations add InitialCreate
    dotnet ef database update
    ```
4. Запустите проект (F5 в Visual Studio) и используйте код для работы с базой.

