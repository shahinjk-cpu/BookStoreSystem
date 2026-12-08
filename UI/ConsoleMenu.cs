using System.Globalization;
using BookStoreSystem.Models;
using BookStoreSystem.Services;

namespace BookStoreSystem.UI;

/// <summary>
/// Interactive Azerbaijani console menu for the BookStore Management System.
/// </summary>
public class ConsoleMenu
{
    private readonly BookService _bookService;
    private readonly AuthorService _authorService;
    private readonly GenreService _genreService;
    private readonly CustomerOrderService _customerOrderService;

    public ConsoleMenu(
        BookService bookService,
        AuthorService authorService,
        GenreService genreService,
        CustomerOrderService customerOrderService)
    {
        _bookService = bookService;
        _authorService = authorService;
        _genreService = genreService;
        _customerOrderService = customerOrderService;
    }

    public void Run()
    {
        while (true)
        {
            PrintMainMenu();
            Console.Write("Seçiminiz: ");
            var rawChoice = Console.ReadLine();
            if (rawChoice is null)
            {
                PrintSuccess("Proqramdan çıxılır. Sağ olun!");
                return;
            }
            var choice = rawChoice.Trim();

            try
            {
                switch (choice)
                {
                    case "1":
                        ShowBooksMenu();
                        break;
                    case "1.1":
                        AddBookFlow();
                        break;
                    case "1.2":
                        ListBooksFlow();
                        break;
                    case "1.3":
                        SearchBooksFlow();
                        break;
                    case "1.4":
                        UpdateBookFlow();
                        break;
                    case "1.5":
                        DeleteBookFlow();
                        break;

                    case "2":
                        ShowAuthorsMenu();
                        break;
                    case "2.1":
                        AddAuthorFlow();
                        break;
                    case "2.2":
                        ListAuthorsFlow();
                        break;
                    case "2.3":
                        ListBooksByAuthorFlow();
                        break;

                    case "3":
                        ShowGenresMenu();
                        break;
                    case "3.1":
                        AddGenreFlow();
                        break;
                    case "3.2":
                        ListGenresFlow();
                        break;
                    case "3.3":
                        ListBooksByGenreFlow();
                        break;

                    case "4":
                        ShowCustomersOrdersMenu();
                        break;
                    case "4.1":
                        RegisterCustomerFlow();
                        break;
                    case "4.2":
                        CreateOrderFlow();
                        break;
                    case "4.3":
                        ViewOrdersFlow();
                        break;

                    case "0":
                        PrintSuccess("Proqramdan çıxılır. Sağ olun!");
                        return;

                    default:
                        PrintWarning("Yanlış seçim! Zəhmət olmasa menyudan düzgün rəqəm seçin.");
                        Pause();
                        break;
                }
            }
            catch (Exception ex)
            {
                PrintError($"Xəta: {ex.Message}");
                Pause();
            }
        }
    }

    private static void PrintMainMenu()
    {
        Console.WriteLine();
        Console.WriteLine("==========================================");
        Console.WriteLine("         *** BOOKSTORE SYSTEM ***         ");
        Console.WriteLine("==========================================");
        Console.WriteLine("1. Kitablar");
        Console.WriteLine("    1.1 Yeni Kitab Əlavə Et");
        Console.WriteLine("    1.2 Kitab Siyahısı");
        Console.WriteLine("    1.3 Kitab Axtar");
        Console.WriteLine("    1.4 Kitabı Redaktə Et");
        Console.WriteLine("    1.5 Kitabı Sil");
        Console.WriteLine();
        Console.WriteLine("2. Müəlliflər");
        Console.WriteLine("    2.1 Yeni Müəllif Əlavə Et");
        Console.WriteLine("    2.2 Müəllif Siyahısı");
        Console.WriteLine("    2.3 Müəllifin Kitabları");
        Console.WriteLine();
        Console.WriteLine("3. Janrlar");
        Console.WriteLine("    3.1 Yeni Janr Əlavə Et");
        Console.WriteLine("    3.2 Janr Siyahısı");
        Console.WriteLine("    3.3 Janra Görə Kitablar");
        Console.WriteLine();
        Console.WriteLine("4. Müştərilər və Sifarişlər");
        Console.WriteLine("    4.1 Müştəri Qeydiyyatı");
        Console.WriteLine("    4.2 Yeni Sifariş");
        Console.WriteLine("    4.3 Sifarişlərə Baxış");
        Console.WriteLine();
        Console.WriteLine("0. Çıxış");
        Console.WriteLine("==========================================");
    }

