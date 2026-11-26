using System.Diagnostics;
using FluentValidation;
using LibraryManagementPlatform.API.Endpoints;
using LibraryManagementPlatform.API.Controllers;
using LibraryManagementPlatform.API.DTOs.Requests;
using LibraryManagementPlatform.API.Filters;
using LibraryManagementPlatform.API.Infrastructure;
using LibraryManagementPlatform.API.Mapping;
using LibraryManagementPlatform.API.Middleware;
using LibraryManagementPlatform.API.Validators.Authors;
using LibraryManagementPlatform.API.Validators.Categories;
using Microsoft.EntityFrameworkCore;
using Scalar.AspNetCore;


//===Service registration===
var builder = WebApplication.CreateBuilder(args);

builder.Services.AddOpenApi();
builder.Services.AddControllers();
builder.Services.AddRouting(x => x.LowercaseUrls = true);
builder.Services.AddScoped<AuthorMapper>();
builder.Services.AddScoped<CategoryMapper>();
builder.Services.AddScoped<BookMapper>();
var connectionString = builder.Configuration.GetConnectionString("Default");
builder.Services.AddDbContext<LibraryDbContext>(options => options.UseNpgsql(connectionString));
builder.Services.AddScoped<IValidator<CreateCategoryRequest>, CreateCategoryDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateCategoryRequest>, UpdateCategoryDtoValidator>();
builder.Services.AddScoped<IValidator<CreateAuthorRequest>, CreateAuthorDtoValidator>();
builder.Services.AddScoped<IValidator<UpdateAuthorRequest>, UpdateAuthorDtoValidator>();
builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();
builder.Services.AddScoped<LogActionFilter>();


//===Runtime behaviour registration===
var app = builder.Build();


//---Middleware registration---
app.UseExceptionHandler();
app.UseHttpsRedirection();
app.UseMiddleware<TimingMiddleware>();


//---Environment actions---
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
    app.UseHsts();
    await DataSeeder.SeedAsync(app.Services);
}


//---Endpoints registration---
app.MapControllers();
app.MapCategoryEndpoints();


app.Run();
