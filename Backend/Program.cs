using Backend.Data;
using Backend.Models;
using Backend.Services;
using Microsoft.EntityFrameworkCore;
using System.Text;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddDbContext<ClinicContext>(opt => opt.UseSqlite("Data Source=clinic.db"));
builder.Services.AddScoped<ICurrentContext, CurrentContext>();
builder.Services.AddCors();

var app = builder.Build();
app.UseCors(b => b.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader());

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ClinicContext>();
    db.Database.EnsureDeleted();
    db.Database.EnsureCreated();
    if (!db.Tenants.Any())
    {
        var tId = Guid.NewGuid();
        db.Tenants.Add(new Tenant { Id = tId, Name = "Main Clinic" });
        db.Branches.AddRange(
            new Branch { Id = Guid.NewGuid(), TenantId = tId, Name = "Branch A" },
            new Branch { Id = Guid.NewGuid(), TenantId = tId, Name = "Branch B" }
        );
        db.Users.Add(new User { Id = Guid.NewGuid(), TenantId = tId, Role = "Admin" });
        db.SaveChanges();
    }
    Console.WriteLine($"ADMIN ID: {db.Users.First(u => u.Role == "Admin").Id}");
}

app.Use(async (ctx, next) => {
    if (ctx.Request.Path.StartsWithSegments("/api"))
    {
        var uIdStr = ctx.Request.Headers["X-User-Id"].FirstOrDefault();
        if (Guid.TryParse(uIdStr, out var uId))
        {
            var db = ctx.RequestServices.GetRequiredService<ClinicContext>();
            var user = await db.Users.IgnoreQueryFilters().FirstOrDefaultAsync(u => u.Id == uId);
            if (user != null) ctx.RequestServices.GetRequiredService<ICurrentContext>().Set(user.TenantId, user.Id, user.Role);
            else { ctx.Response.StatusCode = 401; return; }
        }
        else { ctx.Response.StatusCode = 401; return; }
    }
    await next();
});

var api = app.MapGroup("/api");

api.MapGet("/patients", async (Guid? branchId, ClinicContext db) => {
    var query = db.Patients.OrderByDescending(p => p.CreatedAt).AsQueryable();
    if (branchId.HasValue) query = query.Where(p => p.PrimaryBranchId == branchId);
    return Results.Ok(await query.ToListAsync());
});

api.MapGet("/branches", async (ClinicContext db) => Results.Ok(await db.Branches.ToListAsync()));

api.MapPost("/patients", async (Patient p, ClinicContext db, ICurrentContext ctx) => {
    if (ctx.Role == "Viewer") return Results.Forbid();
    p.TenantId = ctx.TenantId; // Tenant safe [cite: 11]
    try
    {
        db.Patients.Add(p);
        await db.SaveChangesAsync();
        return Results.Created($"/api/patients/{p.Id}", p);
    }
    catch { return Results.BadRequest(new { error = "Duplicate phone number in tenant." }); }
});

api.MapPost("/appointments", async (Appointment a, ClinicContext db, ICurrentContext ctx) => {
    if (ctx.Role == "Viewer") return Results.Forbid();
    a.TenantId = ctx.TenantId;
    try
    {
        db.Appointments.Add(a);
        await db.SaveChangesAsync();

        return Results.Created($"/api/appointments/{a.Id}", a);
    }
    catch { return Results.BadRequest(new { error = "Duplicate booking." }); }
});

app.Run();