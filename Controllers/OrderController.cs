using Microsoft.AspNetCore.Mvc;

namespace WebERP.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
