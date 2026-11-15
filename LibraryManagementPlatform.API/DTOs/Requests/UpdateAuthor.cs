namespace LibraryManagementPlatform.API.DTOs.Requests;

public record UpdateAuthor
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public int? YearOfBirth { get; init; }
}
