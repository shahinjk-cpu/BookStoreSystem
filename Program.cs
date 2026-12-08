using System.Text;
using BookStoreSystem.Data;
using BookStoreSystem.Services;
using BookStoreSystem.UI;

Console.OutputEncoding = Encoding.UTF8;
Console.InputEncoding = Encoding.UTF8;

using var context = new BookStoreDbContext();
DbInitializer.Initialize(context);

var bookService = new BookService(context);
var authorService = new AuthorService(context);
var genreService = new GenreService(context);
var customerOrderService = new CustomerOrderService(context);

var menu = new ConsoleMenu(bookService, authorService, genreService, customerOrderService);
menu.Run();
