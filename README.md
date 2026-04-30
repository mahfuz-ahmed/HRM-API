<h1>🧩 HRM System – ASP.NET Core Web API</h1>

A scalable and modular Human Resource Management (HRM) backend built with ASP.NET Core Web API, following Clean Architecture and CQRS pattern.
It supports JWT authentication, integrates SQL Server and Redis, and provides endpoints for managing employees, departments, attendance, leaves, and payroll.

<h3>🚀 Features</h3> 

🏗️ Clean Architecture + CQRS Pattern – Separation of concerns for maintainable, testable codebase

🧠 Mediator Pattern (MediatR) – For decoupled request/response handling

🧾 Entity Framework Core (SQL Server) – Code-First approach with Migrations

⚡ Redis Caching – Boosts performance for frequently accessed data

🔐 JWT Authentication & Authorization – Secure access for users and roles

🧩 AutoMapper – For clean DTO and Entity mapping

✅ FluentValidation – Consistent and clean input validation

⚙️ ErrorOr Pattern – Elegant error handling and unified result responses

<h3>👥 HRM Core Modules</h3>

User & Role Management

Department & Designation

Employee Management

Attendance Tracking

Leave Management

Payroll Management

<h3>🛠️ Tech Stack</h3>

Backend Framework: ASP.NET Core 8 Web API

Architecture Pattern: Clean Architecture + CQRS

Database: SQL Server (Entity Framework Core – Code First)

Caching: Redis

Authentication: JWT (JSON Web Token)

Mediator Pattern: MediatR

Object Mapping: AutoMapper

Validation: FluentValidation

Error Handling: ErrorOr

API Documentation: Swagger

Testing Framework: xUnit


<h3>🔗 Frontend Integration</h3>

This backend connects with the Angular frontend:

🔗 [HRM Portal UI Repository](https://github.com/mahfuz-ahmed/HRM-UI)

<h3>🧠 Key Design Principles</h3>

SOLID Principles – For maintainable and extensible design

Dependency Injection – For testability and flexibility

Command & Query Separation (CQRS) – For clear operation boundaries

Automated Validation – via FluentValidation + MediatR Pipeline

Caching Layer – Redis for performance optimization

<h3>🧑‍💻 Author</h3>

Mahfuz Ahmed
Mahfuz Ahmed Full-stack Software Engineer (Angular, ASP.NET Core, SQL Server)

📧 mahfuz.ahmed.se@gmail.com
