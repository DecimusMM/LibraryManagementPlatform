using LibraryManagementPlatform.API.Endpoints;
using LibraryManagementPlatform.API.Controllers;
using LibraryManagementPlatform.API.Infrastructure;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddRouting(x => x.LowercaseUrls = true);
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<LibraryDbContext>(options => options.UseNpgsql(connectionString));
var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseHsts();
    await DataSeeder.SeedAsync(app.Services);
}

app.UseHttpsRedirection();
app.MapControllers();
app.MapCategoryEndpoints();

app.Run();
