using Microsoft.AspNetCore.Mvc;

namespace verna.Controllers
{
    public class SomethingController1 : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
