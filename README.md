# MVC Website

![build](https://github.com/EmirYetimoglu/MVC-website/actions/workflows/build.yml/badge.svg)

A multi-page website built with **ASP.NET Core MVC** and **Entity Framework Core** while learning the MVC pattern.
Each section shows a different part of the framework: CRUD with a database, forms with server- and client-side
validation, search and filtering in SQL queries, and a little plain JavaScript.

![Home page](docs/home.png)

## What's inside

| Section | What it shows |
|---|---|
| **Departments** | Full CRUD (list, add, edit, delete) with EF Core, a shared form partial, a delete confirmation page and a duplicate-name check |
| **Volunteers** | Registration form with checkboxes, radio buttons and an enum dropdown; custom validation with `IValidatableObject` (minimum age, at least one skill); filter by availability |
| **Cars** | Strongly typed form with range checks and a model-year rule; list filtered by car type |
| **Inventory** | Hardware store stock list: search by name or item code (`EF.Functions.Like`), category filter, sorting and an in-stock filter, all done in the database query; low-stock badges and total stock value |
| **Job applications** | Application form with a custom `[MustBeTrue]` validation attribute (server and client side) for consent checkboxes, and a summary page after submitting |
| **JS tools** | Two client-side exercises: an age check and a day-of-week lookup (English and Turkish) |
| **Resume** | A simple resume page built with Razor and Bootstrap |

Every form uses anti-forgery tokens and `[Bind]` lists, so only the expected fields can be posted.

| Departments | Inventory search |
|---|---|
| ![Departments](docs/departments.png) | ![Inventory](docs/inventory.png) |

![Volunteer form with validation messages](docs/volunteer-form.png)

## Tech stack

- .NET 8, ASP.NET Core MVC, Razor views, tag helpers
- Entity Framework Core 8 with **SQLite** by default (no setup needed) or **SQL Server**
- Data annotations, `IValidatableObject`, a custom validation attribute with jQuery unobtrusive validation
- Bootstrap 5
- GitHub Actions build on every push

## Run it locally

Requirements: [.NET 8 SDK](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/EmirYetimoglu/MVC-website.git
cd MVC-website/MvcWebsite
dotnet run
```

Open the URL shown in the terminal (for example `https://localhost:7163`). On first run the app creates a
SQLite database file (`mvcwebsite.db`) and fills it with sample data.

### Use SQL Server instead

Set the provider and connection string, for example with user-secrets so nothing is stored in the repo:

```bash
dotnet user-secrets set "Database:Provider" "SqlServer"
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=(localdb)\\MSSQLLocalDB;Database=MvcWebsite;Trusted_Connection=True;TrustServerCertificate=True"
```

[`database/schema-sqlserver.sql`](database/schema-sqlserver.sql) has the same tables as plain SQL Server DDL,
plus a few example report queries (stock value per category, volunteers per availability, average desired salary).

## Project structure

```
MvcWebsite/
├── Controllers/      one controller per section
├── Data/             AppDbContext and sample data
├── Models/           entities and view models with validation rules
├── Validation/       MustBeTrueAttribute (server + client validation)
├── Views/            Razor views and shared layout
└── wwwroot/          CSS, JS and client libraries
database/             SQL Server schema and example queries
```

## Background

Started in 2024 as a course project (MIS462) and later reworked: upgraded from .NET 6 to .NET 8, merged the
database contexts into one, moved settings out of the code, fixed the broken forms and routes, and added
validation, search and filtering, and a cleaner layout.
