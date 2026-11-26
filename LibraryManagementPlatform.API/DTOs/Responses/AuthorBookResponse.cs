namespace LibraryManagementPlatform.API.DTOs.Responses;

public class AuthorBookResponse
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
}