using System.ComponentModel.DataAnnotations;

namespace BookStoreSystem.Models;

/// <summary>
/// Represents a book author.
/// </summary>
public class Author
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [MaxLength(100)]
    public string? Country { get; set; }

    public int? BirthYear { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
