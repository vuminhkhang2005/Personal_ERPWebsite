using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Net.Http.Headers;

namespace WebERP.Models
{
    public class OrderDetail
    {
        [Key]
        public int DetailId {  get; private set; }
        public int OrderId { get; private set; }
        
        [ForeignKey("OrderId")]
        public SalesOrder SalesOrder { get; private set; }
        
        public int ProductId {  get; private set; }
        [ForeignKey("ProductId")]
        public Product Product { get; private set; }
        public int Quantity { get; private set; }
        public decimal UnitPrice { get; private set; }

        private OrderDetail()
        {

        }
        public OrderDetail(SalesOrder order, Product product, int quantity)
        {
            this.SalesOrder = order;
            this.Product = product;
            this.Quantity = quantity;
        }

        public void IncreaseQuantity()
        {
            this.Quantity ++;
        }
        public void DecreaseQuantity()
        {
            this.Quantity--;
            if (Quantity < 0) Quantity = 0;
        }
        public decimal GetTotalAmount()
        {
            return Quantity * UnitPrice;
        }
    }
}
