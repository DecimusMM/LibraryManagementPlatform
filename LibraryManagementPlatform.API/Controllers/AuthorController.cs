using FluentValidation;
using LibraryManagementPlatform.API.DTOs.RequestParameters;
using LibraryManagementPlatform.API.DTOs.Requests;
using LibraryManagementPlatform.API.DTOs.Responses;
using LibraryManagementPlatform.API.Extensions;
using LibraryManagementPlatform.API.Filters;
using LibraryManagementPlatform.API.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using LibraryManagementPlatform.API.Mapping;

namespace LibraryManagementPlatform.API.Controllers;

[ServiceFilter(typeof(LogActionFilter))]
[ApiController]
[Route("api/[controller]")]
public class AuthorsController(LibraryDbContext context,
    AuthorMapper mapper) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<AuthorResponse>), 200)]
    public async Task<ActionResult<List<AuthorResponse>>> GetAll(
        [FromQuery] PaginationParameters pagination)
    {
        var totalCount = await context.Authors.CountAsync();
        var totalPages = (int)Math.Ceiling((double)totalCount/pagination.PageSize);
        
        var authors = await context.Authors.AsNoTracking()
            .OrderBy(author => author.Id)
            .Skip((pagination.PageNumber - 1) * pagination.PageSize)
            .Take(pagination.PageSize)
            .ToListAsync(); 
        
        var response = authors
            .Select(mapper.ToAuthorResponse)
            .ToList();

        Response.Headers.Append("X-Total-Count", totalCount.ToString());
        Response.Headers.Append("X-Total-Pages", totalPages.ToString());
        
        return Ok(response);
    }
    
    [HttpGet("{id:Guid}")]
    [ProducesResponseType(typeof(DetailedAuthorResponse), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<DetailedAuthorResponse>> GetById(Guid id)
    {
        var author = await context.Authors
            .AsNoTracking()
            .Include(author => author.Books) //Including data from a junction table
            .FirstOrDefaultAsync(author=> author.Id == id);
        
        if (author == null) return Problem(
                detail: $"An author with Id {id} has not been found!",
                statusCode: 404
        );
        
        return Ok(mapper.ToDetailedAuthorResponse(author));
    }
    
    [HttpPost]
    [ProducesResponseType(typeof(DetailedAuthorResponse), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<ActionResult<DetailedAuthorResponse>> Create(CreateAuthorRequest request)
    {
        var author = mapper.ToEntity(request);
        
        context.Authors.Add(author);
        await context.SaveChangesAsync();

        var response = mapper.ToDetailedAuthorResponse(author);

        return CreatedAtAction(nameof(GetById),
            new { id = author.Id },
            response
        );
    }

    [HttpPut("{id:Guid}")]
    [ProducesResponseType(typeof(DetailedAuthorResponse), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<ActionResult<DetailedAuthorResponse>> Update(Guid id, UpdateAuthorRequest request)
    {
        var author = await context.Authors
            .Include(author => author.Books)
            .FirstOrDefaultAsync(author => author.Id == id);
        
        if (author == null) return Problem(
            detail: $"An author with Id {id} has not been found!",
            statusCode: 404
        );
        
        mapper.UpdateEntity(request, author);

        await context.SaveChangesAsync();
        
        return Ok(mapper.ToDetailedAuthorResponse(author));
    }
    
    [HttpDelete("{id:Guid}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 409)]
    public async Task<ActionResult> Delete(Guid id)
    {
        var author = await context.Authors
            .Include(author => author.Books)
            .FirstOrDefaultAsync(author => author.Id == id);
        
        if (author == null) return Problem(
            detail: $"An author with Id {id} has not been found.",
            statusCode: 404
        );
        
        if (author.Books.Count != 0) return Problem(
            detail: $"An author with Id {id} has books assigned. Please remove or reassign them.",
            statusCode: StatusCodes.Status409Conflict
        );
        
        context.Authors.Remove(author);
        await context.SaveChangesAsync();
        
        return NoContent();
    }
}
