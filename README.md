# Secure Billing & Payment Management System

A production-grade, full-stack enterprise billing solution built with .NET 8 and Vanilla JS.

## 🚀 Key Features

### Backend (.NET 8 Clean Architecture)
- **Core Layer**: Domain entities (User, Bill, Payment, AuditLog) and Enums.
- **Application Layer**: Business logic, DTOs, Service interfaces, and AutoMapper profiles.
- **Infrastructure Layer**: EF Core with SQLite, Repository implementation, JWT Provider, and Unit of Work.
- **API Layer**: Versioned RESTful controllers (v1), Global exception middleware, and Swagger documentation.

### Security
- **JWT Authentication**: Secure stateless authentication.
- **BCrypt Hashing**: Industry-standard password security.
- **Role-Based Authorization**: Admin and User access levels.
- **Transaction Management**: Database-level atomicity for payments (BeginTransaction/Commit/Rollback).
- **Audit Logging**: Comprehensive tracking of all security and financial events.

### Frontend (Modern Vanilla JS)
- **Premium Landing Page**: Glassmorphism UI with enterprise aesthetic.
- **Real-time Dashboard**: Dynamic data fetching via Fetch API.
- **Intelligent Payment System**: Functional payment processing with real-time UI updates.
- **Admin Suite**: Create/Manage bills, view security logs, and export revenue reports (CSV).

## 🛠️ Tech Stack
- **Backend**: ASP.NET Core 8, EF Core, SQLite, JWT, BCrypt, AutoMapper.
- **Frontend**: HTML5, CSS3 (Vanilla), JavaScript (ES6+), Inter Font.
- **Database**: SQLite (Zero-configuration required).

## 🏃 How to Run

1. **Start the Backend**:
   ```bash
   dotnet run --project SecureBilling.Api
   ```
   *The API will listen on `http://localhost:5000`.*

2. **Open the Frontend**:
   Simply open `Frontend/index.html` in your browser.

3. **Explore the API**:
   Visit `http://localhost:5000/swagger` to view and test all endpoints.

## 🧪 Test Credentials

| Role | Username | Password |
| :--- | :--- | :--- |
| **Admin** | `admin@securebill.com` | `Admin@123` |
| **User** | `john@example.com` | `User@123` |

## 📁 Recommended Review Order
1. `SecureBilling.Core/Entities`: Review domain modeling.
2. `SecureBilling.Infrastructure/Repositories/RepositoryImplementation.cs`: Review Unit of Work and Repository patterns.
3. `SecureBilling.Application/Services/AllServices.cs`: Review business logic and transaction management.
4. `Frontend/js/api.js`: Review fetch wrappper and token handling.
