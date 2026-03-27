using Dapper;
using LibraryManagementSystem2.Data;
using LibraryManagementSystem2.ViewModels;

namespace LibraryManagementSystem2.Services
{
    public class LibrarianService
    {
        private readonly DapperContext _context;

        // ✅ Constructor (Dependency Injection)
        public LibrarianService(DapperContext context)
        {
            _context = context;
        }

        // ✅ Dashboard Data Method
        public DashboardVM GetDashboardData()
        {
            using (var db = _context.CreateConnection())
            {
                var model = new DashboardVM();

                model.TotalBooks = db.ExecuteScalar<int>("SELECT COUNT(*) FROM Books");

                model.IssuedBooks = db.ExecuteScalar<int>(
                    "SELECT COUNT(*) FROM BookIssues WHERE ReturnDate IS NULL");

                model.OverdueBooks = db.ExecuteScalar<int>(@"
                    SELECT COUNT(*) FROM BookIssues 
                    WHERE DueDate < GETDATE() AND ReturnDate IS NULL");

                model.RecentActivities = db.Query<RecentActivity>(@"
                    SELECT TOP 15 b.BookName AS BookName, s.FullName AS StudentName, bi.IssueDate
                    FROM BookIssues bi
                    JOIN Books b ON bi.BookId = b.BookId
                    JOIN Users s ON bi.StudentId = s.UserId
                    ORDER BY bi.IssueDate DESC
                ").ToList();

                return model;
            }
        }
    }
}