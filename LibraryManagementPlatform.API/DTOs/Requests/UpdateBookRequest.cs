using System.ComponentModel.DataAnnotations;

namespace LibraryManagementPlatform.API.DTOs.Requests;

public record UpdateBookRequest
{
    [Required] [MaxLength(200)] public required string Title { get; init; }
    
    [Required]
    [Range(0, int.MaxValue)]
    public required int TotalCopies { get; init; }
    
    [Required]
    public required Guid CategoryId { get; init; }

    [Required] public required ICollection<Guid> AuthorIds { get; init; }

}