using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebERP.Models
{
    public class Customer
    {
        [Key]
        public int customerId { get; private set; }
        public string customerName { get; private set; }
        public string city { get; private set; }
        public string customerType { get; private set; }

        public Customer(int customerId, string customerName, string city, string customerType)
        {
            this.customerId = customerId;
            this.customerName = customerName;
            this.city = city;
            this.customerType = customerType;
        }
        public Customer()
        {

        }
    }
}
