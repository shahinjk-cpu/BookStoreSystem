using BookStoreSystem.Data;
using BookStoreSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreSystem.Services;

/// <summary>
/// Provides operations for managing genres and viewing books by genre.
/// </summary>
public class GenreService
{
    private readonly BookStoreDbContext _context;

    public GenreService(BookStoreDbContext context)
    {
        _context = context;
    }

    public Genre AddGenre(string name, string? description = null)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Janr adı boş ola bilməz.");

        var normalized = name.Trim();
        if (_context.Genres.Any(g => g.Name.ToLower() == normalized.ToLower()))
            throw new InvalidOperationException($"'{normalized}' janrı artıq mövcuddur.");

        var genre = new Genre
        {
            Name = normalized,
            Description = string.IsNullOrWhiteSpace(description) ? null : description.Trim()
        };

        _context.Genres.Add(genre);
        _context.SaveChanges();
        return genre;
    }

    public List<Genre> GetAllGenres()
    {
        return _context.Genres
            .Include(g => g.Books)
            .OrderBy(g => g.Id)
            .ToList();
    }

    public Genre? GetGenreWithBooks(int genreId)
    {
        return _context.Genres
            .Include(g => g.Books)
                .ThenInclude(b => b.Author)
            .FirstOrDefault(g => g.Id == genreId);
    }
}
