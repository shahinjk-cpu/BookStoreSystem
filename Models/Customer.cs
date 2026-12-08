using System.ComponentModel.DataAnnotations;

namespace BookStoreSystem.Models;

/// <summary>
/// Represents a registered bookstore customer.
/// </summary>
public class Customer
{
    public int Id { get; set; }

    [Required]
    [MaxLength(150)]
    public string FullName { get; set; } = string.Empty;

    [Required]
    [MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(30)]
    public string? Phone { get; set; }

    public DateTime RegisteredAt { get; set; } = DateTime.Now;

    public ICollection<Order> Orders { get; set; } = new List<Order>();
}
