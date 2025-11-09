
**ASP.NET Core Web API – .NET 8 with CQRS Pattern**

This project is built using .NET 8 and follows the **CQRS (Command Query Responsibility Segregation) pattern**. It integrates several libraries for authentication, logging, database access, object mapping, and API documentation.

🧰 **Technologies & Packages**
✅ **Framework**
- .NET 8
- Microsoft.AspNetCore.App
  
📦 **NuGet Packages Used**

**Core Framework & Utilities**

- **Microsoft.AspNetCore.App** – Provides the core ASP.NET Core framework.
- **Microsoft.AspNetCore.Mvc.NewtonsoftJson** – Enables JSON serialization using Newtonsoft.
- **Microsoft.AspNetCore.Http.Abstractions** – Provides abstractions for HTTP features.

**Authentication & Identity**

- **Microsoft.AspNetCore.Authentication.JwtBearer** – Supports JWT-based authentication.
- **Microsoft.AspNetCore.Identity** – Provides identity management.
- **Microsoft.AspNetCore.Identity.EntityFrameworkCore** – Integrates Identity with EF Core.
- **System.IdentityModel.Tokens.Jwt** – Handles JWT token creation and validation.

**Entity Framework Core**

- **Microsoft.EntityFrameworkCore.SqlServer** – SQL Server provider for EF Core.
- **Microsoft.EntityFrameworkCore.Design** – Design-time tools for EF Core.
- **Microsoft.EntityFrameworkCore.Tools** – CLI tools for EF Core.
- **Microsoft.Extensions.Options.ConfigurationExtensions** – Binds configuration settings to strongly typed objects.

**Logging**

- **Microsoft.Extensions.Logging.Log4Net.AspNetCore** – Enables logging via Log4Net.

**Object Mapping**
- **AutoMapper.Extensions.Microsoft.DependencyInjection** – Integrates AutoMapper with ASP.NET Core DI.

**CQRS & Mediator Pattern**
- **MediatR** – Implements the mediator pattern for decoupled communication.
  
**API Documentation**

- **Swashbuckle.AspNetCore** – Adds Swagger support for API documentation.

  **Email Service**
- **SendGrid** – Enables sending emails via SendGrid.
  
🚀 **Getting Started**

**Prerequisites**

- SQL Server (local or remote)
- SendGrid API Key (for email functionality)

**Access Swagger UI**
Navigate to http://localhost:5000/swagger to explore the API.

🛠️ **Features**

- **JWT-based authentication and role-based authorization**
- **Entity Framework Core with SQL Server**
- **AutoMapper for object-to-object mapping**
- **MediatR for clean architecture and CQRS**
- **Log4Net for structured logging**
- **SendGrid integration for email notifications**
- **Swagger UI for API testing and documentation**
  
📁 **Application Layer Structure (based on your pattern)**

```
Application/
├── Features/
│   ├── Parties/
│   │   ├── Handlers/
│   │   │   ├── Commands/
│   │   │   │   ├── CreatePartyCommandHandler.cs
│   │   │   │   ├── UpdatePartyCommandHandler.cs
│   │   │   │   └── DeletePartyCommandHandler.cs
│   │   │   │
│   │   │   ├── Queries/
│   │   │   │   ├── GetPartyListQueryHandler.cs
│   │   │   │   ├── GetPartyDetailQueryHandler.cs
│   │   │   │   └── GetPartyByUserQueryHandler.cs
│   │
│   │   ├── Requests/
│   │   │   ├── Commands/
│   │   │   │   ├── CreatePartyCommand.cs
│   │   │   │   ├── UpdatePartyCommand.cs
│   │   │   │   └── DeletePartyCommand.cs
│   │   │   │
│   │   │   ├── Queries/
│   │   │   │   ├── GetPartyListQuery.cs
│   │   │   │   ├── GetPartyDetailQuery.cs
│   │   │   │   └── GetPartyByUserQuery.cs
│   │
│   │   ├── DTOS/
│   │   │   ├── PartyDto.cs
│   │   │   ├── PartyDetailDto.cs
│   │   │   └── CreatePartyDto.cs
│   │
│   │   ├── Profiles/
│   │   │   └── PartyProfile.cs
│   │
│   │   └── Validators/
│   │       ├── CreatePartyDtoValidator.cs
│   │       ├── UpdatePartyDtoValidator.cs
│   │       └── DeletePartyDtoValidator.cs
│   │
│   ├── PartyBalanceRecoveries/
│   │   ├── Handlers/
│   │   │   ├── Commands/
│   │   │   │   ├── UpdatePartyBalanceDetailCommandHandler.cs
│   │   │   │   └── AddPartyBalanceHistoryCommandHandler.cs
│   │   │   │
│   │   │   ├── Queries/
│   │   │   │   ├── GetPartyBalanceRecoveryByUserHandler.cs
│   │   │   │   └── GetPartyBalanceListHandler.cs
│   │
│   │   ├── Requests/
│   │   │   ├── Commands/
│   │   │   │   ├── UpdatePartyBalanceDetailCommand.cs
│   │   │   │   └── AddPartyBalanceHistoryCommand.cs
│   │   │   │
│   │   │   ├── Queries/
│   │   │   │   ├── GetPartyBalanceRecoveryByUserRequest.cs
│   │   │   │   └── GetPartyBalanceListRequest.cs
│   │
│   │   ├── DTOS/
│   │   │   ├── PartyBalanceRecoveryDto.cs
│   │   │   └── PartyBalanceHistoryDto.cs
│   │
│   │   ├── Profiles/
│   │   │   └── PartyBalanceProfile.cs
│   │
│   │   └── Validators/
│   │       ├── UpdatePartyBalanceDtoValidator.cs
│   │       └── PartyBalanceCommonRules.cs
│
│   └── ...
│
└── Common/
    ├── Behaviors/
    ├── Exceptions/
    ├── Interfaces/
    ├── Mappings/
    └── Responses/
```
🧠 **Folder Breakdown**

## Project Structure

| **Folder**             | **Description**                                                                 |
|------------------------|---------------------------------------------------------------------------------|
| `Handlers/Commands`    | Contains the logic for each command (Create, Update, Delete).                   |
| `Handlers/Queries`     | Contains logic for fetching data (list, details, etc.).                         |
| `Requests/Commands`    | Contains MediatR `IRequest` objects for commands.                               |
| `Requests/Queries`     | Contains MediatR `IRequest` objects for queries.                                |
| `DTOs/`                | Data Transfer Objects for requests/responses.                                   |
| `Profiles/`            | AutoMapper profiles for mapping entities ↔ DTOs.                                |
| `Validators/`          | FluentValidation classes for DTO and command validation.                        |

📧 **Contact**

- For any queries, reach out to the project **Maintainer**: **Md. Shahadat Hossan - BGIT / ACC**
  
- **DGM(Reporting BOSS): Md. Mushfiqur Rahman - Head of ACC / BGIT**



