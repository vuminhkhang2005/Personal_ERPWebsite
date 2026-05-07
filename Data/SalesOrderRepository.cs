using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;
using WebERP.Models;

namespace WebERP.Data
{
    public class SalesOrderRepository
    {
        private readonly DbHelper db;

        public SalesOrderRepository(DbHelper db)
        {
            this.db = db;
        }

        public object GetSalesOrdersPaged(int page, int size, string searchTerm)
        {
            var list = new List<object>();
            int totalRecords = 0;

            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("sp_get_sales_orders_paged", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@page_number", page);
                cmd.Parameters.AddWithValue("@page_size", size);
                cmd.Parameters.AddWithValue("@search_term", searchTerm ?? "");

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            orderId = Convert.ToInt32(reader["orderid"]),
                            customerId = Convert.ToInt32(reader["customerid"]),
                            customerName = reader["customername"].ToString(),
                            orderDate = Convert.ToDateTime(reader["orderdate"]).ToString("yyyy-MM-dd HH:mm"),
                            status = reader["status"].ToString(),
                            totalAmount = Convert.ToDecimal(reader["totalamount"])
                        });

                        totalRecords = Convert.ToInt32(reader["totalcount"]);
                    }
                }
            }

            int lastPage = (int)Math.Ceiling((double)totalRecords / size);
            if (lastPage == 0) lastPage = 1;

            return new
            {
                last_page = lastPage,
                data = list
            };
        }

        public int AddSalesOrder(int customerId, string status)
        {
            int newOrderId = 0;
            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("sp_insert_sales_order", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@customerid", customerId);
                cmd.Parameters.AddWithValue("@orderdate", DateTime.Now);
                cmd.Parameters.AddWithValue("@status", status);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        newOrderId = Convert.ToInt32(reader["neworderid"]);
                    }
                }
            }
            return newOrderId;
        }

        public void UpdateSalesOrderStatus(int orderId, string status)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("sp_update_sales_order_status", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@orderid", orderId);
                cmd.Parameters.AddWithValue("@status", status);
                cmd.ExecuteNonQuery();
            }
        }
        
        public void UpdateSalesOrderCustomer(int orderId, int customerId)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE SalesOrders SET CustomerId = @customerid WHERE OrderId = @orderid", conn);
                cmd.Parameters.AddWithValue("@orderid", orderId);
                cmd.Parameters.AddWithValue("@customerid", customerId);
                cmd.ExecuteNonQuery();
            }
        }

        public void RemoveSalesOrder(int orderId)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM OrderDetails WHERE OrderId = @orderid; DELETE FROM SalesOrders WHERE OrderId = @orderid;", conn);
                cmd.Parameters.AddWithValue("@orderid", orderId);
                cmd.ExecuteNonQuery();
            }
        }

        public List<object> GetAllCustomersForDropdown()
        {
            var list = new List<object>();
            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT CustomerId, CustomerName FROM Customers ORDER BY CustomerName", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            value = (int)reader["CustomerId"],
                            label = $"[{(int)reader["CustomerId"]}] {reader["CustomerName"].ToString()}"
                        });
                    }
                }
            }
            return list;
        }
    }
}
