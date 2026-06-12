using Microsoft.AspNetCore.Mvc;

namespace WebERP.Controllers
{
    public class InventoryController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
