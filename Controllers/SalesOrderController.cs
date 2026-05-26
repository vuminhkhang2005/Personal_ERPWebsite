using Microsoft.AspNetCore.Mvc;

namespace WebERP.Controllers
{
    public class SalesOrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
