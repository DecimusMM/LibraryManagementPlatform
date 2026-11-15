namespace LibraryManagementPlatform.API.DTOs.Requests;

public record CreateCategory
{
    public required string Name { get; init; }
}