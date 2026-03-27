using Dapper;
using LibraryManagementSystem2.Data;
using LibraryManagementSystem2.Models;
using LibraryManagementSystem2.Services;
using Microsoft.AspNetCore.Mvc;

public class LibrarianController : Controller
{
    private readonly BookService _bookService;
    private readonly RequestService _requestService;
    private readonly IssueService _issueService;
    private readonly EmailService _emailService;
    private readonly DapperContext _context;
    private readonly LibrarianService _librarianService;

    public LibrarianController(BookService bookService, RequestService requestService, IssueService issueService, EmailService emailService, DapperContext context, LibrarianService librarianService)
    {
        _bookService = bookService;
        _requestService = requestService;
        _issueService = issueService;
        _emailService = emailService;
        _context = context;
        _librarianService = librarianService;
    }


    public IActionResult Dashboard()
    {
        if (HttpContext.Session.GetString("UserRole") != "Librarian")
            return RedirectToAction("Login", "Account");
        var data = _librarianService.GetDashboardData();
        return View(data);
    }
    public IActionResult AddBooks()
    {
        return View();
    }

    [HttpPost]
    public async Task<IActionResult> AddBooks([FromBody] List<Book> books)
    {
        if (HttpContext.Session.GetString("UserRole") != "Librarian")
            return RedirectToAction("Login", "Account");
        await _bookService.AddBooksAsync(books);
        return Json(new { success = true });
    }

    // Book request dekhne ke liye
    public async Task<IActionResult> Requests()
    {
        if (HttpContext.Session.GetString("UserRole") != "Librarian")
            return RedirectToAction("Login", "Account");
        var requests = await _requestService.GetPendingRequests();
        return View(requests);
    }

    //approve karne ke liye
    [HttpPost]
    public async Task<IActionResult> Approve(int requestId, string bookId, int studentId)
    {
        if (HttpContext.Session.GetString("UserRole") != "Librarian")
            return RedirectToAction("Login", "Account");
        try
        {
            await _issueService.IssueBook(bookId, studentId);
            await _requestService.UpdateRequestStatus(requestId, "Approved");

            return Json(new { success = true });
        }
        catch (Exception ex)
        {
            return Json(new { success = false, message = ex.Message });
        }
    }
    //Reject karne ke liye
    [HttpPost]
    public async Task<IActionResult> Reject(int requestId)
    {
        if (HttpContext.Session.GetString("UserRole") != "Librarian")
            return RedirectToAction("Login", "Account");
        await _requestService.UpdateRequestStatus(requestId, "Rejected");
        return Json(new { success = true });
    }

    //overdue books dekhne ke liye
    public async Task<IActionResult> Overdue()
    {
        if (HttpContext.Session.GetString("UserRole") != "Librarian")
            return RedirectToAction("Login", "Account");
        var data = await _issueService.GetOverdueBooks();
        return View(data);
    }

    [HttpPost]
    public async Task<IActionResult> SendReminder(int studentId)
    {
        if (HttpContext.Session.GetString("UserRole") != "Librarian")
            return RedirectToAction("Login", "Account");
        using var connection = _context.CreateConnection();

        string query = "SELECT UniqueID FROM Users WHERE UserId = @studentId";

        var email = await connection.QueryFirstOrDefaultAsync<string>(query, new { studentId });

        string subject = "Library Reminder";
        string body = "Please return your book. Fine is increasing daily (₹10/day).";

        _emailService.SendEmail(email, subject, body);

        return Json(new { success = true });
    }

    [HttpPost]
    public async Task<IActionResult> ReturnBook(int issueId)
    {
        if (HttpContext.Session.GetString("UserRole") != "Librarian")
            return RedirectToAction("Login", "Account");
        var result = await _issueService.ReturnBook(issueId);
        return Json(result);
    }

    public async Task<IActionResult> IssuedBooks()
    {
        if (HttpContext.Session.GetString("UserRole") != "Librarian")
            return RedirectToAction("Login", "Account");
        var data = await _issueService.GetIssuedBooks();
        return View(data);
    }

}