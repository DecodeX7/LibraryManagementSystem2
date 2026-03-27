using Dapper;
using LibraryManagementSystem2.Data;
using LibraryManagementSystem2.ViewModels;

public class StudentService
{
    private readonly DapperContext _context;

    public StudentService(DapperContext context)
    {
        _context = context;
    }

    public StudentDashboardVM GetDashboardData(int studentId)
    {
        using var db = _context.CreateConnection();

        var model = new StudentDashboardVM();

        // 📖 Issued Books
        model.TotalIssued = db.ExecuteScalar<int>(@"
        SELECT COUNT(*) 
        FROM BookIssues 
        WHERE StudentId=@id AND (IsReturned = 0 OR IsReturned IS NULL)",
            new { id = studentId });

        // ⏳ Pending Requests
        model.PendingRequests = db.ExecuteScalar<int>(@"
        SELECT COUNT(*) 
        FROM BookRequests 
        WHERE StudentId=@id AND LOWER(Status) = 'pending'",
            new { id = studentId });

        // ✅ Approved Requests
        model.ApprovedRequests = db.ExecuteScalar<int>(@"
        SELECT COUNT(*) 
        FROM BookRequests 
        WHERE StudentId=@id AND LOWER(Status) = 'approved'",
            new { id = studentId });

        return model;
    }
}