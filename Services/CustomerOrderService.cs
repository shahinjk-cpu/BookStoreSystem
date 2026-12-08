using BookStoreSystem.Data;
using BookStoreSystem.Models;
using Microsoft.EntityFrameworkCore;

namespace BookStoreSystem.Services;

/// <summary>
/// Provides operations for customer registration and order management.
/// </summary>
public class CustomerOrderService
{
    private readonly BookStoreDbContext _context;

    public CustomerOrderService(BookStoreDbContext context)
    {
        _context = context;
    }

    public Customer RegisterCustomer(string fullName, string email, string? phone = null)
    {
        if (string.IsNullOrWhiteSpace(fullName))
            throw new ArgumentException("Müştərinin adı boş ola bilməz.");
        if (string.IsNullOrWhiteSpace(email))
            throw new ArgumentException("Email boş ola bilməz.");

        var normalizedEmail = email.Trim().ToLower();
        if (_context.Customers.Any(c => c.Email.ToLower() == normalizedEmail))
            throw new InvalidOperationException($"'{email.Trim()}' emaili ilə müştəri artıq qeydiyyatdan keçib.");

        var customer = new Customer
        {
            FullName = fullName.Trim(),
            Email = email.Trim(),
            Phone = string.IsNullOrWhiteSpace(phone) ? null : phone.Trim(),
            RegisteredAt = DateTime.Now
        };

        _context.Customers.Add(customer);
        _context.SaveChanges();
        return customer;
    }

    public List<Customer> GetAllCustomers()
    {
        return _context.Customers
            .Include(c => c.Orders)
            .OrderBy(c => c.Id)
            .ToList();
    }

    public Order CreateOrder(int customerId, IReadOnlyList<(int BookId, int Quantity)> items)
    {
        if (items == null || items.Count == 0)
            throw new ArgumentException("Sifarişdə ən azı bir kitab olmalıdır.");

        var customer = _context.Customers.Find(customerId)
            ?? throw new InvalidOperationException($"ID={customerId} olan müştəri tapılmadı.");

        // Merge duplicate book entries in the same order request
        var groupedItems = items
            .GroupBy(i => i.BookId)
            .Select(g => (BookId: g.Key, Quantity: g.Sum(x => x.Quantity)))
            .ToList();

        using var transaction = _context.Database.BeginTransaction();

        var order = new Order
        {
            CustomerId = customer.Id,
            OrderDate = DateTime.Now,
            TotalAmount = 0m
        };

        decimal total = 0m;
        foreach (var (bookId, quantity) in groupedItems)
        {
            if (quantity <= 0)
                throw new ArgumentException("Kitab sayı müsbət olmalıdır.");

            var book = _context.Books.Find(bookId)
                ?? throw new InvalidOperationException($"ID={bookId} olan kitab tapılmadı.");

            if (book.Stock < quantity)
                throw new InvalidOperationException($"'{book.Title}' kitabı üçün kifayət qədər stok yoxdur (Mövcud: {book.Stock}, Tələb olunan: {quantity}).");

            book.Stock -= quantity;

            var orderItem = new OrderItem
            {
                BookId = book.Id,
                Quantity = quantity,
                UnitPrice = book.Price
            };

            total += orderItem.Quantity * orderItem.UnitPrice;
            order.OrderItems.Add(orderItem);
        }

        order.TotalAmount = total;
        _context.Orders.Add(order);
        _context.SaveChanges();
        transaction.Commit();

        return _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
            .First(o => o.Id == order.Id);
    }

    public List<Order> GetOrdersByCustomer(int customerId)
    {
        return _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
            .Where(o => o.CustomerId == customerId)
            .OrderByDescending(o => o.OrderDate)
            .ToList();
    }

    public List<Order> GetAllOrders()
    {
        return _context.Orders
            .Include(o => o.Customer)
            .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.Book)
            .OrderByDescending(o => o.OrderDate)
            .ToList();
    }
}
