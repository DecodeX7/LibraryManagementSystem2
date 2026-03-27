using Dapper;
using LibraryManagementSystem2.Data;
using System.Globalization;
namespace LibraryManagementSystem2.Services
{
    public class RequestService
    {
        private readonly DapperContext _context;

        public RequestService(DapperContext context)
        {
            _context = context;
        }

        public async Task AddRequest(BookRequest request)
        {
            using var connection = _context.CreateConnection();
            string query = @"INSERT INTO BookRequests(BookId, StudentId, Status) VALUES (@BookId, @StudentId, 'Pending')";
            await connection.ExecuteAsync(query, request);
        }
        public async Task<List<BookRequest>> GetRequests()
        {
            using var connection = _context.CreateConnection();

            var result =  await connection.QueryAsync<BookRequest>("SELECT * FROM BookRequests");

            return result.ToList();
        }

        public async Task<IEnumerable<BookRequest>> GetPendingRequests()
        {
            using var connection = _context.CreateConnection();

            string query = "SELECT * FROM BookRequests WHERE Status = 'Pending' ";

            return await connection.QueryAsync<BookRequest>(query);
        }

        public async Task UpdateRequestStatus(int requestId, string status)
        {
            using var connection = _context.CreateConnection();

            string query = "UPDATE BookRequests SET Status = @Status WHERE RequestId = @RequestId";

            await connection.ExecuteAsync(query, new { RequestId = requestId, Status = status });
        }

        public async Task<IEnumerable<BookRequest>> GetRequestsByStudent(int studentId)
        {
            using var db = _context.CreateConnection();

            return await db.QueryAsync<BookRequest>(@"
        SELECT br.*, b.BookName
        FROM BookRequests br
        JOIN Books b ON br.BookId = b.BookId
        WHERE br.StudentId = @id",
                new { id = studentId });
        }
    }
}
