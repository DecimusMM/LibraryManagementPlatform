namespace LibraryManagementPlatform.API.DTOs.Responses;

public record BookResponse
{
    public required Guid Id { get; init; }
    public required string Title { get; init; }
    public required int AvailableCopies { get; init; }
    public required int TotalCopies { get; init; }
    public required Guid CategoryId { get; init; }
    public required string CategoryName { get; init; }

    //
    public ICollection<BookAuthorResponse> Authors { get; init; } = [];
}