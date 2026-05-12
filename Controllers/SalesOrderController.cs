using Microsoft.AspNetCore.Mvc;
using WebERP.Data;

namespace WebERP.Controllers
{
    public class SalesOrderController : Controller
    {
        private readonly SalesOrderRepository repo;

        public SalesOrderController(SalesOrderRepository repo)
        {
            this.repo = repo;
        }

        public IActionResult Index()
        {
            // Dropdown customers để dùng lúc Thêm mới/Sửa
            ViewBag.Customers = repo.GetAllCustomersForDropdown();
            return View();
        }

        [HttpGet]
        public IActionResult GetData(int page = 1, int size = 10, string search = "")
        {
            var result = repo.GetSalesOrdersPaged(page, size, search);
            return Json(result);
        }

        [HttpPost]
        public IActionResult Create(int customerId, string status)
        {
            try
            {
                repo.AddSalesOrder(customerId, status);
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult SaveFullOrder([FromBody] System.Text.Json.Nodes.JsonObject payload)
        {
            try
            {
                int orderId = (int)payload["orderId"];
                int customerId = (int)payload["customerId"];
                string status = (string)payload["status"];
                var details = payload["details"].AsArray();

                int finalOrderId = repo.SaveFullOrder(orderId, customerId, status, details);
                
                return Ok(new { success = true, orderId = finalOrderId });
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Edit(int orderId, int customerId, string status)
        {
            try
            {
                repo.UpdateSalesOrderStatus(orderId, status);
                repo.UpdateSalesOrderCustomer(orderId, customerId);
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Delete(int id)
        {
            try
            {
                repo.RemoveSalesOrder(id);
                return RedirectToAction("Index");
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
