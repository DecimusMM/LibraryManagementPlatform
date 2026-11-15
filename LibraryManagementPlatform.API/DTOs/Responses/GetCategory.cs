namespace LibraryManagementPlatform.API.DTOs.Responses;

public record GetCategory
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
}