using FluentValidation;
using LibraryManagementPlatform.API.DTOs.Requests;
using LibraryManagementPlatform.API.DTOs.Responses;
using LibraryManagementPlatform.API.Extensions;
using LibraryManagementPlatform.API.Filters;
using LibraryManagementPlatform.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementPlatform.API.Mapping;
using LibraryManagementPlatform.API.Models;

namespace LibraryManagementPlatform.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BookController(LibraryDbContext context,
    BookMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<BookResponse>), 200)]
    public async Task<ActionResult<List<BookResponse>>> GetAll(
        [FromQuery] int pageNumber = 1,
        [FromQuery] int pageSize = 10)
    {
        // Eager loading
        var books = await context.Books.AsNoTracking()
            .Include(book => book.Category)
            .Include(book=> book.Authors)
            .OrderBy(book => book.Id)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();
        
        var response = books
            .Select(mapper.ToResponse)
            .ToList();
        return Ok(response);
    }
    
    [HttpGet("{id:Guid}")]
    [ProducesResponseType(typeof(BookResponse), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<BookResponse>> GetById(Guid id)
    {
        var book = await context.Books
            .AsNoTracking()
            .Include(book => book.Category)
            .Include(book=> book.Authors)
            .FirstOrDefaultAsync(x=> x.Id == id);
        if (book == null) return Problem(
            detail: $"A book with Id {id} has not been found!",
            statusCode: 404);
        
        return Ok(mapper.ToResponse(book));
    }
    
    [HttpPost]
    [ProducesResponseType(typeof(BookResponse), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<ActionResult<BookResponse>> Create(CreateBookRequest request)
    { 
        var category = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(category =>
                category.Id == request.CategoryId);
        
        if (category is null) return Problem(
            detail: $"A category with Id {request.CategoryId} does not exist!",
            statusCode: StatusCodes.Status400BadRequest
        );

        List<Guid> uniqueAuthorIds = request.AuthorIds.Distinct().ToList();
        
        var authors = await context.Authors
            .Where(author => uniqueAuthorIds.Contains(author.Id))
            .ToListAsync();

        if (authors.Count != request.AuthorIds.Count ) return Problem(
            detail: "One or more of the authors could not be found.",
            statusCode: StatusCodes.Status400BadRequest
        );
        
        var book = mapper.ToEntity(request);
        book.AvailableCopies = book.TotalCopies;
        book.Authors = authors; // AuthorBook table insertion
        
        context.Books.Add(book);
        await context.SaveChangesAsync();
        
        book.Category = category;

        var response = mapper.ToResponse(book);

        return CreatedAtAction(nameof(GetById),
            new { id = book.Id },
            response
        );
    }

    [HttpPut("{id:Guid}")]
    [ProducesResponseType(typeof(BookResponse), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<ActionResult<BookResponse>> Update(Guid id, UpdateBookRequest request)
    {
        var book = await context.Books
            .Include(book => book.Authors)
            .FirstOrDefaultAsync(book => book.Id == id);
        
        if (book == null) return Problem(
            detail: $"A book with Id {id} has not been found!",
            statusCode: 404
        );
        
        var category = await context.Categories
            .AsNoTracking()
            .FirstOrDefaultAsync(category =>
                category.Id == request.CategoryId);
        
        if (category is null) return Problem(
            detail: $"A category with Id {request.CategoryId} does not exist!",
            statusCode: StatusCodes.Status400BadRequest
        );

        var uniqueAuthorIds = request.AuthorIds.Distinct().ToList();
        
        var authors = await context.Authors
            .Where(author => uniqueAuthorIds.Contains(author.Id))
            .ToListAsync();

        if (authors.Count != request.AuthorIds.Count ) return Problem(
            detail: "One or more of the authors could not be found.",
            statusCode: StatusCodes.Status400BadRequest
        );
        

        
        UpdateAvailableCopies(request, book);
        mapper.UpdateEntity(request, book);
        book.Authors = authors; //Updating authors in junction table
        
        await context.SaveChangesAsync();

        book.Category = category;
        
        return Ok(mapper.ToResponse(book));
    }

    private static void UpdateAvailableCopies(UpdateBookRequest request, Book book)
    {
        var oldTotalCopies = book.TotalCopies;
        var newTotalCopies = request.TotalCopies;
        var totalCopiesDelta = newTotalCopies - oldTotalCopies;
        
        if (totalCopiesDelta > 0)
        {
            book.AvailableCopies += totalCopiesDelta;
        }
        else if(totalCopiesDelta < 0)
        {
            //TODO: once Loans are implemented, add a check here to ensure 
            // that totalCopies cannot be reduced below the number of active loans
            
            book.AvailableCopies += totalCopiesDelta;
        }
    }

    [HttpDelete("{id:Guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult> Delete(Guid id)
    {
        var book = await context.Books.FindAsync(id);
        
        if (book == null) return Problem(
            detail: $"A book with Id {id} has not been found!",
            statusCode: 404
        );
        
        context.Books.Remove(book);
        await context.SaveChangesAsync();
        
        return NoContent();
    }
}
