using LibraryManagementPlatform.API.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace LibraryManagementPlatform.API.Infrastructure;

public static class DataSeeder
{
    public static async Task SeedAsync(IServiceProvider provider)
    {
        using var scope = provider.CreateScope();
        var context = scope.ServiceProvider.GetRequiredService<LibraryDbContext>();

        if (!await context.Categories.AnyAsync())
        {
            var categories = new List<Category>
            {
                new() { Name = "Science Fiction" },
                new() { Name = "Fantasy" },
                new() { Name = "Mystery" },
                new() { Name = "Historical Fiction" },
                new() { Name = "Non-Fiction" }
            };

            await context.Categories.AddRangeAsync(categories);
            await context.SaveChangesAsync();
        }

        if (!await context.Authors.AnyAsync())
        {
            var authors = new List<Author>
            {
                new() { FirstName = "George", LastName = "Orwell", YearOfBirth = 1903 },
                new() { FirstName = "J.R.R.", LastName = "Tolkien", YearOfBirth = 1892 },
                new() { FirstName = "Arthur Conan", LastName = "Doyle", YearOfBirth = 1859 },
                new() { FirstName = "Agatha", LastName = "Christie", YearOfBirth = 1890 },
                new() { FirstName = "Ernest", LastName = "Hemingway", YearOfBirth = 1899 }
            };

            await context.Authors.AddRangeAsync(authors);
            await context.SaveChangesAsync();
        }
    }
}
