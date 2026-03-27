namespace LibraryManagementSystem2.ViewModels
{
    public class BookIssueVM
    {
        public string BookName { get; set; }
        public DateTime IssueDate { get; set; }
        public DateTime DueDate { get; set; }
        public bool IsReturned { get; set; }
    }
}