# Library Management System (LMS)

A comprehensive RESTful API for managing a library system, built with .NET 8 and following clean architecture principles.

## 📋 Table of Contents

- [Overview](#overview)
- [Features](#features)
- [Architecture](#architecture)
- [Technologies](#technologies)
- [Getting Started](#getting-started)
  - [Prerequisites](#prerequisites)
  - [Installation](#installation)
  - [Database Setup](#database-setup)
  - [Configuration](#configuration)
- [Running the Application](#running-the-application)
- [API Documentation](#api-documentation)
- [Project Structure](#project-structure)
- [Authentication](#authentication)
- [Logging](#logging)
- [Exception Handling](#exception-handling)
- [Contributing](#contributing)
- [License](#license)

## 🎯 Overview

The Library Management System is a backend API designed to manage library operations including book cataloging, user authentication, and book management. The system implements industry-standard practices including JWT authentication, comprehensive validation, structured logging, and global exception handling.

## ✨ Features

- **User Authentication & Authorization**
  - User registration with secure password hashing
  - JWT token-based authentication
  - Protected API endpoints with Bearer token authorization

- **Book Management**
  - Create, Read, Update, and Delete (CRUD) operations for books
  - Search functionality with pagination support
  - Data validation using FluentValidation
  - AutoMapper for DTO mapping

- **Security Features**
  - JWT Bearer token authentication
  - Password hashing using ASP.NET Core Identity
  - CORS policy configuration
  - User validation middleware

- **Logging & Monitoring**
  - Structured logging with Serilog
  - Console and file-based logging
  - Rolling file logs with retention policies
  - Request/response logging

- **Error Handling**
  - Global exception middleware
  - Custom exception types (BadRequest, NotFound, Unauthorized, Validation)
  - Standardized API response format

## 🏗️ Architecture

The project follows a **Clean Architecture** pattern with separation of concerns:

```
┌─────────────────────────────────────────┐
│         LMS.API (Presentation)          │
│  Controllers, Middleware, Configuration │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│       LMS.Service (Business Logic)      │
│   Services, Validators, Mapping         │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│    LMS.Data (Data Access Layer)         │
│   DbContext, Repositories, Seeding      │
└────────────────┬────────────────────────┘
                 │
┌────────────────▼────────────────────────┐
│      LMS.Domain (Domain Layer)          │
│   Entities, DTOs, Exceptions            │
└─────────────────────────────────────────┘
```

### Layer Responsibilities

- **LMS.API**: Entry point, HTTP request handling, middleware configuration
- **LMS.Service**: Business logic, validation, data transformation
- **LMS.Data**: Database operations, repository pattern implementation
- **LMS.Domain**: Core business entities, DTOs, domain exceptions

## 🛠️ Technologies

### Core Framework
- **.NET 8.0** - Latest LTS version of .NET
- **ASP.NET Core Web API** - RESTful API framework

### Database
- **Entity Framework Core 8.0.23** - ORM for data access
- **SQL Server** - Primary database

### Authentication & Security
- **JWT Bearer Authentication** - Token-based authentication
- **Microsoft.AspNetCore.Authentication.JwtBearer 8.0.23**
- **Microsoft.Extensions.Identity.Core 10.0.2** - Password hashing

### Validation & Mapping
- **FluentValidation 12.1.1** - Input validation
- **AutoMapper 12.0.0** - Object-to-object mapping

### Logging
- **Serilog 8.0.3** - Structured logging framework
- **Serilog.Sinks.Console 6.1.1** - Console logging
- **Serilog.Sinks.File 7.0.0** - File-based logging

### Documentation
- **Swagger/OpenAPI (Swashbuckle 6.6.2)** - API documentation and testing

## 🚀 Getting Started

### Prerequisites

Before running the application, ensure you have the following installed:

- [.NET 8.0 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) or later
- [SQL Server](https://www.microsoft.com/sql-server/sql-server-downloads) (LocalDB, Express, or Full)
- [Visual Studio 2022](https://visualstudio.microsoft.com/) or [VS Code](https://code.visualstudio.com/) (recommended)
- [SQL Server Management Studio (SSMS)](https://docs.microsoft.com/sql/ssms/download-sql-server-management-studio-ssms) (optional)

### Installation

1. **Clone the repository**
   ```bash
   git clone <repository-url>
   cd LibraryManagementSystem
   ```

2. **Restore NuGet packages**
   ```bash
   dotnet restore
   ```

3. **Build the solution**
   ```bash
   dotnet build
   ```

### Database Setup

1. **Update the connection string** in `LMS.API/appsettings.json`:
   ```json
   "ConnectionStrings": {
     "DefaultConnection": "Data Source=localhost;Initial Catalog=lms;Persist Security Info=False;trusted_connection=true;Encrypt=false;"
   }
   ```

2. **Apply database migrations** (from the solution root directory):
   ```bash
   dotnet ef database update --project LMS.Data --startup-project LMS.API
   ```

   If migrations don't exist yet, create them first:
   ```bash
   dotnet ef migrations add InitialCreate --project LMS.Data --startup-project LMS.API
   ```

3. **Database seeding**: The application automatically seeds initial data on startup using the `DbSeeder` class.

### Configuration

Update the following settings in `LMS.API/appsettings.json`:

#### JWT Configuration
```json
"Jwt": {
  "Key": "YOUR_SECRET_KEY_HERE_MINIMUM_32_CHARACTERS",
  "Issuer": "LibraryAPI",
  "Audience": "LibraryAPIUsers",
  "ExpiryTimeInMinutes": 60
}
```

⚠️ **Important**: Change the default JWT key before deploying to production!

#### Logging Configuration
The application uses Serilog with file rotation:
- Logs are stored in `LMS.API/logs/`
- Rolling interval: Hourly
- File size limit: 10MB
- Retention: 1000 files or 5 days

## ▶️ Running the Application

### Using .NET CLI
```bash
cd LMS.API
dotnet run
```

### Using Visual Studio
1. Open `LibraryManagementSystem.sln`
2. Set `LMS.API` as the startup project
3. Press `F5` to run

### Default Endpoints
- **API**: `https://localhost:<port>` (check console output for port)
- **Swagger UI**: `https://localhost:<port>/swagger`

## 📚 API Documentation

### Authentication Endpoints

#### Register User
```http
POST /api/auth/register
Content-Type: application/json

{
  "username": "string",
  "password": "string"
}
```

#### Login
```http
POST /api/auth/login
Content-Type: application/json

{
  "username": "string",
  "password": "string"
}

Response:
{
  "success": true,
  "data": {
    "username": "string",
    "token": "jwt-token-string"
  }
}
```

### Book Endpoints

All book endpoints require authentication. Include the JWT token in the Authorization header:
```
Authorization: Bearer <your-jwt-token>
```

#### Get All Books
```http
GET /api/books?search=<term>&pageNumber=1&pageSize=10
Authorization: Bearer <token>

Query Parameters:
- search: string (optional) - Search term for filtering
- pageNumber: int (optional, default: 1)
- pageSize: int (optional, default: 10)
```

#### Get Book by ID
```http
GET /api/books/{id}
Authorization: Bearer <token>
```

#### Create Book
```http
POST /api/books
Authorization: Bearer <token>
Content-Type: application/json

{
  "title": "string",
  "author": "string",
  "isbn": "string",
  "publishedDate": "2026-01-20T00:00:00Z"
}
```

#### Update Book
```http
PUT /api/books/{id}
Authorization: Bearer <token>
Content-Type: application/json

{
  "title": "string",
  "author": "string",
  "isbn": "string",
  "publishedDate": "2026-01-20T00:00:00Z"
}
```

#### Delete Book
```http
DELETE /api/books/{id}
Authorization: Bearer <token>
```

### Response Format

All API responses follow a standardized format:

**Success Response:**
```json
{
  "success": true,
  "data": { },
  "message": "Operation successful"
}
```

**Error Response:**
```json
{
  "success": false,
  "data": null,
  "message": "Error message",
  "errors": ["Validation error 1", "Validation error 2"]
}
```

## 📁 Project Structure

```
LibraryManagementSystem/
│
├── LMS.API/                          # Presentation Layer
│   ├── Controllers/
│   │   ├── AuthController.cs         # Authentication endpoints
│   │   └── BooksController.cs        # Book management endpoints
│   ├── Middleware/
│   │   ├── ExceptionMiddleware.cs    # Global exception handling
│   │   └── UserValidationMiddleware.cs
│   ├── Models/
│   │   └── ApiResponse.cs            # Standardized response wrapper
│   ├── Properties/
│   │   └── launchSettings.json
│   ├── logs/                         # Serilog log files
│   ├── appsettings.json              # Configuration
│   └── Program.cs                    # Application entry point
│
├── LMS.Service/                      # Business Logic Layer
│   ├── Implementations/
│   │   ├── AuthService.cs            # Authentication business logic
│   │   └── BookService.cs            # Book business logic
│   ├── Interfaces/
│   │   ├── IAuthService.cs
│   │   └── IBookService.cs
│   ├── Validators/
│   │   ├── Auth/
│   │   │   ├── LoginRequestDtoValidator.cs
│   │   │   └── RegisterRequestDtoValidator.cs
│   │   └── User/
│   │       ├── BaseBookDtoValidator.cs
│   │       ├── CreateBookDtoValidator.cs
│   │       └── UpdateBookDtoValidator.cs
│   ├── Mapping/
│   │   └── BookMappingProfile.cs     # AutoMapper profiles
│   └── LMS.Service.csproj
│
├── LMS.Data/                         # Data Access Layer
│   ├── DbContexts/
│   │   ├── Implementations/
│   │   │   └── AppDbContext.cs       # EF Core DbContext
│   │   └── Interfaces/
│   │       └── IAppDbContext.cs
│   ├── Repositories/
│   │   ├── Implementations/
│   │   │   ├── BookRepository.cs
│   │   │   └── UserRepository.cs
│   │   └── Interfaces/
│   │       ├── IBookRepository.cs
│   │       └── IUserRepository.cs
│   ├── DbSeeder.cs                   # Database seeding
│   └── LMS.Data.csproj
│
├── LMS.Domain/                       # Domain Layer
│   ├── Entities/
│   │   ├── Book.cs                   # Book entity
│   │   └── User.cs                   # User entity
│   ├── DTOs/
│   │   └── CreateBookDto.cs          # Data Transfer Objects
│   ├── Exceptions/
│   │   ├── BadRequestException.cs
│   │   ├── NotFoundException.cs
│   │   ├── UnauthorizedException.cs
│   │   └── ValidationException.cs
│   └── LMS.Domain.csproj
│
└── LibraryManagementSystem.sln       # Solution file
```

## 🔐 Authentication

The API uses **JWT (JSON Web Token)** based authentication:

1. **Register** a new user via `/api/auth/register`
2. **Login** via `/api/auth/login` to receive a JWT token
3. **Include the token** in the `Authorization` header for protected endpoints:
   ```
   Authorization: Bearer <your-token>
   ```

### Token Configuration
- **Issuer**: LibraryAPI
- **Audience**: LibraryAPIUsers
- **Expiry**: 60 minutes (configurable)
- **Algorithm**: HMAC-SHA256

### Testing with Swagger
Swagger UI includes built-in JWT authentication:
1. Click the **Authorize** button in Swagger UI
2. Enter: `Bearer <your-token>`
3. Click **Authorize**
4. Make authenticated requests

## 📝 Logging

The application uses **Serilog** for structured logging with the following configuration:

### Log Sinks
- **Console**: Real-time log output during development
- **File**: Persistent logs in `logs/` directory

### Log Structure
- Rolling interval: Hourly
- File naming: `log{Date}{Hour}.txt` (e.g., `log2026012010.txt`)
- File size limit: 10MB per file
- Retention: 1000 files or 5 days
- Log level: Information (default), Warning (Microsoft/System)

### Log Locations
```
LMS.API/logs/
├── log2026012000.txt
├── log2026012001.txt
└── ...
```

## ⚠️ Exception Handling

The application implements centralized exception handling through `ExceptionMiddleware`:

### Custom Exceptions
- **BadRequestException** (400): Invalid request data
- **NotFoundException** (404): Resource not found
- **UnauthorizedException** (401): Authentication failure
- **ValidationException** (400): Validation errors from FluentValidation

### Exception Flow
```
Controller → Service → Exception Thrown
     ↓
ExceptionMiddleware catches exception
     ↓
Maps to appropriate HTTP status code
     ↓
Returns standardized ApiResponse with error details
```

### Validation
- **FluentValidation** is used for input validation
- Validators are organized by feature (Auth, User)
- Validation errors are collected and returned in a consistent format

## 🧪 Testing

### Using Swagger UI
1. Navigate to `https://localhost:<port>/swagger`
2. Explore and test all endpoints interactively
3. View request/response schemas
4. Use the built-in JWT authentication

### Using Postman/cURL
Import the API endpoints and test manually. Remember to:
1. First call `/api/auth/login` to get a token
2. Add the token to subsequent requests

Example cURL:
```bash
# Login
curl -X POST https://localhost:5001/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"username":"admin","password":"password"}'

# Get books (with token)
curl -X GET https://localhost:5001/api/books \
  -H "Authorization: Bearer <your-token>"
```

## 🤝 Contributing

Contributions are welcome! Please follow these steps:

1. Fork the repository
2. Create a feature branch (`git checkout -b feature/AmazingFeature`)
3. Commit your changes (`git commit -m 'Add some AmazingFeature'`)
4. Push to the branch (`git push origin feature/AmazingFeature`)
5. Open a Pull Request

### Development Guidelines
- Follow C# coding conventions
- Maintain the clean architecture structure
- Add appropriate validation for new endpoints
- Include XML documentation for public APIs
- Update this README for significant changes

## 📄 License

This project is licensed under the MIT License - see the LICENSE file for details.

---

## 🔧 Troubleshooting

### Common Issues

**1. Database Connection Failed**
- Verify SQL Server is running
- Check the connection string in `appsettings.json`
- Ensure the database exists or run migrations

**2. JWT Token Invalid**
- Verify the token hasn't expired (60 minutes default)
- Check the `Jwt:Key` configuration matches
- Ensure the token is properly formatted: `Bearer <token>`

**3. Port Already in Use**
- Change the port in `Properties/launchSettings.json`
- Or stop the process using the port

**4. Migration Issues**
```bash
# Reset migrations
dotnet ef database drop --project LMS.Data --startup-project LMS.API
dotnet ef migrations remove --project LMS.Data --startup-project LMS.API
dotnet ef migrations add InitialCreate --project LMS.Data --startup-project LMS.API
dotnet ef database update --project LMS.Data --startup-project LMS.API
```

## 📞 Support

For issues, questions, or contributions, please open an issue in the repository.

---

**Built with ❤️ using .NET 8.0**
