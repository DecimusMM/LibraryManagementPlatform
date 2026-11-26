namespace LibraryManagementPlatform.API.DTOs.Requests;

public record UpdateCategoryRequest
{
    public required string Name { get; init; }
}