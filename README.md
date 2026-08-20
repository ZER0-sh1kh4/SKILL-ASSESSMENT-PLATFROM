# TheInterview — Distributed Microservices Assessment Platform

A modular, enterprise-grade technical assessment and candidate evaluation system built with **.NET 10 / C# 12**, **ASP.NET Core Web API**, **Entity Framework Core**, and **Ocelot API Gateway**.

---

## 🏛️ Architecture Overview

The system is built on **Clean Architecture** and follows the **Database-per-Service** microservices pattern:

* **ApiGateway (Port 5130)**: Ocelot API Gateway acting as the single reverse proxy entry point and Swagger documentation aggregator.
* **Identity Service (Port 5242)**: User registration, role-based access control (`Admin`, `Recruiter`, `Candidate`), BCrypt password hashing, and HMAC-SHA256 signed JWT token generation.
* **Assessment Service (Port 5202)**: Question bank management, proctored test session sampling with anti-cheat DTO projection, and an automated server-side scoring engine.
* **Shared Common (`Common.dll`)**: Cross-cutting primitives (`ApiResponse<T>`, global exception middleware, custom exceptions).
* **Test Suite**: Automated unit tests using **xUnit** and **Moq** (21 passing tests).

```
                      +-------------------------+
                      |   Ocelot API Gateway    | (Port 5130)
                      +------------+------------+
                                   |
                  +----------------+----------------+
                  |                                 |
                  v                                 v
    +---------------------------+     +---------------------------+
    |   Identity Service API    |     |  Assessment Service API   |
    |        (Port 5242)        |     |        (Port 5202)        |
    +-------------+-------------+     +-------------+-------------+
                  |                                 |
                  v                                 v
          [ Identity DB ]                   [ Assessment DB ]
```

---

## 🚀 Getting Started

### 1. Prerequisites
* [.NET 10 SDK](https://dotnet.microsoft.com/download) (or .NET 8+)
* SQL Server (Optional — defaults to In-Memory DB in Development)

### 2. Clone the Repository
```bash
git clone https://github.com/<your-username>/the-interview-platform.git
cd the-interview-platform
```

### 3. Build & Run Tests
```bash
# Restore dependencies and build solution
dotnet build TheInterview.Simplified.sln

# Run all unit tests
dotnet test TheInterview.Simplified.sln
```

### 4. Running the Microservices Locally

Start each service in a separate terminal:

```bash
# Terminal 1: Identity Service (Port 5242)
dotnet run --project src/Services/Identity/Identity.API/Identity.API.csproj

# Terminal 2: Assessment Service (Port 5202)
dotnet run --project src/Services/Assessment/Assessment.API/Assessment.API.csproj

# Terminal 3: API Gateway (Port 5130)
dotnet run --project src/ApiGateway/ApiGateway.csproj
```

Once running, access the aggregated Swagger API portal at:  
👉 **`http://localhost:5130/swagger`**

---

## 🔒 Configuration & Secrets Management

To run against a real SQL Server database, **never commit connection strings to source control**. Use .NET User Secrets or Environment Variables:

### Setting Secrets via .NET CLI:
```bash
# Identity Database Connection String
dotnet user-secrets set "ConnectionStrings:IdentityDb" "Server=YOUR_SERVER;Database=TheInterview_Identity;Trusted_Connection=True;" --project src/Services/Identity/Identity.API/Identity.API.csproj

# Assessment Database Connection String
dotnet user-secrets set "ConnectionStrings:AssessmentDb" "Server=YOUR_SERVER;Database=TheInterview_Assessment;Trusted_Connection=True;" --project src/Services/Assessment/Assessment.API/Assessment.API.csproj

# JWT Secret Key
dotnet user-secrets set "JwtSettings:SecretKey" "your_super_secret_key_at_least_32_chars_long!" --project src/Services/Identity/Identity.API/Identity.API.csproj
```

---

## 📄 License
This project is licensed under the MIT License.
