/*
 *
 * AspNetCore API Template
 * Copyright (C) 2020-26 Alessio Saltarin
 * MIT License - see LICENSE file
 *
 */

using AspNetCoreAPI.Components;
using AspNetCoreAPI.Models;
using AspNetCoreAPI.Services;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Razor services 
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// Add services to the container.
builder.Services.AddScoped<IPersonService, PersonService>();
builder.Services.AddScoped<IPhoneService, PhoneService>();

// Add controllers
builder.Services.AddControllers();

// RFC 9457 problem details for error responses
builder.Services.AddProblemDetails();

// OpenAPI Service
builder.Services.AddOpenApi();

// Routing must be lowercase
builder.Services.AddRouting(options => options.LowercaseUrls = true);

// Health checks
builder.Services.AddHealthChecks();

// Entity Framework
builder.Services.AddDbContext<DataContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.")));

var app = builder.Build();

// Create and migrate the database on startup
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<DataContext>();
    await db.Database.MigrateAsync();
}

// Anti-forgery
app.UseAntiforgery();

// Routing and endpoints
app.MapOpenApi();
app.MapScalarApiReference(options => options.WithTitle("AspNet Core 10 API"));
app.MapStaticAssets();
app.MapControllers();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();
app.MapHealthChecks("/healthz");

app.Run();

// The following is needed to make the app work with Unit Tests project AspNetCoreAPI.Tests
public partial class Program { }

