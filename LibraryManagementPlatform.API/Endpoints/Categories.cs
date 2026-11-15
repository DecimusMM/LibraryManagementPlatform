using LibraryManagementPlatform.API.DTOs.Requests;
using LibraryManagementPlatform.API.DTOs.Responses;
using LibraryManagementPlatform.API.Infrastructure;
using LibraryManagementPlatform.API.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementPlatform.API.Endpoints;

public static class Categories
{
    private static async Task<Ok<List<GetCategory>>> GetAll(LibraryDbContext context)
    {
        var response = await context.Categories.Select(x => new GetCategory
        {
            Id = x.Id,
            Name = x.Name
        }).ToListAsync();// ef core automatically turns tracking off because
        //"GetCategory" is not an DB entity!"
        
        return  TypedResults.Ok(response);
    }
    
    private static async Task<Results<Ok<GetCategory>, ProblemHttpResult>> GetById(
        LibraryDbContext context,
        Guid id)
    {
        var category = await context.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);
        if(category == null) return TypedResults.Problem(
                detail: $"Category with id \"{id}\" has not been found!",
                statusCode: 404);

        var response = new GetCategory { Id = category.Id, Name = category.Name };
        
        return TypedResults.Ok(response);
    }
    
    private static async Task<Results<CreatedAtRoute<GetCategory>, ProblemHttpResult>> Create(
        LibraryDbContext context,
        CreateCategory category)
    {
        if (string.IsNullOrWhiteSpace(category.Name))
        {
            return TypedResults.Problem(
                    detail:"A category name can not be empty!",
                    statusCode:400
                );
        }
        
        if (await context.Categories.AnyAsync(x=> x.Name ==  category.Name))
        {
            return TypedResults.Problem(
                    detail: $"A category with a name \"{category.Name}\" already exists.",
                    statusCode: 409
                );
        }

        var newCategory = new Category { Name = category.Name };
        context.Categories.Add(newCategory);
        await context.SaveChangesAsync();

        var response = new GetCategory { Id = newCategory.Id, Name = newCategory.Name};
        
        return TypedResults.CreatedAtRoute(
                response,
                "GetCategoryById",
                new {id = newCategory.Id}
                );
    }

    private static async Task<Results<Ok<GetCategory>, ProblemHttpResult>> Update(
        LibraryDbContext context,
        UpdateCategory updatedCategory,
        Guid id)
    {
        if (string.IsNullOrWhiteSpace(updatedCategory.Name)) return TypedResults.Problem(
            detail:"A category name can not be empty!",
            statusCode:400
        );

        var existingCategory = await context.Categories.FindAsync(id);
        
        if (existingCategory == null) return TypedResults.Problem(
            detail: $"A category with id \"{id}\" does not exists!",
            statusCode: 404
        );   
        
        if (await context.Categories.AnyAsync(x=> x.Name == updatedCategory.Name && x.Id !=id)) return TypedResults.Problem(
            detail: $"A category with a name \"{updatedCategory.Name}\" already exists.",
            statusCode: 409
        );
        
        existingCategory.Name = updatedCategory.Name;
        await context.SaveChangesAsync();

        var response = new GetCategory {Id = existingCategory.Id, Name = existingCategory.Name};
        
        return TypedResults.Ok(response);
    }
    
    
    private static async Task<Results<NoContent, ProblemHttpResult>> Delete(
        LibraryDbContext context,
        Guid id)
    {
        var existingCategory = await context.Categories.FindAsync(id);
        
        if (existingCategory == null) return TypedResults.Problem(
            detail: $"A category with id \"{id}\" does not exists!",
            statusCode: 404
        );
        
        context.Categories.Remove(existingCategory);
        await context.SaveChangesAsync();
        
        return TypedResults.NoContent();
    }
    
    public static void MapCategoryEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app
            .MapGroup("/api/categories")
            .WithTags("Categories");
        group.MapGet("/", GetAll)/*.Produces<Category>(200)*/;
        group.MapGet("/{id:guid}", GetById).WithName("GetCategoryById").ProducesProblem(404);
        group.MapPost("/", Create).ProducesProblem(400).ProducesProblem(409);
        group.MapPut("/{id:guid}", Update).ProducesProblem(400).ProducesProblem(404).ProducesProblem(409);
        group.MapDelete("/{id:guid}", Delete).ProducesProblem(404);
    }
}
