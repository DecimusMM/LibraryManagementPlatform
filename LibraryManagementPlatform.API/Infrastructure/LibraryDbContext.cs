using LibraryManagementPlatform.API.Models;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementPlatform.API.Infrastructure;

public class LibraryDbContext(DbContextOptions<LibraryDbContext> options) : DbContext(options)
{
    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Author> Authors => Set<Author>();
    public DbSet<Book> Books => Set<Book>();
    
    
}