using System.ComponentModel.DataAnnotations;

namespace BookStoreSystem.Models;

/// <summary>
/// Represents a literary genre.
/// </summary>
public class Genre
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(300)]
    public string? Description { get; set; }

    public ICollection<Book> Books { get; set; } = new List<Book>();
}
