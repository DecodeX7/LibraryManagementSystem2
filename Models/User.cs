namespace LibraryManagementSystem2.Models
{
    public class User
    {
        public int UserId { get; set; }
        public string UniqueID { get; set; }
        public string FullName { get; set; }
        public string PasswordHash { get; set; }
        public int RoleId { get; set; }
        public bool IsActive { get; set; }
        public string RoleName { get; set; }
    }
}
