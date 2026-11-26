namespace LibraryManagementPlatform.API.DTOs.Responses;

public class BookAuthorResponse
{
    public required Guid Id { get; init; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}