namespace LibraryManagementSystem2.ViewModels
{
    public class DashboardVM
    {
        public int TotalBooks { get; set; }
        public int IssuedBooks { get; set; }
        public int OverdueBooks { get; set; }

        public List<RecentActivity> RecentActivities { get; set; }

    }

    public class RecentActivity
    {
        public string BookName { get; set; }
        public string StudentName { get; set; }
        public string Email { get; set; }
        public DateTime IssueDate { get; set; }
    }
}
