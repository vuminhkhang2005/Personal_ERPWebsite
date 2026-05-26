using Microsoft.AspNetCore.Mvc;

namespace WebERP.Controllers
{
    public class CustomerController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
