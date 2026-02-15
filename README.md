# Clinic POS Platform - Technical Assessment

A thin vertical slice of a multi-tenant, multi-branch B2B Clinic POS platform. This project demonstrates a tenant-safe architecture using **Modern .NET 10** and a **Next.js** frontend.

## 🏗️ Architecture & Scenario Support (Section E2)
* **Tenant Isolation:** Enforced via EF Core Global Query Filters. All database queries are automatically scoped to the `TenantId` of the authenticated user to prevent cross-tenant data exposure.
* **B2B Multi-Branch Logic:** Supports the "1 Tenant → Many Branches" scenario. Patients belong to one tenant and can be filtered by their primary branch in the UI.
* **Concurrency-Safe Bookings (Section C2):** Implemented a Database Unique Composite Index (`TenantId`, `PatientId`, `BranchId`, `StartAt`) to prevent duplicate appointments at the engine level.

## 🛠️ Technology Stack
* **Backend:** .NET 10 Minimal APIs, Entity Framework Core.
* **Frontend:** Next.js 15, Tailwind CSS.
* **Infrastructure:** Docker Compose (PostgreSQL, Redis, RabbitMQ).

## 🚀 Execution Instructions

### 1. Backend Setup
The backend is configured to use **SQLite** (`clinic.db`) for rapid local evaluation without full infrastructure setup.
* Navigate to `/Backend` and run: `dotnet run`.
* The application will automatically run `db.Database.EnsureCreated()` to scaffold the schema.
* **Authentication:** Use the `X-User-Id` header. Seeded Admin/Viewer IDs are printed in the console on startup.

### 2. Frontend Setup
* Navigate to `/frontend` and run: `npm install` then `npm run dev`.
* The UI includes a Branch filter dropdown to demonstrate multi-branch data isolation.

### 3. Docker (Optional)
A `docker-compose.yml` is provided to spin up the mandatory PostgreSQL, Redis, and RabbitMQ services as per the assignment constraints.

## 📄 Documentation
* **AI_PROMPTS.md:** Mandatory documentation detailing AI usage, architectural decisions, and tactical pivots to meet the 90-minute deadline.