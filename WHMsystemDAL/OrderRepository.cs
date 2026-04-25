using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;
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
            string query = "SELECT * FROM orders WEHRE order_id = @OrderId";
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
                        TotalValue = reader["total_value"] == DBNull.Value ? 0.00 : (double)reader["total_value"],
                        FullFillmentDate = reader["fullfillment_date"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["fullfillment_date"],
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
                        TotalValue = reader["total_value"] == DBNull.Value ? 0.00 : (double)reader["total_value"],
                        FullFillmentDate = reader["fullfillment_date"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["fullfillment_date"],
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
                        TotalValue = reader["total_value"] == DBNull.Value ? 0.00 : (double)reader["total_value"],
                        FullFillmentDate = reader["fullfillment_date"] == DBNull.Value ? DateTime.MinValue : (DateTime)reader["fullfillment_date"],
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

    }
}
