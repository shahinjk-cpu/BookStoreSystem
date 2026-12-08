using BookStoreSystem.Models;

namespace BookStoreSystem.Data;

/// <summary>
/// Ensures database creation and seeds initial sample data when empty.
/// </summary>
public static class DbInitializer
{
    public static void Initialize(BookStoreDbContext context)
    {
        context.Database.EnsureCreated();

        if (context.Authors.Any() || context.Genres.Any() || context.Books.Any())
        {
            return;
        }

        var authors = new List<Author>
        {
            new() { FullName = "Nizami Gəncəvi", Country = "Azərbaycan", BirthYear = 1141 },
            new() { FullName = "Mirzə Ələkbər Sabir", Country = "Azərbaycan", BirthYear = 1862 },
            new() { FullName = "Fyodor Dostoyevski", Country = "Rusiya", BirthYear = 1821 },
            new() { FullName = "George Orwell", Country = "Böyük Britaniya", BirthYear = 1903 },
            new() { FullName = "Robert C. Martin", Country = "ABŞ", BirthYear = 1952 }
        };
        context.Authors.AddRange(authors);
        context.SaveChanges();

        var genres = new List<Genre>
        {
            new() { Name = "Klassik Ədəbiyyat", Description = "Dünya və Azərbaycan klassik əsərləri" },
            new() { Name = "Distopiya", Description = "Gələcək cəmiyyət və siyasi fantastika" },
            new() { Name = "Poeziya", Description = "Şeir və poema topluları" },
            new() { Name = "Proqramlaşdırma", Description = "Software engineering və kodlaşdırma" }
        };
        context.Genres.AddRange(genres);
        context.SaveChanges();

        var books = new List<Book>
        {
            new()
            {
                Title = "Xəmsə (Seçmələr)",
                Price = 24.50m,
                Stock = 15,
                PublishedYear = 1200,
                AuthorId = authors[0].Id,
                GenreId = genres[2].Id
            },
            new()
            {
                Title = "Hophopnamə",
                Price = 16.00m,
                Stock = 20,
                PublishedYear = 1912,
                AuthorId = authors[1].Id,
                GenreId = genres[2].Id
            },
            new()
            {
                Title = "Cinayət və Cəza",
                Price = 18.90m,
                Stock = 12,
                PublishedYear = 1866,
                AuthorId = authors[2].Id,
                GenreId = genres[0].Id
            },
            new()
            {
                Title = "1984",
                Price = 14.50m,
                Stock = 25,
                PublishedYear = 1949,
                AuthorId = authors[3].Id,
                GenreId = genres[1].Id
            },
            new()
            {
                Title = "Clean Code",
                Price = 42.00m,
                Stock = 8,
                PublishedYear = 2008,
                AuthorId = authors[4].Id,
                GenreId = genres[3].Id
            }
        };
        context.Books.AddRange(books);
        context.SaveChanges();

        var customer = new Customer
        {
            FullName = "Əli Məmmədov",
            Email = "ali.mammadov@example.com",
            Phone = "+994 50 123 45 67",
            RegisteredAt = DateTime.Now
        };
        context.Customers.Add(customer);
        context.SaveChanges();
    }
}
