# Loan Management System API

REST API for loan management system built with ASP.NET Core 8, PostgreSQL, and JWT authentication.

## Tech Stack

- ASP.NET Core 8
- PostgreSQL 16.3
- Entity Framework Core
- FluentValidation
- Serilog
- JWT Authentication
- Docker

## Project Structure

```
loan-management-system-net8/
├── src/
│   └── LoanManagement.API/
│       ├── Common/              # Shared abstractions (Result, PaginatedList)
│       ├── Controllers/         # API controllers
│       ├── Data/
│       │   ├── Configurations/  # EF Core entity configurations
│       │   └── Migrations/      # Database migrations
│       ├── DTOs/
│       │   ├── Auth/            # Auth request/response DTOs
│       │   ├── Calculations/    # Calculation DTOs
│       │   ├── Common/          # ApiResponse, ApiPaginatedResponse
│       │   └── Loans/           # Loan request/response DTOs
│       ├── Middlewares/         # Exception middleware
│       ├── Models/              # Entity models
│       ├── Services/            # Business logic services
│       └── Validators/          # FluentValidation validators
├── tests/
├── docker-compose.yml
├── .env.example
└── README.md
```

## Getting Started

### Prerequisites

- .NET 8 SDK
- Docker & Docker Compose

### 1. Setup Environment

Copy `.env.example` to `.env` and fill in your values:

```bash
cp .env.example .env
```

Edit `.env`:
```
POSTGRES_USER=postgres
POSTGRES_PASSWORD=your_password_here
POSTGRES_DB=loan_management_db
```

### 2. Start Database

```bash
docker-compose up -d
```

### 3. Setup Application Secrets

```bash
cd src/LoanManagement.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Host=localhost;Port=5432;Database=loan_management_db;Username=postgres;Password=your_password_here;Include Error Detail=true"
dotnet user-secrets set "JwtSettings:SecretKey" "YourSecretKeyMinimum32Characters!"
```

### 4. Run Migrations

```bash
dotnet ef database update
```

### 5. Run Application

```bash
dotnet run
```

The API will be available at `https://localhost:5001` (or check console output for the actual port).

Swagger UI: `https://localhost:5001/swagger`

### Import Database (Optional)

If a database export file (`loan_management_db.sql`) is provided:

```bash
psql -U postgres -d loan_management_db -f loan_management_db.sql
```

## Test Account

```json
{
  "email": "test@account.com",
  "password": "password123"
}
```

## API Endpoints

### Auth

| Method | Endpoint             | Description       | Auth |
|--------|----------------------|-------------------|------|
| POST   | /api/auth/register   | Register new user | No   |
| POST   | /api/auth/login      | Login             | No   |

### Loans

| Method | Endpoint          | Description       | Auth |
|--------|-------------------|-------------------|------|
| POST   | /api/loan         | Create loan       | Yes  |
| GET    | /api/loan         | Get all loans     | Yes  |
| GET    | /api/loan/{id}    | Get loan by ID    | Yes  |
| PUT    | /api/loan/{id}    | Update loan       | Yes  |
| DELETE | /api/loan/{id}    | Delete loan       | Yes  |

**Query params for GET /api/loan:**
- `page` (default: 1)
- `pageSize` (default: 10)

### Calculation

| Method | Endpoint                                | Description            | Auth |
|--------|-----------------------------------------|------------------------|------|
| POST   | /api/calculation/calculate-installment  | Calculate installment  | Yes  |

## API Response Format

All endpoints return a consistent response format:

**Success:**
```json
{
  "code": 200,
  "success": true,
  "message": "Success",
  "data": { }
}
```

**Error:**
```json
{
  "code": 400,
  "success": false,
  "message": "Validation failed",
  "errors": ["error detail"]
}
```

**Paginated:**
```json
{
  "code": 200,
  "success": true,
  "message": "Success",
  "data": [],
  "pagination": {
    "currentPage": 1,
    "pageSize": 10,
    "totalItems": 50,
    "totalPages": 5,
    "hasNext": true,
    "hasPrevious": false
  }
}
```
