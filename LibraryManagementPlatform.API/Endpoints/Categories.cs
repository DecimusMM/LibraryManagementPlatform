using FluentValidation;
using LibraryManagementPlatform.API.DTOs.Requests;
using LibraryManagementPlatform.API.DTOs.Responses;
using LibraryManagementPlatform.API.Extensions;
using LibraryManagementPlatform.API.Filters;
using LibraryManagementPlatform.API.Infrastructure;
using LibraryManagementPlatform.API.Mapping;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;
    
namespace LibraryManagementPlatform.API.Endpoints;

public static class Categories
{
    private static async Task<Ok<List<CategoryResponse>>> GetAll(
        LibraryDbContext context,
        CategoryMapper mapper)
    {
        var response = await context.Categories
            .AsNoTracking()
            .Select(x => mapper.ToCategoryAuthor(x))
            .ToListAsync();
        
        return TypedResults.Ok(response);
    }
    
    private static async Task<Results<Ok<CategoryResponse>, ProblemHttpResult>> GetById(
        LibraryDbContext context,
        CategoryMapper mapper,
        Guid id)
    {
        var category = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(category => category.Id == id);
        
        if(category == null) return TypedResults.Problem(
            detail: $"Category with id \"{id}\" has not been found!",
            statusCode: 404
        );

        var response = mapper.ToCategoryAuthor(category);
        
        return TypedResults.Ok(response);
    }
    
    private static async Task<Results<CreatedAtRoute<CategoryResponse>, ProblemHttpResult>> Create(
        LibraryDbContext context,
        CategoryMapper mapper,
        CreateCategoryRequest request)
    {
        if (await context.Categories.AnyAsync(x=> x.Name ==  request.Name))
            return TypedResults.Problem(
                detail: $"A category with a name \"{request.Name}\" already exists.",
                statusCode: 409
            );
        
        var category = mapper.ToEntity(request);
        context.Categories.Add(category);
        await context.SaveChangesAsync();

        var response = mapper.ToCategoryAuthor(category);
        
        return TypedResults.CreatedAtRoute(
            response,
            "GetCategoryById",
            new {id = category.Id}
        );
    }

    private static async Task<Results<Ok<CategoryResponse>, ProblemHttpResult>> Update(
        LibraryDbContext context,
        CategoryMapper mapper,
        UpdateCategoryRequest request,
        Guid id)
    {
        var category = await context.Categories.FindAsync(id);
        
        if (category == null) return TypedResults.Problem(
            detail: $"A category with id \"{id}\" does not exists!",
            statusCode: 404
        );

        if (await context.Categories.AnyAsync(category =>
                category.Name == request.Name 
                && category.Id != id)) { //Allows to update with a same name, adds idempotency
            return TypedResults.Problem(
                detail: $"A category with a name \"{request.Name}\" already exists.",
                statusCode: 409);
        }

        mapper.UpdateEntity(request, category);
        await context.SaveChangesAsync();

        var response = mapper.ToCategoryAuthor(category);
        
        return TypedResults.Ok(response);
    }
    
    
    private static async Task<Results<NoContent, ProblemHttpResult>> Delete(
        LibraryDbContext context,
        Guid id)
    {
        var category = await context.Categories.FindAsync(id);
        
        if (category == null) return TypedResults.Problem(
            detail: $"A category with id \"{id}\" does not exists!",
            statusCode: 404
        );

        var hasBooks = await context.Books.AnyAsync(book => book.CategoryId == id);
        
        if (hasBooks) return TypedResults.Problem(
            detail: $"A category with id \"{id}\" has books assigned. Please remove or reassign them first.",
            statusCode: StatusCodes.Status409Conflict
        );
        
        context.Categories.Remove(category);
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
        group.MapPost("/", Create).AddEndpointFilter<ValidationFilter<CreateCategoryRequest>>().ProducesProblem(400).ProducesProblem(409);
        group.MapPut("/{id:guid}", Update).AddEndpointFilter<ValidationFilter<UpdateCategoryRequest>>().ProducesProblem(400).ProducesProblem(404).ProducesProblem(409);
        group.MapDelete("/{id:guid}", Delete).ProducesProblem(404).ProducesProblem(409);
    }
}
