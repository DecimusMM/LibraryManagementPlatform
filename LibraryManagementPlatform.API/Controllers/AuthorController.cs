using LibraryManagementPlatform.API.DTOs.Requests;
using LibraryManagementPlatform.API.DTOs.Responses;
using LibraryManagementPlatform.API.Infrastructure;
using LibraryManagementPlatform.API.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementPlatform.API.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AuthorsController(LibraryDbContext context) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType(typeof(List<GetAuthor>), 200)]
    public async Task<ActionResult<List<GetAuthor>>> GetAll()
    {
        var response = await context.Authors
            .Select(x => new GetAuthor
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                YearOfBirth = x.YearOfBirth
            })
            .ToListAsync();
        return Ok(response);
    }
    
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(GetAuthor), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult<GetAuthor>> GetById(int id)
    {
        var response = await context.Authors
            .Where(x => x.Id == id)
            .Select(x => new GetAuthor
            {
                Id = x.Id,
                FirstName = x.FirstName,
                LastName = x.LastName,
                YearOfBirth = x.YearOfBirth
            })
            .FirstOrDefaultAsync();
        if (response == null)
        {
            return Problem(
                detail: $"An author with Id {id} has not been found!",
                statusCode: 404);
        }
        return Ok(response);
    }
    
    [HttpPost]
    [ProducesResponseType(typeof(GetAuthor), 201)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<ActionResult<GetAuthor>> Create(CreateAuthor a)
    {
        if (string.IsNullOrWhiteSpace(a.FirstName) || string.IsNullOrWhiteSpace(a.LastName))
        {
            return Problem(
                detail: "Author's name cannot be empty!",
                statusCode: 400);
        }

        var newAuthor = new Author
        {
            FirstName = a.FirstName,
            LastName = a.LastName,
            YearOfBirth = a.YearOfBirth
        };
        
        context.Authors.Add(newAuthor);
        await context.SaveChangesAsync();

        var response = MapToGetAuthor(newAuthor);

        return CreatedAtAction(nameof(GetById),
            new { id = newAuthor.Id },
            response
        );
    }

    [HttpPut("{id:int}")]
    [ProducesResponseType(typeof(GetAuthor), 200)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    [ProducesResponseType(typeof(ProblemDetails), 400)]
    public async Task<ActionResult<GetAuthor>> Update(int id, UpdateAuthor a)
    {
        if (string.IsNullOrWhiteSpace(a.FirstName) || string.IsNullOrWhiteSpace(a.LastName))
        {
            return Problem(
                detail: "Author's name cannot be empty!",
                statusCode: 400);
        }

        var existingAuthor = await context.Authors.FindAsync(id);
        if (existingAuthor == null)
        {
            return Problem(
                detail: $"An author with Id {id} has not been found!",
                statusCode: 404);
        }

        existingAuthor.FirstName = a.FirstName;
        existingAuthor.LastName = a.LastName;
        existingAuthor.YearOfBirth = a.YearOfBirth;

        await context.SaveChangesAsync();
        
        return Ok(MapToGetAuthor(existingAuthor));
    }
    
    [HttpDelete("{id:int}")]
    [ProducesResponseType(204)]
    [ProducesResponseType(typeof(ProblemDetails), 404)]
    public async Task<ActionResult> Delete(int id)
    {
        var existingAuthor = await context.Authors.FindAsync(id);
        if (existingAuthor == null)
        {
            return Problem(
                detail: $"An author with Id {id} has not been found!",
                statusCode: 404);
        }

        context.Authors.Remove(existingAuthor);
        await context.SaveChangesAsync();
        
        return NoContent();
    }

    private static GetAuthor MapToGetAuthor(Author author) => new()
    {
        Id = author.Id,
        FirstName = author.FirstName,
        LastName = author.LastName,
        YearOfBirth = author.YearOfBirth
    };//Remove if better reduce is found 
}