    #region Submenus

    private void ShowBooksMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- 1. KİTABLAR MENYUSU ---");
            Console.WriteLine("1.1 (və ya 1) Yeni Kitab Əlavə Et");
            Console.WriteLine("1.2 (və ya 2) Kitab Siyahısı");
            Console.WriteLine("1.3 (və ya 3) Kitab Axtar");
            Console.WriteLine("1.4 (və ya 4) Kitabı Redaktə Et");
            Console.WriteLine("1.5 (və ya 5) Kitabı Sil");
            Console.WriteLine("0. Əsas Menyuya Qayıt");

            var choice = ReadInput("Seçiminiz: ");
            switch (choice)
            {
                case "1" or "1.1": AddBookFlow(); break;
                case "2" or "1.2": ListBooksFlow(); break;
                case "3" or "1.3": SearchBooksFlow(); break;
                case "4" or "1.4": UpdateBookFlow(); break;
                case "5" or "1.5": DeleteBookFlow(); break;
                case "0": return;
                default: PrintWarning("Yanlış seçim!"); break;
            }
        }
    }

    private void ShowAuthorsMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- 2. MÜƏLLİFLƏR MENYUSU ---");
            Console.WriteLine("2.1 (və ya 1) Yeni Müəllif Əlavə Et");
            Console.WriteLine("2.2 (və ya 2) Müəllif Siyahısı");
            Console.WriteLine("2.3 (və ya 3) Müəllifin Kitabları");
            Console.WriteLine("0. Əsas Menyuya Qayıt");

            var choice = ReadInput("Seçiminiz: ");
            switch (choice)
            {
                case "1" or "2.1": AddAuthorFlow(); break;
                case "2" or "2.2": ListAuthorsFlow(); break;
                case "3" or "2.3": ListBooksByAuthorFlow(); break;
                case "0": return;
                default: PrintWarning("Yanlış seçim!"); break;
            }
        }
    }

    private void ShowGenresMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- 3. JANRLAR MENYUSU ---");
            Console.WriteLine("3.1 (və ya 1) Yeni Janr Əlavə Et");
            Console.WriteLine("3.2 (və ya 2) Janr Siyahısı");
            Console.WriteLine("3.3 (və ya 3) Janra Görə Kitablar");
            Console.WriteLine("0. Əsas Menyuya Qayıt");

            var choice = ReadInput("Seçiminiz: ");
            switch (choice)
            {
                case "1" or "3.1": AddGenreFlow(); break;
                case "2" or "3.2": ListGenresFlow(); break;
                case "3" or "3.3": ListBooksByGenreFlow(); break;
                case "0": return;
                default: PrintWarning("Yanlış seçim!"); break;
            }
        }
    }

    private void ShowCustomersOrdersMenu()
    {
        while (true)
        {
            Console.WriteLine();
            Console.WriteLine("--- 4. MÜŞTƏRİLƏR VƏ SİFARİŞLƏR ---");
            Console.WriteLine("4.1 (və ya 1) Müştəri Qeydiyyatı");
            Console.WriteLine("4.2 (və ya 2) Yeni Sifariş");
            Console.WriteLine("4.3 (və ya 3) Sifarişlərə Baxış");
            Console.WriteLine("0. Əsas Menyuya Qayıt");

            var choice = ReadInput("Seçiminiz: ");
            switch (choice)
            {
                case "1" or "4.1": RegisterCustomerFlow(); break;
                case "2" or "4.2": CreateOrderFlow(); break;
                case "3" or "4.3": ViewOrdersFlow(); break;
                case "0": return;
                default: PrintWarning("Yanlış seçim!"); break;
            }
        }
    }

    #endregion

    #region Book Flows

    private void AddBookFlow()
    {
        Console.WriteLine("\n--- Yeni Kitab Əlavə Et ---");
        var authors = _authorService.GetAllAuthors();
        var genres = _genreService.GetAllGenres();

        if (authors.Count == 0)
        {
            PrintWarning("Əvvəlcə ən azı bir müəllif əlavə edin (Menyu 2.1).");
            return;
        }
        if (genres.Count == 0)
        {
            PrintWarning("Əvvəlcə ən azı bir janr əlavə edin (Menyu 3.1).");
            return;
        }

        var title = ReadRequiredString("Kitabın adı: ");
        var price = ReadDecimal("Qiymət (AZN): ", min: 0);
        var stock = ReadInt("Stok sayı: ", min: 0);
        var year = ReadOptionalInt("Nəşr ili (istəyə bağlı, Enter ilə keçin): ");

        PrintAuthorsTable(authors);
        var authorId = ReadInt("Müəllif ID-si: ");

        PrintGenresTable(genres);
        var genreId = ReadInt("Janr ID-si: ");

        var book = _bookService.AddBook(title, price, stock, authorId, genreId, year);
        PrintSuccess($"Kitab uğurla əlavə edildi! (ID: {book.Id}, Ad: {book.Title})");
    }

    private void ListBooksFlow()
    {
        Console.WriteLine("\n--- Bütün Kitablar ---");
        var books = _bookService.GetAllBooks();
        PrintBooksTable(books);
    }

    private void SearchBooksFlow()
    {
        Console.WriteLine("\n--- Kitab Axtar (Ad, Müəllif və ya Janr) ---");
        var query = ReadInput("Axtarış sözü: ");
        var results = _bookService.SearchBooks(query);
        PrintBooksTable(results);
    }

    private void UpdateBookFlow()
    {
        Console.WriteLine("\n--- Kitabı Redaktə Et ---");
        var books = _bookService.GetAllBooks();
        PrintBooksTable(books);
        if (books.Count == 0) return;

        var id = ReadInt("Redaktə ediləcək kitabın ID-si: ");
        var existing = _bookService.GetBookById(id);
        if (existing is null)
        {
            PrintWarning($"ID={id} olan kitab tapılmadı.");
            return;
        }

        Console.WriteLine($"Seçilmiş kitab: {existing.Title} | Qiymət: {existing.Price:F2} AZN | Stok: {existing.Stock}");
        Console.WriteLine("(Dəyişmək istəmədiyiniz sahəni boş buraxıb Enter basın)");

        var newTitle = ReadInput("Yeni ad: ");
        var newPrice = ReadOptionalDecimal("Yeni qiymət (AZN): ", min: 0);
        var newStock = ReadOptionalInt("Yeni stok sayı: ", min: 0);

        if (_bookService.UpdateBook(id, string.IsNullOrWhiteSpace(newTitle) ? null : newTitle, newPrice, newStock))
            PrintSuccess("Kitab məlumatları yeniləndi!");
        else
            PrintWarning("Kitab tapılmadı.");
    }

    private void DeleteBookFlow()
    {
        Console.WriteLine("\n--- Kitabı Sil ---");
        var books = _bookService.GetAllBooks();
        PrintBooksTable(books);
        if (books.Count == 0) return;

        var id = ReadInt("Silinəcək kitabın ID-si: ");
        var confirm = ReadInput("Silmək istədiyinizə əminsiniz? (b/x): ").ToLower();
        if (confirm != "b" && confirm != "h" && confirm != "y")
        {
            PrintWarning("Silmə əməliyyatı ləğv edildi.");
            return;
        }

        if (_bookService.DeleteBook(id))
            PrintSuccess("Kitab uğurla silindi!");
        else
            PrintWarning($"ID={id} olan kitab tapılmadı.");
    }

    #endregion

    #region Author Flows

    private void AddAuthorFlow()
    {
        Console.WriteLine("\n--- Yeni Müəllif Əlavə Et ---");
        var fullName = ReadRequiredString("Müəllifin tam adı: ");
        var country = ReadInput("Ölkə (istəyə bağlı): ");
        var birthYear = ReadOptionalInt("Doğum ili (istəyə bağlı): ");

        var author = _authorService.AddAuthor(fullName, country, birthYear);
        PrintSuccess($"Müəllif əlavə edildi! (ID: {author.Id}, Ad: {author.FullName})");
    }

    private void ListAuthorsFlow()
    {
        Console.WriteLine("\n--- Müəllif Siyahısı ---");
        var authors = _authorService.GetAllAuthors();
        PrintAuthorsTable(authors);
    }

    private void ListBooksByAuthorFlow()
    {
        Console.WriteLine("\n--- Müəllifin Kitabları ---");
        var authors = _authorService.GetAllAuthors();
        PrintAuthorsTable(authors);
        if (authors.Count == 0) return;

        var authorId = ReadInt("Müəllif ID-si: ");
        var author = _authorService.GetAuthorWithBooks(authorId);
        if (author is null)
        {
            PrintWarning($"ID={authorId} olan müəllif tapılmadı.");
            return;
        }

        Console.WriteLine($"\nMüəllif: {author.FullName}");
        PrintBooksTable(author.Books.ToList());
    }

    #endregion

    #region Genre Flows

    private void AddGenreFlow()
    {
        Console.WriteLine("\n--- Yeni Janr Əlavə Et ---");
        var name = ReadRequiredString("Janrın adı: ");
        var description = ReadInput("Təsvir (istəyə bağlı): ");

        var genre = _genreService.AddGenre(name, description);
        PrintSuccess($"Janr əlavə edildi! (ID: {genre.Id}, Ad: {genre.Name})");
    }

    private void ListGenresFlow()
    {
        Console.WriteLine("\n--- Janr Siyahısı ---");
        var genres = _genreService.GetAllGenres();
        PrintGenresTable(genres);
    }

    private void ListBooksByGenreFlow()
    {
        Console.WriteLine("\n--- Janra Görə Kitablar ---");
        var genres = _genreService.GetAllGenres();
        PrintGenresTable(genres);
        if (genres.Count == 0) return;

        var genreId = ReadInt("Janr ID-si: ");
        var genre = _genreService.GetGenreWithBooks(genreId);
        if (genre is null)
        {
            PrintWarning($"ID={genreId} olan janr tapılmadı.");
            return;
        }

        Console.WriteLine($"\nJanr: {genre.Name}");
        PrintBooksTable(genre.Books.ToList());
    }

    #endregion

    #region Customer & Order Flows

    private void RegisterCustomerFlow()
    {
        Console.WriteLine("\n--- Müştəri Qeydiyyatı ---");
        var fullName = ReadRequiredString("Müştərinin tam adı: ");
        var email = ReadRequiredString("Email: ");
        var phone = ReadInput("Telefon (istəyə bağlı): ");

        var customer = _customerOrderService.RegisterCustomer(fullName, email, phone);
        PrintSuccess($"Müştəri qeydiyyatdan keçdi! (ID: {customer.Id}, Ad: {customer.FullName})");
    }

    private void CreateOrderFlow()
    {
        Console.WriteLine("\n--- Yeni Sifariş ---");
        var customers = _customerOrderService.GetAllCustomers();
        if (customers.Count == 0)
        {
            PrintWarning("Əvvəlcə müştəri qeydiyyatı aparın (Menyu 4.1).");
            return;
        }

        PrintCustomersTable(customers);
        var customerId = ReadInt("Müştəri ID-si: ");

        var books = _bookService.GetAllBooks();
        if (books.Count == 0)
        {
            PrintWarning("Sifariş üçün kitab mövcud deyil.");
            return;
        }

        var orderItems = new List<(int BookId, int Quantity)>();
        while (true)
        {
            PrintBooksTable(books);
            var bookId = ReadInt("Kitab ID-si: ");
            var quantity = ReadInt("Say: ", min: 1);
            orderItems.Add((bookId, quantity));

            var more = ReadInput("Başqa kitab əlavə etmək istəyirsiniz? (b/x): ").ToLower();
            if (more != "b" && more != "h" && more != "y")
                break;
        }

        var order = _customerOrderService.CreateOrder(customerId, orderItems);
        PrintSuccess($"Sifariş uğurla yaradıldı! Sifariş ID: #{order.Id} | Cəmi məbləğ: {order.TotalAmount:F2} AZN");
        PrintOrderDetails(order);
    }

    private void ViewOrdersFlow()
    {
        Console.WriteLine("\n--- Sifarişlərə Baxış ---");
        var customers = _customerOrderService.GetAllCustomers();
        if (customers.Count == 0)
        {
            PrintWarning("Qeydiyyatlı müştəri yoxdur.");
            return;
        }

        PrintCustomersTable(customers);
        Console.WriteLine("0 - Bütün sifarişləri göstər");
        var customerId = ReadInt("Müştəri ID-si (və ya 0): ", min: 0);

        var orders = customerId == 0
            ? _customerOrderService.GetAllOrders()
            : _customerOrderService.GetOrdersByCustomer(customerId);

        if (orders.Count == 0)
        {
            PrintWarning("Heç bir sifariş tapılmadı.");
            return;
        }

        foreach (var order in orders)
        {
            PrintOrderDetails(order);
        }
    }

    #endregion

    #region Display Helpers

    private static void PrintBooksTable(List<Book> books)
    {
        if (books.Count == 0)
        {
            PrintWarning("Kitab tapılmadı.");
            return;
        }

        Console.WriteLine(new string('-', 95));
        Console.WriteLine($"{"ID",-4} | {"Kitab Adı",-28} | {"Müəllif",-22} | {"Janr",-18} | {"Qiymət",8} | {"Stok",4}");
        Console.WriteLine(new string('-', 95));
        foreach (var b in books)
        {
            var authorName = b.Author?.FullName ?? "-";
            var genreName = b.Genre?.Name ?? "-";
            Console.WriteLine($"{b.Id,-4} | {Truncate(b.Title, 28),-28} | {Truncate(authorName, 22),-22} | {Truncate(genreName, 18),-18} | {b.Price,8:F2} | {b.Stock,4}");
        }
        Console.WriteLine(new string('-', 95));
    }

    private static void PrintAuthorsTable(List<Author> authors)
    {
        if (authors.Count == 0)
        {
            PrintWarning("Müəllif tapılmadı.");
            return;
        }

        Console.WriteLine(new string('-', 70));
        Console.WriteLine($"{"ID",-4} | {"Tam Ad",-28} | {"Ölkə",-18} | {"İl",-6} | {"Kitab",5}");
        Console.WriteLine(new string('-', 70));
        foreach (var a in authors)
        {
            Console.WriteLine($"{a.Id,-4} | {Truncate(a.FullName, 28),-28} | {Truncate(a.Country ?? "-", 18),-18} | {(a.BirthYear?.ToString() ?? "-"),-6} | {a.Books.Count,5}");
        }
        Console.WriteLine(new string('-', 70));
    }

    private static void PrintGenresTable(List<Genre> genres)
    {
        if (genres.Count == 0)
        {
            PrintWarning("Janr tapılmadı.");
            return;
        }

        Console.WriteLine(new string('-', 72));
        Console.WriteLine($"{"ID",-4} | {"Janr Adı",-22} | {"Təsvir",-30} | {"Kitab",5}");
        Console.WriteLine(new string('-', 72));
        foreach (var g in genres)
        {
            Console.WriteLine($"{g.Id,-4} | {Truncate(g.Name, 22),-22} | {Truncate(g.Description ?? "-", 30),-30} | {g.Books.Count,5}");
        }
        Console.WriteLine(new string('-', 72));
    }

    private static void PrintCustomersTable(List<Customer> customers)
    {
        if (customers.Count == 0)
        {
            PrintWarning("Müştəri tapılmadı.");
            return;
        }

        Console.WriteLine(new string('-', 78));
        Console.WriteLine($"{"ID",-4} | {"Tam Ad",-24} | {"Email",-26} | {"Telefon",-15}");
        Console.WriteLine(new string('-', 78));
        foreach (var c in customers)
        {
            Console.WriteLine($"{c.Id,-4} | {Truncate(c.FullName, 24),-24} | {Truncate(c.Email, 26),-26} | {Truncate(c.Phone ?? "-", 15),-15}");
        }
        Console.WriteLine(new string('-', 78));
    }

    private static void PrintOrderDetails(Order order)
    {
        Console.WriteLine();
        Console.WriteLine(new string('=', 65));
        Console.WriteLine($"Sifariş #{order.Id} | Müştəri: {order.Customer?.FullName ?? "-"} | Tarix: {order.OrderDate:yyyy-MM-dd HH:mm}");
        Console.WriteLine(new string('-', 65));
        foreach (var item in order.OrderItems)
        {
            var title = item.Book?.Title ?? $"Kitab #{item.BookId}";
            Console.WriteLine($"  - {Truncate(title, 30),-30} | {item.Quantity} ədəd x {item.UnitPrice:F2} AZN = {item.LineTotal:F2} AZN");
        }
        Console.WriteLine(new string('-', 65));
        Console.WriteLine($"CƏMİ MƏBLƏĞ: {order.TotalAmount:F2} AZN");
        Console.WriteLine(new string('=', 65));
    }

    private static string Truncate(string value, int maxLen) =>
        value.Length <= maxLen ? value : value[..(maxLen - 3)] + "...";

    #endregion

    #region Input & Console Helpers

    private static string ReadInput(string prompt)
    {
        Console.Write(prompt);
        return (Console.ReadLine() ?? string.Empty).Trim();
    }

    private static string ReadRequiredString(string prompt)
    {
        while (true)
        {
            var input = ReadInput(prompt);
            if (!string.IsNullOrWhiteSpace(input))
                return input;
            PrintWarning("Bu sahə boş ola bilməz.");
        }
    }

    private static int ReadInt(string prompt, int? min = null)
    {
        while (true)
        {
            var input = ReadInput(prompt);
            if (int.TryParse(input, out var value) && (!min.HasValue || value >= min.Value))
                return value;
            PrintWarning(min.HasValue
                ? $"Zəhmət olmasa {min.Value} və ya daha böyük tam ədəd daxil edin."
                : "Zəhmət olmasa düzgün tam ədəd daxil edin.");
        }
    }

    private static int? ReadOptionalInt(string prompt, int? min = null)
    {
        while (true)
        {
            var input = ReadInput(prompt);
            if (string.IsNullOrWhiteSpace(input))
                return null;
            if (int.TryParse(input, out var value) && (!min.HasValue || value >= min.Value))
                return value;
            PrintWarning("Düzgün tam ədəd daxil edin və ya boş buraxın.");
        }
    }

    private static decimal ReadDecimal(string prompt, decimal? min = null)
    {
        while (true)
        {
            var input = ReadInput(prompt).Replace(',', '.');
            if (decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out var value)
                && (!min.HasValue || value >= min.Value))
                return value;
            PrintWarning("Zəhmət olmasa düzgün məbləğ daxil edin.");
        }
    }

    private static decimal? ReadOptionalDecimal(string prompt, decimal? min = null)
    {
        while (true)
        {
            var input = ReadInput(prompt).Replace(',', '.');
            if (string.IsNullOrWhiteSpace(input))
                return null;
            if (decimal.TryParse(input, NumberStyles.Any, CultureInfo.InvariantCulture, out var value)
                && (!min.HasValue || value >= min.Value))
                return value;
            PrintWarning("Düzgün məbləğ daxil edin və ya boş buraxın.");
        }
    }

    private static void PrintSuccess(string message)
    {
        Console.ForegroundColor = ConsoleColor.Green;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    private static void PrintWarning(string message)
    {
        Console.ForegroundColor = ConsoleColor.Yellow;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    private static void PrintError(string message)
    {
        Console.ForegroundColor = ConsoleColor.Red;
        Console.WriteLine(message);
        Console.ResetColor();
    }

    private static void Pause()
    {
        Console.WriteLine("\nDavam etmək üçün Enter basın...");
        Console.ReadLine();
    }

    #endregion
}
