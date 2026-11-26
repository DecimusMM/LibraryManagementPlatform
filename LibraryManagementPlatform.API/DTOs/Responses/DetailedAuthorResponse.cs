namespace LibraryManagementPlatform.API.DTOs.Responses;

public record DetailedAuthorResponse
{
    public required Guid Id { get; init; }
    public required string FirstName { get; init; }
    public required string LastName { get; init; }
    public int? YearOfBirth { get; init; }
    
    //
    public ICollection<AuthorBookResponse> Books { get; set; } = [];
}