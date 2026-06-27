# Web Portfolio Tracker

A full-stack financial portfolio tracking dashboard built to demonstrate modern backend architecture and clean frontend integration. This project is a proof-of-concept (PoC) that tracks user assets, calculates profit/loss, and visualizes asset allocation.

##  Tech Stack

**Backend:**
* C# / .NET (Minimal APIs)
* Entity Framework Core & PostgreSQL
* MediatR (CQRS Pattern)
* FluentValidation
* JWT Authentication & BCrypt Password Hashing

**Frontend:**
* Vanilla JavaScript (No heavy frameworks)
* HTML5 / CSS3 (Custom Dark Theme with CSS Variables)
* Chart.js for data visualization

##  Architecture & Design Patterns

The backend is strictly structured around **Clean Architecture** principles to ensure separation of concerns:
* **Domain Layer:** Contains core entities (`User`, `Portfolio`, `Asset`, `Transaction`) and Enums.
* **Application Layer:** Business logic is handled via the **CQRS** pattern using MediatR. Validations are injected into the pipeline via Behaviors.
* **Infrastructure Layer:** EF Core DbContext, Repositories, JWT Generation, and external API simulations (e.g., Live Price Service).
* **Presentation (Web API):** Lightweight Minimal APIs mapping HTTP requests to MediatR commands/queries. Dependency Inversion is heavily utilized here.

##  Features

* **Secure Authentication:** User registration and login protected by JWT and hashed passwords.
* **Portfolio Management:** Users can add new assets (stocks/crypto) to the system.
* **Transaction Logging:** Buy/sell transactions are securely stored and tied to specific user portfolios.
* **Dynamic Valuation:** Calculates Total Invested Amount and Real-time Profit/Loss.
* **Interactive UI:** A fully custom, dark-mode dashboard with real-time dynamic donut charts.

## How to Run Locally

1. **Database Setup:** Ensure PostgreSQL is running locally on port `5432` with the default user `postgres` and password `postgres`.
2. **Apply Migrations:**
   ```bash
   dotnet ef database update --project src/WebPortfolioTracker.Infrastructure --startup-project src/WebPortfolioTracker.WebApi