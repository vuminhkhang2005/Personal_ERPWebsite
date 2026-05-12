using Microsoft.Data.SqlClient;
using System.Collections.Generic;

namespace WebERP.Data
{
    public class OrderDetailRepository
    {
        private readonly DbHelper db;

        public OrderDetailRepository(DbHelper db)
        {
            this.db = db;
        }

        public object GetOrderDetails(int orderId)
        {
            var list = new List<object>();

            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("sp_get_order_details", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@orderid", orderId);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            detailId = Convert.ToInt32(reader["detailid"]),
                            orderId = Convert.ToInt32(reader["orderid"]),
                            productId = Convert.ToInt32(reader["productid"]),
                            productName = reader["productname"].ToString(),
                            quantity = Convert.ToInt32(reader["quantity"]),
                            unitPrice = Convert.ToDecimal(reader["unitprice"]),
                            total = Convert.ToInt32(reader["quantity"]) * Convert.ToDecimal(reader["unitprice"])
                        });
                    }
                }
            }
            // Tabulator sub-table ko cần phân trang
            return list;
        }

        public void AddOrderDetail(int orderId, int productId, int quantity)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("sp_insert_order_detail", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@orderid", orderId);
                cmd.Parameters.AddWithValue("@productid", productId);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                cmd.ExecuteNonQuery();
            }
        }

        public void UpdateOrderDetailQuantity(int detailId, int quantity)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand(@"
                    DECLARE @orderid INT;
                    SELECT @orderid = orderid FROM OrderDetails WHERE DetailId = @detailid;
                    UPDATE OrderDetails SET Quantity = @quantity WHERE DetailId = @detailid;
                    UPDATE SalesOrders SET TotalAmount = ISNULL((SELECT SUM(Quantity * UnitPrice) FROM OrderDetails WHERE OrderId = @orderid), 0) WHERE OrderId = @orderid;
                ", conn);
                cmd.Parameters.AddWithValue("@detailid", detailId);
                cmd.Parameters.AddWithValue("@quantity", quantity);
                cmd.ExecuteNonQuery();
            }
        }

        public void RemoveOrderDetail(int detailId)
        {
            using (var conn = db.GetConnection())
            {
                conn.Open();
                var cmd = new SqlCommand("sp_delete_order_detail", conn);
                cmd.CommandType = System.Data.CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@detailid", detailId);
                cmd.ExecuteNonQuery();
            }
        }

        public List<object> GetAllProductsForDropdown()
        {
            var list = new List<object>();
            using (var conn = db.GetConnection())
            {
                conn.Open();
                // Dùng Raw SQL để gọi trực tiếp Function fn_get_stock_qty
                var cmd = new SqlCommand("SELECT ProductId, ProductName, UnitPrice, dbo.fn_get_stock_qty(ProductId) AS StockQty FROM Products ORDER BY ProductName", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        list.Add(new
                        {
                            value = Convert.ToInt32(reader["ProductId"]),
                            label = $"[{reader["ProductId"]}] {reader["ProductName"]} - ${Convert.ToDecimal(reader["UnitPrice"])} (Stock: {reader["StockQty"]})",
                            unitPrice = Convert.ToDecimal(reader["UnitPrice"]),
                            stockQty = Convert.ToInt32(reader["StockQty"])
                        });
                    }
                }
            }
            return list;
        }
    }
}
