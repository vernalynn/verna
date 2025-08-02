namespace verna.Models
{
    public class Book
    {
        public string Title { get; set; }
        public Author Author { get; set; }
        public DateTime? BorrowedDate { get; set; }
        public DateTime? DateReturned { get; set; }
    }
}


