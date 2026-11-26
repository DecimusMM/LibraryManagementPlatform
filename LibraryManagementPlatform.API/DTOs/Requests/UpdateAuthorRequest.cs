using System.ComponentModel.DataAnnotations;

namespace LibraryManagementPlatform.API.DTOs.Requests;

public record UpdateAuthorRequest
{
    [Required]
    [MaxLength(50)]
    public required string FirstName { get; init; }
    [Required]
    [MaxLength(50)]
    public required string LastName { get; init; }
    [Range(-2000, 2026)]
    public int? YearOfBirth { get; init; }
}
