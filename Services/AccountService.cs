using Dapper;
using LibraryManagementSystem2.Data;
using LibraryManagementSystem2.Models;
using LibraryManagementSystem2.ViewModels;

public class AccountService
{
    private readonly DapperContext _context;

    public AccountService(DapperContext context)
    {
        _context = context;
    }

    // REGISTER
    public async Task Register(User user)
    {
        using var connection = _context.CreateConnection();

        string query = @"INSERT INTO Users 
        (UniqueID, FullName, PasswordHash, RoleId)
        VALUES (@UniqueID, @FullName, @PasswordHash, @RoleId)";

        await connection.ExecuteAsync(query, user);
    }

    // LOGIN
    public async Task<User> Login(LoginVM model)
    {
        using var db = _context.CreateConnection();

        return await db.QueryFirstOrDefaultAsync<User>(@"
        SELECT u.*, r.RoleName
        FROM Users u
        JOIN Roles r ON u.RoleId = r.RoleId
        WHERE u.UniqueID = @email",
            new { email = model.Email });
    }
}