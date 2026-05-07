using Microsoft.AspNetCore.Mvc;
using WebERP.Data;

namespace WebERP.Controllers
{
    public class CustomerController : Controller
    {
        private readonly CustomerRepository repo;

        public CustomerController(CustomerRepository repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            return View(new List<WebERP.Models.Customer>());
        }

        [HttpGet]
        public IActionResult GetData(int page = 1, int size = 10, string search = "")
        {
            var result = repo.GetCustomersPaged(page, size, search);
            return Json(result);
        }

        [HttpGet]
        public IActionResult Find()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Find(string find)
        {   
            var customers = repo.Find(find);
            return View("Index",customers);
        }
        [HttpGet]
        public IActionResult Create()
        {
            return View();
        }
        [HttpPost]
        public IActionResult Create(int customerId, string customerName, string city, string customerType)
        {
            try
            {
                repo.AddCustomer(customerId, customerName, city, customerType);
                TempData["SuccessMessage"] = "Customer added successfully!";
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                ViewBag.ErrorMessage = "The Customer ID already exists or invalid data. Please try another ID.";
                return View();
            }
        }

        [HttpGet]
        public IActionResult Edit(int id)
        {
            var customer = repo.FindById(id);
            if (customer == null) 
                return NotFound();
            return View(customer);
        }
        [HttpPost]
        public IActionResult Edit(int customerId, string customerName, string city, string customerType)
        {
            repo.UpdateCustomer(customerId, customerName, city, customerType);
            TempData["SuccessMessage"] = "Customer updated successfully!";
            return RedirectToAction("Index");
        }
        
        [HttpPost]
        public IActionResult Delete(int id)
        {
            repo.RemoveCustomer(id);
            TempData["SuccessMessage"] = "Customer deleted successfully!";
            return RedirectToAction("Index");
        }
    }
}
