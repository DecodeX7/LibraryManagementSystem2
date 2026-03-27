using LibraryManagementSystem2.Services;
using Microsoft.AspNetCore.Mvc;

public class StudentController : Controller
{
    private readonly BookService _bookService;
    private readonly RequestService _requestService;
    private readonly StudentService _studentService;
    private readonly IssueService _issueService;

    public StudentController(
        StudentService studentService,
        IssueService issueService,
        BookService bookService,
        RequestService requestService)
    {
        _bookService = bookService;
        _requestService = requestService;
        _studentService = studentService;
        _issueService = issueService;
    }

    // 🔐 Common method for session validation
    private int? GetLoggedInStudentId()
    {
        var userId = HttpContext.Session.GetInt32("UserId");
        var role = HttpContext.Session.GetString("UserRole");

        if (userId == null || role != "Student")
            return null;

        return userId;
    }

    // 📊 Dashboard
    public IActionResult Dashboard()
    {
        var studentId = GetLoggedInStudentId();

        if (studentId == null)
            return RedirectToAction("Login", "Account");

        var data = _studentService.GetDashboardData(studentId.Value);

        return View(data);
    }

    // 📚 Browse Books
    public async Task<IActionResult> BrowseBooks()
    {
        var studentId = GetLoggedInStudentId();

        if (studentId == null)
            return RedirectToAction("Login", "Account");

        var books = await _bookService.GetAllBooks();
        return View(books);
    }

    // 📥 Request Book
    [HttpPost]
    public async Task<IActionResult> RequestBook(string bookId)
    {
        var studentId = GetLoggedInStudentId();

        if (studentId == null)
            return Json(new { success = false, message = "Unauthorized" });

        var request = new BookRequest
        {
            BookId = bookId,
            StudentId = studentId.Value
        };

        await _requestService.AddRequest(request);

        return Json(new { success = true });
    }

    // 📖 My Issued Books
    public async Task<IActionResult> MyIssuedBooks()
    {
        var studentId = GetLoggedInStudentId();

        if (studentId == null)
            return RedirectToAction("Login", "Account");

        var data = await _issueService.GetIssuedByStudent(studentId.Value);

        return View(data);
    }

    // 📜 My Requests
    public async Task<IActionResult> MyRequests()
    {
        var studentId = GetLoggedInStudentId();

        if (studentId == null)
            return RedirectToAction("Login", "Account");

        var data = await _requestService.GetRequestsByStudent(studentId.Value);

        return View(data);
    }
}