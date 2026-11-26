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
        
        if (!await context.Books.AnyAsync())
        {
            var sciFi = await context.Categories.FirstAsync(x => x.Name == "Science Fiction");
            var fantasy = await context.Categories.FirstAsync(x => x.Name == "Fantasy");
            var mystery = await context.Categories.FirstAsync(x => x.Name == "Mystery");
            var historicalFiction = await context.Categories.FirstAsync(x => x.Name == "Historical Fiction");
            var nonFiction = await context.Categories.FirstAsync(x => x.Name == "Non-Fiction");

            var orwell = await context.Authors.FirstAsync(x => x.LastName == "Orwell");
            var tolkien = await context.Authors.FirstAsync(x => x.LastName == "Tolkien");
            var doyle = await context.Authors.FirstAsync(x => x.LastName == "Doyle");
            var christie = await context.Authors.FirstAsync(x => x.LastName == "Christie");
            var hemingway = await context.Authors.FirstAsync(x => x.LastName == "Hemingway");

            var books = new List<Book>
            {
                new()
                {
                    Title = "1984",
                    AvailableCopies = 10,
                    TotalCopies = 10,
                    CategoryId = sciFi.Id,
                    Authors = [orwell]
                },
                new()
                {
                    Title = "Homage to Catalonia",
                    AvailableCopies = 5,
                    TotalCopies = 5,
                    CategoryId = nonFiction.Id,
                    Authors = [orwell]
                },
                new()
                {
                    Title = "The Hobbit",
                    AvailableCopies = 12,
                    TotalCopies = 15,
                    CategoryId = fantasy.Id,
                    Authors = [tolkien]
                },
                new()
                {
                    Title = "The Lord of the Rings",
                    AvailableCopies = 8,
                    TotalCopies = 10,
                    CategoryId = fantasy.Id,
                    Authors = [tolkien]
                },
                new()
                {
                    Title = "The Hound of the Baskervilles",
                    AvailableCopies = 6,
                    TotalCopies = 6,
                    CategoryId = mystery.Id,
                    Authors = [doyle]
                },
                new()
                {
                    Title = "A Study in Scarlet",
                    AvailableCopies = 7,
                    TotalCopies = 8,
                    CategoryId = mystery.Id,
                    Authors = [doyle]
                },
                new()
                {
                    Title = "Murder on the Orient Express",
                    AvailableCopies = 9,
                    TotalCopies = 10,
                    CategoryId = mystery.Id,
                    Authors = [christie]
                },
                new()
                {
                    Title = "And Then There Were None",
                    AvailableCopies = 11,
                    TotalCopies = 12,
                    CategoryId = mystery.Id,
                    Authors = [christie]
                },
                new()
                {
                    Title = "A Farewell to Arms",
                    AvailableCopies = 6,
                    TotalCopies = 8,
                    CategoryId = historicalFiction.Id,
                    Authors = [hemingway]
                },
                new()
                {
                    Title = "The Old Man and the Sea",
                    AvailableCopies = 10,
                    TotalCopies = 10,
                    CategoryId = historicalFiction.Id,
                    Authors = [hemingway]
                }
            };

            await context.Books.AddRangeAsync(books);
            await context.SaveChangesAsync();
        }
    }
}
