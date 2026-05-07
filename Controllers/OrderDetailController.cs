using Microsoft.AspNetCore.Mvc;
using WebERP.Data;

namespace WebERP.Controllers
{
    public class OrderDetailController : Controller
    {
        private readonly OrderDetailRepository repo;

        public OrderDetailController(OrderDetailRepository repo)
        {
            this.repo = repo;
        }

        [HttpGet]
        public IActionResult GetData(int orderId)
        {
            var result = repo.GetOrderDetails(orderId);
            return Json(result);
        }
        
        [HttpGet]
        public IActionResult GetProducts()
        {
            var result = repo.GetAllProductsForDropdown();
            return Json(result);
        }

        [HttpPost]
        public IActionResult Create(int orderId, int productId, int quantity)
        {
            try
            {
                repo.AddOrderDetail(orderId, productId, quantity);
                return Ok();
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpPost]
        public IActionResult Edit(int detailId, int quantity)
        {
            try
            {
                repo.UpdateOrderDetailQuantity(detailId, quantity);
                return Ok();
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
                repo.RemoveOrderDetail(id);
                return Ok();
            }
            catch (System.Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }
    }
}
