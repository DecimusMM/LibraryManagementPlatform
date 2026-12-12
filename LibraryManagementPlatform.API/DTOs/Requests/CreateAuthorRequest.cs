using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace LibraryManagementPlatform.API.DTOs.Requests;

public record CreateAuthorRequest
{
    [Required]
    [MaxLength(50)]
    //[JsonPropertyName("firstName")] // Prevents JSON response name from changing
    public required string FirstName { get; init; }
    [Required]
    [MaxLength(50)]
    public required string LastName { get; init; }
    [Range(-2000, 2026)]
    public int? YearOfBirth { get; init; }
}
