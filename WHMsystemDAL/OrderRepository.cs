using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
namespace WHMsystemDAL
{
    public class OrderRepository
    {
        public bool PlaceOrder(Order order)
        {
            string query = @"INSERT INTO orders (customer_id, user_id, placed_date, status, total_value, fullfillment_date)
                             VALUES (@CustomerId, @UserId, @PlacedDate, @Status, @TotalValue, @FullFillmentDate);SELECT SCOPE_IDENTITY()";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@CustomerId", order.CustomerId);
            cmd.Parameters.AddWithValue("@UserId", order.UserId);
            cmd.Parameters.AddWithValue("@PlacedDate", order.PlacedDate);
            cmd.Parameters.AddWithValue("@Status", order.Status);
            if (order.TotalValue != null)
                cmd.Parameters.AddWithValue("@TotalValue", order.TotalValue);
            else
                cmd.Parameters.AddWithValue("@TotalValue", DBNull.Value);
            if (order.FullFillmentDate != null)
                cmd.Parameters.AddWithValue("@FullFillmentDate", order.FullFillmentDate);
            else
                cmd.Parameters.AddWithValue("@FullFillmentDate", DBNull.Value);


            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    order.OrderId = insertedId;
                    return true;
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return false;
        }
        public Order GetOrderById(int OrderId)
        {
            string query = "SELECT * FROM orders WHERE order_id = @OrderId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@OrderId", OrderId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Order()
                    {
                        OrderId = OrderId,
                        CustomerId = (int)reader["customer_id"],
                        UserId = (int)reader["user_id"],
                        PlacedDate = (DateTime)reader["placed_date"],
                        Status = (Order.enOrderStatus)reader["status"],
                        TotalValue = reader["total_value"] == DBNull.Value ? null : (double?)Convert.ToDouble(reader["total_value"]),
                        FullFillmentDate = reader["fullfillment_date"] == DBNull.Value ? null : (DateTime?)reader["fullfillment_date"],
                    };
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return null;
        }
        public OrderDetailsViewModel GetOrderDetailsById(int orderId)
        {
            SqlConnection connection = ConnectionFactory.GetConnection();
            string query = @"select orders.order_id,orders.status,orders.total_value,customers.first_name + ' ' + customers.last_name as customer_name
                            from orders inner join customers on
                            orders.customer_id=customers.customer_id
                            where order_id=@OrderId;";
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new OrderDetailsViewModel()
                    {
                        OrderId = (int)reader["order_id"],
                        CustomerName = (string)reader["customer_name"],
                        OrderStatus = (OrderDetailsViewModel.enOrderStatus)reader["status"],
                        TotalPrice = reader["total_value"] == DBNull.Value ? null : (double?)Convert.ToDouble(reader["total_value"])
                    };
                }

            }
            catch { }
            finally { connection.Close(); }
            return null;
        }
        public List<Order> GetAllOrders()
        {
            string query = "SELECT * FROM orders";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);
            List<Order> orders = new List<Order>();

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows)
                    return null;

                while (reader.Read())
                {
                    orders.Add(new Order()
                    {
                        OrderId = (int)reader["order_id"],
                        CustomerId = (int)reader["customer_id"],
                        UserId = (int)reader["user_id"],
                        PlacedDate = (DateTime)reader["placed_date"],
                        Status = (Order.enOrderStatus)reader["status"],
                        TotalValue = reader["total_value"] == DBNull.Value ? null : (double?)Convert.ToDouble(reader["total_value"]),
                        FullFillmentDate = reader["fullfillment_date"] == DBNull.Value ? null : (DateTime?)reader["fullfillment_date"],
                    });
                }
                return orders;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return null;
        }
        public List<Order> GetAllOrdersByCustomerId(int CustomerId)
        {
            string query = "SELECT * FROM orders WHERE customer_id = @CustomerId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@CustomerId", CustomerId);

            List<Order> orders = new List<Order>();

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows)
                    return null;

                while (reader.Read())
                {
                    orders.Add(new Order()
                    {
                        OrderId = (int)reader["order_id"],
                        CustomerId = CustomerId,
                        UserId = (int)reader["user_id"],
                        PlacedDate = (DateTime)reader["placed_date"],
                        Status = (Order.enOrderStatus)reader["status"],
                        TotalValue = reader["total_value"] == DBNull.Value ? null : (double?)Convert.ToDouble(reader["total_value"]),
                        FullFillmentDate = reader["fullfillment_date"] == DBNull.Value ? null : (DateTime?)reader["fullfillment_date"],
                    });
                }
                return orders;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return null;
        }
        public bool UpdateOrder(Order order)
        {
            string query = @"UPDATE orders SET customer_id = @CustomerId
, user_id = @UserId
, placed_date = @PlacedDate
, status = @Status
, total_value = @TotalValue
, fullfillment_date=@FullFillmentDate WHERE order_id = @OrderId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@OrderId", order.OrderId);
            cmd.Parameters.AddWithValue("@CustomerId", order.CustomerId);
            cmd.Parameters.AddWithValue("@UserId", order.UserId);
            cmd.Parameters.AddWithValue("@PlacedDate", order.PlacedDate);
            cmd.Parameters.AddWithValue("@Status", order.Status);
            if (order.TotalValue != null)
                cmd.Parameters.AddWithValue("@TotalValue", order.TotalValue);
            else
                cmd.Parameters.AddWithValue("@TotalValue", DBNull.Value);
            if (order.FullFillmentDate != null)
                cmd.Parameters.AddWithValue("@FullFillmentDate", order.FullFillmentDate);
            else
                cmd.Parameters.AddWithValue("@FullFillmentDate", DBNull.Value);


            try
            {
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return (rowsAffected > 0);
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return false;
        }
        public bool DeleteOrder(int OrderId)
        {
            string query = @"DELETE FROM orders WHERE order_id = @OrderId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@OrderId", OrderId);

            try
            {
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return (rowsAffected > 0);
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return false;
        }
        public bool FullFillOrder(Order order)
        {
            string query = @"UPDATE orders SETstatus = @Status
, fullfillment_date= @FullFillmentDate WHERE order_id = @OrderId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@OrderId", order.OrderId);
            order.Status = Order.enOrderStatus.Done;
            cmd.Parameters.AddWithValue("@Status", order.Status);
            order.FullFillmentDate = DateTime.Now;
            cmd.Parameters.AddWithValue("@FullFillmentDate", order.FullFillmentDate);

            try
            {
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return (rowsAffected > 0);
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return false;
        }
        public List<OrderItemViewModel> GetAllOrderItemWithItemAndSectionNames(int orderId)
        {
            List<OrderItemViewModel> orderItems = new List<OrderItemViewModel>();

            SqlConnection conn = ConnectionFactory.GetConnection();
            string query = @"
                SELECT 
                    items.name as ItemName,
                    sections.name as SectionName,
                    order_items.price,
                    order_items.quantity
                FROM order_items 
                INNER JOIN Items  ON order_items.Item_Id = items.item_id
                LEFT JOIN Sections  ON order_items.section_id = sections.section_id
                WHERE order_items.order_id = @OrderId";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@OrderId", orderId);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    orderItems.Add(new OrderItemViewModel
                    {
                        ItemName = (string)reader["ItemName"],
                        SectionName = reader["SectionName"] == DBNull.Value ? null : reader["SectionName"].ToString(),
                        Price = (decimal)reader["Price"],
                        Quantity = (int)reader["Quantity"]
                    });
                }
            }
            catch { }
            finally
            {
                conn.Close();
            }
            return orderItems;

        }

    }
}
