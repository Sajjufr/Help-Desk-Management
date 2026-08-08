# Help Desk Ticket Management System

A complete Help Desk Ticket Management System built using ASP.NET Core Web API, ASP.NET Core MVC, Entity Framework Core, SQL Server, xUnit, and Moq.

## Technologies Used
- ASP.NET Core Web API (.NET 10.0)
- ASP.NET Core MVC
- Entity Framework Core
- SQL Server
- xUnit
- Moq

## Project Structure
```text
HelpDeskManagement/
├── HelpDesk.Api/          # ASP.NET Core Web API with EF Core & Repository Pattern
├── HelpDesk.Mvc/          # ASP.NET Core MVC Application (HttpClient service layer)
├── HelpDesk.Tests/        # xUnit Unit Test Project with Moq
├── HelpDeskManagement.sln # Visual Studio Solution File
├── README.md              # Project Documentation
└── .gitignore             # Git Ignore Configuration
```

## How to Run API
1. Navigate to the API directory:
   ```bash
   cd HelpDesk.Api
   ```
2. Apply EF Core database migrations:
   ```bash
   dotnet ef database update
   ```
3. Run the API project:
   ```bash
   dotnet run
   ```

## How to Run MVC
1. Navigate to the MVC directory:
   ```bash
   cd HelpDesk.Mvc
   ```
2. Ensure the Web API is running on `http://localhost:5000/`.
3. Run the MVC project:
   ```bash
   dotnet run
   ```

## How to Run Tests
1. Navigate to the root or `HelpDesk.Tests` directory:
   ```bash
   dotnet test HelpDesk.Tests/HelpDesk.Tests.csproj
   ```
