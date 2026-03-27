namespace LibraryManagementSystem2.Models
{
    public class Book
    {
        public string BookId { get; set; }
        public string BookName { get; set; }
        public string AuthorName { get; set; }
        public int Quantity { get; set; }
        public int AvailableQuantity { get; set; }
    }
}
