using System.ComponentModel.DataAnnotations;

namespace BookStoreSystem.Models;

/// <summary>
/// Represents a book available in the bookstore.
/// </summary>
public class Book
{
    public int Id { get; set; }

    [Required]
    [MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int Stock { get; set; }

    public int? PublishedYear { get; set; }

    public int AuthorId { get; set; }
    public Author Author { get; set; } = null!;

    public int GenreId { get; set; }
    public Genre Genre { get; set; } = null!;

    public ICollection<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
}
