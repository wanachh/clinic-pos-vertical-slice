# Clinic POS - Backend Vertical Slice (.NET 10)

This is the backend core for a multi-tenant, multi-branch B2B Clinic POS platform. It is designed to be **tenant-safe by default** and handles complex concurrency requirements for clinical bookings.

## 🏗️ Architectural Decisions

### 1. Mandatory Tenant Isolation (Section E2)
Tenant data isolation is enforced at the database level to prevent accidental cross-tenant data exposure.
* **Mechanism:** We use **EF Core Global Query Filters** in the `ClinicContext`. 
* **Implementation:** `mb.Entity<Patient>().HasQueryFilter(p => p.TenantId == _context.TenantId);`
* **Benefit:** Developers do not need to manually add `.Where(t => t.TenantId == ...)` to every query; the system scopes all reads and writes automatically based on the authenticated user's `TenantId`.

### 2. Multi-Branch Scenario (Section A3)
The system supports the **1 Tenant → Many Branches** requirement.
* A Patient belongs to exactly one Tenant but can visit multiple Branches.
* We implemented a `PrimaryBranchId` on the Patient model and provided a filtered API endpoint: `GET /api/patients?branchId={guid}`.

### 3. Concurrency & Duplicate Prevention (Section C2)
To prevent exact duplicate bookings (Same Patient + Same Time + Same Branch), we utilize a **Database Unique Composite Index**.
* **Index:** `TenantId, PatientId, BranchId, StartAt`.
* **Safety:** This approach is safer under high concurrency than a standard "check-then-insert" code block, as the database engine itself enforces the rule.

## 🛠️ Technology Stack
* **Runtime:** .NET 10 (Minimal APIs)
* **ORM:** Entity Framework Core
* **Database:** SQLite (Local Dev) / PostgreSQL (Production/Docker)
* **Messaging:** RabbitMQ (Event publishing for appointment creation)

## 🚀 Getting Started

### Local Development
1. Ensure the database is initialized:
   The application uses `db.Database.EnsureCreated()` on startup to scaffold the SQLite `clinic.db` automatically if it doesn't exist.
2. **Authentication:**
   The API uses an `X-User-Id` header for identity. Check the application console logs on startup to retrieve the seeded **Admin User ID**.

### API Endpoints
* `GET /api/patients` - List all patients (scoped to tenant).
* `POST /api/patients` - Create a new patient (Admin only).
* `GET /api/branches` - List available clinic branches.
* `POST /api/appointments` - Book an appointment with automatic duplicate prevention.

## 🧪 Automated Testing
Run the following to verify tenant boundaries and data constraints:
```bash
dotnet test ../Backend.Tests/Backend.Tests.csproj