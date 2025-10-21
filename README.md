# SubscriptionService

A clean architecture-based **subscription management service** built with **.NET 8**, **EF Core**, **FluentValidation**, **Moq**, **xUnit**, and more. This project demonstrates a layered architecture with clear separation of concerns, unit and functional testing, and API-ready endpoints.

---

## 📂 Project Structure

```
SubscriptionService/
│
├── src/
│   ├── SubscriptionService.Api/            # Web API
│   ├── SubscriptionService.Application/    # Application Layer
│   ├── SubscriptionService.Domain/         # Domain Layer │
│   └── SubscriptionService.Infrastructure/ # Infrastructure Layer
├── tests/
│
└── README.md
```

---

## 🔧 Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- Visual Studio 2022 / VS Code
- SQL Server (or SQLite / InMemory for integration tests)

---

## 🛠️ Key Features

- **Clean Architecture**: Separation of API, Application, Domain, and Infrastructure layers.
- **DTOs & Records**: All request/response objects are immutable `record`s.
- **FluentValidation**: Strong validation on all create/update requests.
- **Generic Repository**: Reusable repository pattern for EF Core entities.
- **Error Handling Middleware**: Consistent API error responses.
- **Pagination, Sorting & Filtering**: Generic support for lists.
- **Unit & Functional Testing**: Full coverage with **xUnit** and **Moq**.

---

## 📦 NuGet Packages Used

| Package | Purpose | Link |
|---------|---------|------|
| [Microsoft.EntityFrameworkCore](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/) | EF Core ORM | https://www.nuget.org/packages/Microsoft.EntityFrameworkCore/ |
| [Microsoft.EntityFrameworkCore.InMemory](https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.InMemory/) | In-memory database for tests | https://www.nuget.org/packages/Microsoft.EntityFrameworkCore.InMemory/ |
| [FluentValidation.AspNetCore](https://www.nuget.org/packages/FluentValidation.AspNetCore/) | Request validation | https://www.nuget.org/packages/FluentValidation.AspNetCore/ |
| [Moq](https://www.nuget.org/packages/Moq/) | Mocking library for unit/functional tests | https://www.nuget.org/packages/Moq/ |
| [xunit](https://www.nuget.org/packages/xunit/) | Unit testing framework | https://www.nuget.org/packages/xunit/ |
| [xunit.runner.visualstudio](https://www.nuget.org/packages/xunit.runner.visualstudio/) | Test runner for VS | https://www.nuget.org/packages/xunit.runner.visualstudio/ |
| [Microsoft.AspNetCore.Mvc.NewtonsoftJson](https://www.nuget.org/packages/Microsoft.AspNetCore.Mvc.NewtonsoftJson/) | Optional JSON serializer | https://www.nuget.org/packages/Microsoft.AspNetCore.Mvc.NewtonsoftJson/ |

---

## 🚀 Getting Started

1. **Clone the repository**

```bash
git clone https://github.com/yourusername/SubscriptionService.git
cd SubscriptionService
```

2. **Restore packages**

```bash
dotnet restore
```

3. **Run migrations** (if using EF Core and SQL Server)

```bash
cd src/SubscriptionService.Infrastructure
dotnet ef database update
```

4. **Run the API**

```bash
cd src/SubscriptionService.Api
dotnet run
```

API will be available at `https://localhost:7124`.

---

## 🛪 Running Tests

```bash
dotnet test
```

Tests are organized into:

- **Unit Tests**: Domain and Application layer logic.
- **Functional Tests**: End-to-end use cases with mocked repositories.
- **Integration Tests**: Real DbContext tests.

---

## 🗝 API Endpoints

- `GET /subscription/plans` → List all plans  
- `POST /subscription/activate` → Activate subscription  
- `POST /subscription/deactivate` → Deactivate subscription  
- `GET /subscription/current/{userId}` → Get current subscription  
- `PUT /subscription/{subscriptionId}` → Update subscription  
- `DELETE /subscription/{subscriptionId}` → Delete subscription  
- `POST /plan` → Create plan  
- `PUT /plan/{planId}` → Update plan  
- `DELETE /plan/{planId}` → Delete plan  

> All requests return proper validation errors and consistent error format through middleware.

---

## 💡 Notes

- All dates are stored in **UTC** (`DateTime.UtcNow`) and returned in ISO 8601 format.
- Validation errors are handled via **FluentValidation** and middleware.
- Pagination, sorting, and filtering are supported via generic services.

