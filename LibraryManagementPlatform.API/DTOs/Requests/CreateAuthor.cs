namespace LibraryManagementPlatform.API.DTOs.Requests;

public record CreateAuthor
{
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public int? YearOfBirth { get; init; }
}
