# DemoApp Documentation

Welcome to DemoApp - a modern ASP.NET Core microservices application built with .NET 9, featuring JWT authentication and user management capabilities.

## 🏗️ Architecture Overview

DemoApp follows a **feature-first architecture** with clean separation of concerns:

- **Feature-based organization** - Each feature is self-contained in its own folder
- **Microservices approach** - Separate APIs for authentication and user management
- **Repository pattern** - Data access abstraction layer
- **Service layer** - Business logic encapsulation
- **JWT-based authentication** - Stateless security model

## 🚀 Quick Start

### Prerequisites
- .NET 9.0 SDK
- PostgreSQL database
- IDE with C# support (Visual Studio, VS Code, Rider)

### Running the Application

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd demo-app
   ```

2. **Configure database connection**
   ```bash
   # Update connection strings in appsettings.json files
   # See docs/configurations.md for details
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

4. **Run the Auth API**
   ```bash
   cd features/auth
   dotnet run
   ```

5. **Run the User API** (in separate terminal)
   ```bash
   cd features/user
   dotnet run
   ```

## 📚 Documentation

| Document | Description |
|----------|-------------|
| [Project Structure](project-structure.md) | Detailed explanation of folder organization |
| [Coding Conventions](coding-conventions.md) | C# coding standards and modern syntax |
| [Configurations](configurations.md) | Application settings and configuration |
| [Repositories](repositories.md) | Data access layer patterns |
| [Services](services.md) | Business logic organization |
| [Dependencies](dependencies.md) | Package references and project structure |

## 🔧 Technology Stack

- **Framework**: ASP.NET Core 9.0 (Minimal APIs)
- **Language**: C# 12 with modern features
- **Database**: PostgreSQL with Dapper ORM
- **Authentication**: JWT Bearer tokens
- **Architecture**: Feature-first microservices

## 🎯 Key Features

- **Authentication Service** - JWT token generation and validation
- **User Management** - User profile and account operations
- **Rate Limiting** - Request throttling for API protection
- **Structured Logging** - JSON-based logging with correlation
- **Clean Architecture** - SOLID principles and separation of concerns

## 📝 Project Constitution

This project follows the principles outlined in `.specify/memory/constitution.md`, emphasizing:
- Explicit types and readability
- Feature-first structure
- Test-driven development
- Modern C# conventions

---

*Last updated: October 1, 2025*