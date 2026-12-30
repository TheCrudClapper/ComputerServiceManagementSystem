![🖥️CSMS(1)](https://github.com/user-attachments/assets/dfaefc27-9a31-4a8a-b17e-831bf272c242)
___
<p align="center">
Computer Service Management System is an application that allows you to manage computer service on various fields. App made as semestral project from <b>Business Desktop Applications Development</b> Lecture.

<p align="center">
  <img src="https://github.com/VortexOoN/ComputerRepairService/blob/main/Readme/1.PNG">
</p>

## Features

Computer Service is a desktop application developed using WPF technology, following the MVVM design pattern and utilizing Entity Framework. The application allows managing a computer repair service, including:
- Adding, Modyfying, Deleting, Displaying of
  - Employees
  - Roles (like Technician etc)
  - Services
  - Parts
  - Part Categories
  - Ordering Parts
  - Suppliers
  - Repairs
  - Invoices
  - Schedules
  - Job Statuses
  - Feedbacks
- Generating Raports in card form from given period of time
- Sorting and Ordering on database in displaying views
- Input Data Validation
- Analyzing how service is performing in Dashboard like component

## Technologies
- 👨‍💻 C# main programming language
- 🖥️ WPF (Windows Presentation Foundation) user interface
- 🧱 MVVM (Model-View-ViewModel) application architecture
- 🛢️ SQLite database (EF Core Code First with migrations)

## Screenshots

<p align="center">
  <img src="https://github.com/VortexOoN/ComputerRepairService/blob/main/Readme/4.PNG">

  <img src="https://github.com/VortexOoN/ComputerRepairService/blob/main/Readme/2.PNG">

  <img src="https://github.com/VortexOoN/ComputerRepairService/blob/main/Readme/3.PNG">
  
</p>

## Project Structure (Clean Architecture)

The solution is split into four layered projects plus a test project:

| Project | Layer | Contents |
|---|---|---|
| `src/ComputerRepairService.Domain` | Domain | EF entities, enums — no external dependencies |
| `src/ComputerRepairService.Application` | Application | DTOs, business objects, service interfaces (`IRepository<T>`, `IUnitOfWork`), validation helpers, application services |
| `src/ComputerRepairService.Infrastructure` | Infrastructure | Code First `DatabaseContext`, EF migrations, SQLite repository/unit-of-work & DI configuration |
| `src/ComputerRepairService.Presentation` | Presentation | WPF views, view models, DI composition root, images/resources |
| `tests/ComputerRepairService.Tests` | Tests | xUnit tests for validation, filtering, cost calculations, stock adjustments and reports |

Dependency direction: `Presentation → Application → Domain`, with `Infrastructure` implementing the abstractions declared in `Application`. View models are created through `IViewModelFactory` with a DI scope per workspace; services receive `IUnitOfWork` instead of constructing `DbContext` directly.


## Installation and Setup
1. Clone Repo
````github
git clone https://github.com/VortexOoN/ComputerRepairService.git
````
2. Database (SQLite, Code First)

    - The database file is created automatically from EF Core migrations at `%LOCALAPPDATA%\ComputerRepairService\ComputerRepairShop.db`.
    - To create/update the database manually (local `dotnet-ef` tool is defined in `dotnet-tools.json`):
      ```
      dotnet tool restore
      dotnet tool run dotnet-ef database update --project src/ComputerRepairService.Infrastructure --startup-project src/ComputerRepairService.Presentation
      ```
    - To add a new migration after changing entities:
      ```
      dotnet tool run dotnet-ef migrations add <MigrationName> --project src/ComputerRepairService.Infrastructure --startup-project src/ComputerRepairService.Presentation
      ```
    - Default job statuses and roles are seeded by the migration.

3. Connection string

    - Adjust `ConnectionStrings:DefaultConnection` in `src/ComputerRepairService.Presentation/appsettings.json` (supports `%LOCALAPPDATA%` expansion or any SQLite `Data Source` path).

4. Build and run the solution (`ComputerRepairService.sln`), with `ComputerRepairService.Presentation` as the startup project.

5. Run tests with `dotnet test ComputerRepairService.sln`.

   - Now, you are all set up 😎

  
## Contributing

1. Fork the repository
2. Create a branch for your new feature
3. Commit changes with clear description of changes you've made
