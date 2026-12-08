using BookStoreSystem.Data;
using BookStoreSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreSystem.Services;

/// <summary>
/// Provides operations for managing authors and viewing their books.
/// </summary>
public class AuthorService
{
    private readonly BookStoreDbContext _context;

    public AuthorService(BookStoreDbContext context)
    {
        _context = context;
    }

    public Author AddAuthor(string fullName, string? country = null, int? birthYear = null)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Müəllifin adı boş ola bilməz.");

        var author = new Author
        {
            FullName = fullName.Trim(),
            Country = string.IsNullOrWhiteSpace(country) ? null : country.Trim(),
            BirthYear = birthYear
        };

        _context.Authors.Add(author);
        _context.SaveChanges();
        return author;
    }

    public List<Author> GetAllAuthors()
    {
        return _context.Authors
            .Include(a => a.Books)
            .OrderBy(a => a.Id)
            .ToList();
    }

    public Author? GetAuthorWithBooks(int authorId)
    {
        return _context.Authors
            .Include(a => a.Books)
                .ThenInclude(b => b.Genre)
            .FirstOrDefault(a => a.Id == authorId);
    }
}
