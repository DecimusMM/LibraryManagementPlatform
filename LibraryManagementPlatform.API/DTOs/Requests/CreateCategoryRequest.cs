namespace LibraryManagementPlatform.API.DTOs.Requests;

public record CreateCategoryRequest
{
    public required string Name { get; init; }
}