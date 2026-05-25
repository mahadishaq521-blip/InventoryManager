// ============================================================
//  Program.cs  —  App entry point
//  Sets up the database, API, Swagger, and CORS, then starts.
// ============================================================

using Microsoft.EntityFrameworkCore;
using InventoryManager.Data;

var builder = WebApplication.CreateBuilder(args);

// 1. Register Controllers (enables our ProductsController)
builder.Services.AddControllers();

// 2. Register Swagger (API documentation at /swagger)
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// 3. Register SQL Server Database
//    Connection string is read from appsettings.json
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// 4. Register CORS — lets the frontend (on port 5500) call our API
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll", policy =>
        policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod());
});

var app = builder.Build();

// 5. Auto-create the database and run migrations on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    db.Database.Migrate();  // Creates DB + tables if they don't exist
}

// 6. Enable Swagger UI (only in development)
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
    // Swagger is at: http://localhost:5000/swagger
}

app.UseCors("AllowAll");         // Must be before MapControllers
app.UseAuthorization();
app.MapControllers();

app.Run();
// API is now running at: http://localhost:5000
