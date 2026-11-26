namespace LibraryManagementPlatform.API.Models;

public class Author
{
    public Guid Id { get; set; }
    public required string FirstName { get; set; }
    public required string LastName{ get; set; }
    public int? YearOfBirth { get; set; }

    //Many-to-many relation
    public ICollection<Book> Books { get; set; } = [];
}