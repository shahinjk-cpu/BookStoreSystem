using BookStoreSystem.Data;
using BookStoreSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreSystem.Services;

/// <summary>
/// Provides CRUD and search operations for books.
/// </summary>
public class BookService
{
    private readonly BookStoreDbContext _context;

    public BookService(BookStoreDbContext context)
    {
        _context = context;
    }

    public Book AddBook(string title, decimal price, int stock, int authorId, int genreId, int? publishedYear = null)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new ArgumentException("Kitab adı boş ola bilməz.");
        if (price < 0)
            throw new ArgumentException("Qiymət mənfi ola bilməz.");
        if (stock < 0)
            throw new ArgumentException("Stok sayı mənfi ola bilməz.");

        if (!_context.Authors.Any(a => a.Id == authorId))
            throw new InvalidOperationException($"ID={authorId} olan müəllif tapılmadı.");
        if (!_context.Genres.Any(g => g.Id == genreId))
            throw new InvalidOperationException($"ID={genreId} olan janr tapılmadı.");

        var book = new Book
        {
            Title = title.Trim(),
            Price = price,
            Stock = stock,
            AuthorId = authorId,
            GenreId = genreId,
            PublishedYear = publishedYear
        };

        _context.Books.Add(book);
        _context.SaveChanges();
        return book;
    }

    public List<Book> GetAllBooks()
    {
        return _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .OrderBy(b => b.Id)
            .ToList();
    }

    public List<Book> SearchBooks(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return GetAllBooks();

        var term = query.Trim().ToLower();

        return _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .Where(b =>
                b.Title.ToLower().Contains(term) ||
                b.Author.FullName.ToLower().Contains(term) ||
                b.Genre.Name.ToLower().Contains(term))
            .OrderBy(b => b.Title)
            .ToList();
    }

    public Book? GetBookById(int id)
    {
        return _context.Books
            .Include(b => b.Author)
            .Include(b => b.Genre)
            .FirstOrDefault(b => b.Id == id);
    }

    public bool UpdateBook(int id, string? newTitle, decimal? newPrice, int? newStock)
    {
        var book = _context.Books.Find(id);
        if (book is null)
            return false;

        if (!string.IsNullOrWhiteSpace(newTitle))
            book.Title = newTitle.Trim();

        if (newPrice.HasValue)
        {
            if (newPrice.Value < 0)
                throw new ArgumentException("Qiymət mənfi ola bilməz.");
            book.Price = newPrice.Value;
        }

        if (newStock.HasValue)
        {
            if (newStock.Value < 0)
                throw new ArgumentException("Stok sayı mənfi ola bilməz.");
            book.Stock = newStock.Value;
        }

        _context.SaveChanges();
        return true;
    }

    public bool DeleteBook(int id)
    {
        var book = _context.Books
            .Include(b => b.OrderItems)
            .FirstOrDefault(b => b.Id == id);

        if (book is null)
            return false;

        if (book.OrderItems.Any())
            throw new InvalidOperationException("Bu kitab sifarişlərdə istifadə olunduğu üçün silinə bilməz.");

        _context.Books.Remove(book);
        _context.SaveChanges();
        return true;
    }
}
