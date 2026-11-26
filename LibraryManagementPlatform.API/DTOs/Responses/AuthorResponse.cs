namespace LibraryManagementPlatform.API.DTOs.Responses;

public record AuthorResponse
{
    public required Guid Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public int? YearOfBirth { get; init; }
}