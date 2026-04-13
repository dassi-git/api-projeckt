# Raffle Management System — Web API

A production-grade ASP.NET Core Web API for managing Chinese Auctions and Raffles end-to-end: donor onboarding, gift cataloguing, ticket purchasing, automated raffle execution, and winner notification via email.

---

## Table of Contents

- [Project Overview](#project-overview)
- [Key Features](#key-features)
- [Architecture](#architecture)
- [Tech Stack](#tech-stack)
- [Project Structure](#project-structure)
- [Getting Started](#getting-started)
- [API Documentation](#api-documentation)
- [Security](#security)
- [Code Quality](#code-quality)

---

## Project Overview

The Raffle Management System is a scalable, fully asynchronous REST API built on ASP.NET Core. It provides a complete backend for running Chinese Auction-style raffles, where participants purchase tickets for specific gifts and a winner is drawn automatically at raffle time.

The system handles the full lifecycle:

1. **Donors** register and contribute gifts to the raffle pool.
2. **Users** browse available gifts, purchase raffle tickets, and manage their cart.
3. **Managers** trigger the raffle, which selects a winner proportionally based on ticket count.
4. The **winner is notified automatically** via a transactional email.

---

## Key Features

### Full Async Architecture
Every layer — Controller, BLL, and DAL — is implemented with `async`/`await` throughout. No blocking calls exist in the request pipeline, ensuring the application scales efficiently under concurrent load.

### Strict Type Safety — Zero-Warning Build
The project enforces `<Nullable>enable</Nullable>` across the entire solution. All string properties are explicitly `required`, initialized, or marked nullable (`?`). The build produces **0 warnings and 0 errors**, enforced as a quality gate.

### Role-Based Authorization
Endpoints are protected with JWT Bearer authentication. Two roles are supported:
- `Customer` — can browse gifts and purchase tickets.
- `Manager` — can manage donors, gifts, trigger raffles, and view sales reports.

### Automated Raffle Engine
The raffle engine builds a weighted pool from confirmed ticket purchases and selects a winner using a cryptographically seeded random draw. It guards against double-draws and missing purchasers, throwing typed `BusinessException`s for all invalid states.

### Winner Email Notification
Upon raffle completion, the system automatically dispatches a winner notification email via SMTP (MailKit/MimeKit), with full error isolation so a mail failure never rolls back a successful raffle.

### Professional API Documentation
Every controller endpoint is annotated with XML `<summary>`, `<param>`, `<returns>`, and `<response>` tags. Swagger UI is served at `/swagger` and provides a fully interactive, self-documenting API explorer.

### Soft Delete
Donors, gifts, and users support soft deletion (`IsDeleted` flag) to preserve referential integrity and audit history without hard-deleting records.

### Sales Reporting
Managers can retrieve a full sales summary: total revenue, confirmed order count, tickets sold, and a per-gift breakdown — all computed directly in the database via EF Core projections.

---

## Architecture

The solution follows a strict **N-Tier layered architecture** with clear separation of concerns:

```
┌─────────────────────────────────────────┐
│           Presentation Layer            │
│         ASP.NET Core Controllers        │
│   (AccountController, GiftController,   │
│    DonorController, RaffleController…)  │
└────────────────────┬────────────────────┘
                     │  DTOs only
┌────────────────────▼────────────────────┐
│         Business Logic Layer (BLL)      │
│  Validation · Business Rules · Raffle   │
│  (GiftServiceBLL, RaffleSarviceBLL,     │
│   UserServiceBLL, DonorServiceBLL…)     │
└────────────────────┬────────────────────┘
                     │  Models / DTOs
┌────────────────────▼────────────────────┐
│       Data Access Layer (DAL)           │
│  EF Core · AutoMapper · Projections     │
│  (GiftDAL, OrderDAL, UserDAL,           │
│   WinnerDal, DonorDAL…)                 │
└────────────────────┬────────────────────┘
                     │
┌────────────────────▼────────────────────┐
│           SQL Server Database           │
│         (Entity Framework Core)         │
└─────────────────────────────────────────┘
```

**Dependency Injection** is used exclusively throughout. No layer instantiates its dependencies directly — all services, DALs, and infrastructure components are registered in `Program.cs` and resolved via constructor injection. This makes every component independently testable.

**AutoMapper** handles all Model ↔ DTO transformations, keeping mapping logic centralized in `GiftMappingProfile` and out of business logic.

---

## Tech Stack

| Concern | Technology |
|---|---|
| Framework | ASP.NET Core 9 / .NET 9 |
| Language | C# 13 |
| ORM | Entity Framework Core 8 |
| Database | Microsoft SQL Server |
| Object Mapping | AutoMapper 12 |
| Authentication | JWT Bearer (Microsoft.AspNetCore.Authentication.JwtBearer) |
| Password Hashing | BCrypt.Net-Next |
| Email | MailKit / MimeKit |
| API Documentation | Swashbuckle (Swagger) |
| Caching | StackExchange.Redis |
| Unit Testing | xUnit + Moq |
| Containerization | Docker |

---

## Project Structure

```
WebApplication2/
├── Controllers/          # HTTP endpoints — thin, delegate to BLL
├── BLL/                  # Business logic, validation, raffle engine
├── DAL/                  # EF Core data access, projections, soft-delete
├── Models/               # EF Core entity models
│   └── DTO/              # Data Transfer Objects (request/response shapes)
├── Mappings/             # AutoMapper profiles
├── Middlewares/          # Exception handling, request/response logging
├── Extensions/           # IApplicationBuilder extension methods
├── Constants/            # Shared string constants (roles, config keys)
├── Migrations/           # EF Core migration history
├── Dockerfile            # Multi-stage production Docker image
└── appsettings.json      # Configuration (connection string, JWT, SMTP)
```

---

## Getting Started

### Prerequisites

- [.NET 9 SDK](https://dotnet.microsoft.com/download)
- SQL Server (local or Docker)
- *(Optional)* Docker Desktop

### 1. Clone the repository

```bash
git clone <repository-url>
cd "פרויקט api לא גמור/WebApplication2"
```

### 2. Configure the application

Edit `appsettings.json` and supply your own values:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=<your-server>;Database=RaffleDb;User Id=<user>;Password=<password>;TrustServerCertificate=True"
  },
  "Jwt": {
    "SecretKey": "<your-256-bit-secret>",
    "ExpirationHours": 2
  },
  "EmailSettings": {
    "SmtpServer": "smtp.gmail.com",
    "SmtpPort": 587,
    "SenderEmail": "<your-email>",
    "SenderPassword": "<your-app-password>",
    "SenderName": "Raffle System"
  }
}
```

### 3. Apply database migrations

```bash
dotnet ef database update
```

### 4. Restore, build, and run

```bash
dotnet restore
dotnet build        # Expected: 0 Warning(s), 0 Error(s)
dotnet run
```

The API will be available at `https://localhost:7xxx` and the Swagger UI at `https://localhost:7xxx/swagger`.

### Running with Docker

```bash
docker build -t raffle-api .
docker run -p 8080:8080 raffle-api
```

---

## API Documentation

Interactive documentation is available via Swagger UI at `/swagger` when the application is running. All endpoints include:

- Full parameter descriptions
- Expected response codes (`200`, `400`, `401`, `404`, `409`, `500`)
- Request/response schema previews

### Core Endpoint Groups

| Group | Base Route | Access |
|---|---|---|
| Authentication | `/api/account` | Public |
| Gifts | `/api/gift` | Public (read) / Manager (write) |
| Donors | `/api/donor` | Manager |
| Orders & Tickets | `/api/ticket` | Customer |
| Raffle Execution | `/api/raffle` | Manager |
| Winners | `/api/winner` | Manager |

---

## Security

- **JWT Bearer Tokens** — issued on login/register, required for all protected routes.
- **Role-Based Authorization** — `[Authorize(Roles = "Manager")]` guards all administrative endpoints.
- **BCrypt Password Hashing** — passwords are never stored in plain text; BCrypt with a work factor is applied before persistence.
- **Input Validation** — all DTOs use `[Required]`, `[StringLength]`, `[EmailAddress]`, and `[Range]` data annotations, validated automatically by the ASP.NET Core model binding pipeline.
- **Typed Business Exceptions** — `BusinessException` is caught by the global `ExceptionHandlingMiddleware` and mapped to appropriate HTTP status codes, preventing internal stack traces from leaking to clients.

---

## Code Quality

This project was built with a deliberate commitment to clean, maintainable code:

- **0-Warning Build Policy** — `<Nullable>enable</Nullable>` is enforced project-wide. Every nullable flow is explicitly handled; the compiler is treated as a linter.
- **Separation of Concerns** — Controllers contain no business logic. BLL contains no SQL. DAL contains no HTTP concerns.
- **Interface-Driven Design** — every service and repository is consumed through an interface, enabling straightforward unit testing with Moq.
- **Consistent Async/Await** — no `.Result` or `.Wait()` calls exist anywhere in the codebase.
- **Soft Delete over Hard Delete** — data integrity is preserved; records are flagged `IsDeleted = true` rather than removed.
- **Structured Logging** — `ILogger<T>` is injected and used throughout with structured log messages, making logs queryable in production observability tools.

---

*Built with ASP.NET Core · Entity Framework Core · Clean Architecture principles*
