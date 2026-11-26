namespace LibraryManagementPlatform.API.Models;

public class Book
{
    public Guid Id { get; set; }
    public required string Title { get; set; }
    public int AvailableCopies { get; set; }
    public required int TotalCopies { get; set; }

    //One-to-many relation, each book must have one category
    public required Guid CategoryId { get; set; }
    public Category? Category { get; set; }

    //Many-to-many relation
    public ICollection<Author> Authors { get; set; } = [];
}