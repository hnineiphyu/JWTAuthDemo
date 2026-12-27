## System Architecture

```mermaid
flowchart TD
    Client["API Client<br/>Swagger / Postman / HTTP Client"]

    subgraph API["JWTAuthDemo - ASP.NET Core Web API"]

        Middleware["Application Configuration & Middleware<br/>Program.cs | appsettings.json<br/>JWT Authentication & Authorization"]

        subgraph Controllers["Controller Layer"]
            UC["UserController"]
            PC["ProductController"]
        end

        subgraph Services["Service Layer"]
            TS["TokenService"]
        end

        subgraph Models["Models"]
            UM["User"]
            PM["Product"]
            RT["RefreshToken"]
            LR["LoginRequest"]
            TM["TokenModel"]
        end

        subgraph Data["Data Access Layer - EF Core"]
            DBContext["ApplicationDBContext"]
            Migration["EF Core Migrations"]
        end

        Middleware --> UC
        Middleware --> PC
        UC --> TS
        UC -.-> DBContext
        PC -.-> DBContext
        UC -.-> Models
        PC -.-> Models
        TS -.-> Models
        DBContext -.-> Models
        Migration -.-> DBContext
    end

    DB[("Database")]

    subgraph Tests["JWTAuthDemo.Tests"]
        UT["UserControllerTests"]
    end

    Client -->|HTTP Request / JWT| Middleware
    DBContext --> DB
    UT -.->|Unit Testing| UC

    classDef client fill:#475569,stroke:#334155,color:#fff
    classDef middleware fill:#6366f1,stroke:#4338ca,color:#fff
    classDef controller fill:#2563eb,stroke:#1d4ed8,color:#fff
    classDef service fill:#0d9488,stroke:#0f766e,color:#fff
    classDef model fill:#d97706,stroke:#b45309,color:#fff
    classDef data fill:#7c3aed,stroke:#6d28d9,color:#fff
    classDef test fill:#16a34a,stroke:#15803d,color:#fff

    class Client,DB client
    class Middleware middleware
    class UC,PC controller
    class TS service
    class UM,PM,RT,LR,TM model
    class DBContext,Migration data
    class UT test
```
