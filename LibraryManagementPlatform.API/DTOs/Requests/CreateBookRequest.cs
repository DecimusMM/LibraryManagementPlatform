using System.ComponentModel.DataAnnotations;
using LibraryManagementPlatform.API.Models;

namespace LibraryManagementPlatform.API.DTOs.Requests;

public record CreateBookRequest
{
    [Required]
    [MaxLength(200)]
    public required string Title { get; init; }
    
    [Required]
    [Range(0, int.MaxValue)]
    public required int TotalCopies { get; init; }
    
    [Required]
    public required Guid CategoryId { get; init; }
    
    [MinLength(1)] 
    public required ICollection<Guid> AuthorIds { get; init; }
}