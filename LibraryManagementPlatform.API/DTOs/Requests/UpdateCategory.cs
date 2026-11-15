namespace LibraryManagementPlatform.API.DTOs.Requests;

public record UpdateCategory
{
    public required string Name { get; init; }
}