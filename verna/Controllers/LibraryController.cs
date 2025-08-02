using Microsoft.AspNetCore.Mvc;
using verna.Models;

namespace verna.Controllers
{
    public class LibraryController : Controller
    {
        public IActionResult Index()
        {
            var library = new Library();
            library.ListOfBooks.Add(NewMethod("To Kill a Mockingbird", "Harper Lee", 20, null, null, null ));

            return View(library);

        }

        private static Book NewMethod(string title, string Author,int AuthorID, DateTime? Birthdate, DateTime? BorrowedDate, DateTime? DateReturned)
        {
            return new Book
            {
                Title = title,
                Author = new Author
                {
                    AuthorID = AuthorID,
                    Birthdate = new DateTime()
                },
                BorrowedDate = BorrowedDate,
                DateReturned = DateReturned
            };


  
        }
    }
}
