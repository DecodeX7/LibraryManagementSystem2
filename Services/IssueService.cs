using Dapper;
using LibraryManagementSystem2.Data;
using LibraryManagementSystem2.Models;
using LibraryManagementSystem2.ViewModels;
using System.Globalization;
namespace LibraryManagementSystem2.Services
{
    public class IssueService
    {
        private readonly DapperContext _context;

        public IssueService(DapperContext context)
        {
            _context = context;
        }

        public async Task IssueBook(string bookId, int studentId) 
        {
            using var connection = _context.CreateConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();

            try
            {
                //INSERT into issue Record
                string issueQuery = @"INSERT INTO BookIssues
                (BookId, StudentId, DueDate) VALUES (@BookId, @StudentId, DATEADD(DAY, 7, GETDATE()))";

                await connection.ExecuteAsync(issueQuery, new {BookId = bookId, StudentId = studentId }, transaction);

                string updateBook = @"UPDATE Books
                SET AvailableQuantity = AvailableQuantity - 1
                WHERE BookId = @BookId";

                await connection.ExecuteAsync(updateBook, new {BookId= bookId }, transaction);
                transaction.Commit();
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetOverdueBooks()
        {
            using var connection = _context.CreateConnection();

            string query = @"
    SELECT 
        bi.IssueId,
        bi.BookId,
        bi.StudentId,
        bi.DueDate,
        DATEDIFF(DAY, bi.DueDate, GETDATE()) AS DaysLate,
        DATEDIFF(DAY, bi.DueDate, GETDATE()) * 10 AS Fine
    FROM BookIssues bi
    WHERE bi.IsReturned = 0 AND bi.DueDate < GETDATE()";

            return await connection.QueryAsync(query);
        }


        public async Task<dynamic> ReturnBook(int issueId)
        {
            using var connection = _context.CreateConnection();
            connection.Open();

            using var transaction = connection.BeginTransaction();

            try
            {
                // 1. Get issue details
                string getQuery = @"SELECT BookId, DueDate FROM BookIssues 
                            WHERE IssueId = @IssueId";

                var issue = await connection.QueryFirstOrDefaultAsync(getQuery,
                                new { IssueId = issueId }, transaction);

                // 2. Calculate fine
                int fine = 0;
                if (issue.DueDate < DateTime.Now)
                {
                    int daysLate = (DateTime.Now - issue.DueDate).Days;
                    fine = daysLate * 10;
                }

                // 3. Update issue record
                string updateIssue = @"UPDATE BookIssues 
                               SET IsReturned = 1, ReturnDate = GETDATE()
                               WHERE IssueId = @IssueId";

                await connection.ExecuteAsync(updateIssue, new { IssueId = issueId }, transaction);

                // 4. Increase book quantity
                string updateBook = @"UPDATE Books 
                              SET AvailableQuantity = AvailableQuantity + 1
                              WHERE BookId = @BookId";

                await connection.ExecuteAsync(updateBook, new { issue.BookId }, transaction);

                transaction.Commit();

                return new { Fine = fine };
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<IEnumerable<dynamic>> GetIssuedBooks()
        {
            using var connection = _context.CreateConnection();

            return await connection.QueryAsync(
                "SELECT * FROM BookIssues WHERE IsReturned = 0");
        }


        public async Task<IEnumerable<BookIssueVM>> GetIssuedByStudent(int studentId)
        {
            using var db = _context.CreateConnection();

            return await db.QueryAsync<BookIssueVM>(@"
        SELECT b.BookName, bi.IssueDate, bi.DueDate, bi.IsReturned
        FROM BookIssues bi
        JOIN Books b ON bi.BookId = b.BookId
        WHERE bi.StudentId = @id",
                new { id = studentId });
        }
    }
}
