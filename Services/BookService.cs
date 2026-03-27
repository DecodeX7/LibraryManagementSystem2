using Dapper;
using LibraryManagementSystem2.Data;
using LibraryManagementSystem2.Models;

public class BookService
{
    private readonly DapperContext _context;

    public BookService(DapperContext context)
    {
        _context = context;
    }

    public async Task AddBooksAsync(List<Book> books)
    {
        using var connection = _context.CreateConnection();

        string query = @"INSERT INTO Books 
        (BookId, BookName, AuthorName, Quantity, AvailableQuantity)
        VALUES (@BookId, @BookName, @AuthorName, @Quantity, @Quantity)";

        await connection.ExecuteAsync(query, books);
    }

    public async Task<IEnumerable<Book>> GetAllBooks()
    {
        using var connection = _context.CreateConnection();
        return await connection.QueryAsync<Book>("SELECT * FROM Books");
    }

    public async Task<IEnumerable<Book>> GetAvailableBooks()
    {
        using var connection = _context.CreateConnection();
        string query = "SELECT * FROM Books WHERE AvailableQuantity > 0";
        return await connection.QueryAsync<Book>(query);
    }

    public async Task<dynamic> GetDashboardStats()
    {
        using var connection = _context.CreateConnection();

        string query = @"
    SELECT 
        (SELECT COUNT(*) FROM Books) AS TotalBooks,
        (SELECT COUNT(*) FROM Users WHERE RoleId = 2) AS TotalStudents,
        (SELECT COUNT(*) FROM BookIssues WHERE IsReturned = 0) AS IssuedBooks";

        return await connection.QueryFirstOrDefaultAsync(query);
    }
}
