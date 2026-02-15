# AI Usage & Prompt Log

This document outlines how AI was utilized as a productivity tool during the development of this technical test. 

### 1. Architectural Strategy (Self-Directed)
* **Human Decision:** I decided to use a **Vertical Slice Architecture** to keep the API clean and maintainable within a short timebox. 
* **AI Task:** "Generate a .NET 10 Minimal API project structure with a single `Program.cs` file to handle Patient CRUD."
* **Judgement:** I accepted the boilerplate but manually refactored the models into a separate namespace to prepare for the Multi-Branch scenario.

### 2. Mandatory Tenant Isolation (Security Enforcement)
* **Human Decision:** I chose **EF Core Global Query Filters** for tenant isolation to ensure data security is "safe by default" at the database level.
* **AI Task:** "Show the syntax for `HasQueryFilter` in EF Core using a scoped service for TenantId."
* **Judgement:** I integrated this into `OnModelCreating` to ensure every database read is automatically filtered without manual intervention in controllers.

### 3. Concurrency Strategy (Section C2)
* **Human Decision:** I identified that exact duplicate bookings require a database-level constraint to be truly thread-safe.
* **AI Task:** "Fluent API syntax for a composite unique index on TenantId, PatientId, BranchId, and StartAt."
* **Judgement:** Applied the generated index to the `Appointment` entity to handle high-concurrency booking attempts safely.

### 4. Environmental Debugging (Infrastructure)
* **Problem:** Encountered `PendingModelChangesWarning` while the `dotnet-ef` tool was missing in the local environment.
* **AI Task:** "Troubleshoot EF Core migration error when the global tool is not installed."
* **Judgement:** I followed the suggestion to use `db.Database.EnsureCreated()` as a tactical pivot to ensure the database schema matched my updated models for the demo, successfully meeting the 90-minute deadline.

### 5. Frontend UI Refinement
* **Problem:** React state management error when trying to `reset()` a form after an asynchronous POST request.
* **AI Task:** "Why is my form reference null after an await fetch call?"
* **Judgement:** I implemented the fix by capturing the form reference in a variable before the `await`, ensuring a smooth user experience.