using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebERP.Models
{

    public class SalesOrder
    {
        [Key]
        public int OrderId { get; private set; }

        public int CustomerId { get; private set; }

        [ForeignKey("CustomerId")]
        public Customer Customer { get; private set; }

        public DateTime OrderDate { get; private set; }

        public string Status { get; private set; }

        public decimal TotalAmount { get; private set; }

        public ICollection<OrderDetail> OrderDetails { get; private set; } = new List<OrderDetail>();


        public SalesOrder(int customerId)
        {
            CustomerId = customerId;
            OrderDate = DateTime.Now;
            Status = "Pending";
            TotalAmount = 0;
        }


        public void AddItem(Product product, int quantity)
        {
            var detail = new OrderDetail(this, product, quantity);
            OrderDetails.Add(detail);

            TotalAmount += product.UnitPrice * quantity;
        }

        public void Complete()
        {
            Status = "Completed";
        }

        public void Reject()
        {
            Status = "Rejected";
        }

        public void SetBackOrder()
        {
            Status = "Backorder";
        }
    }
}
