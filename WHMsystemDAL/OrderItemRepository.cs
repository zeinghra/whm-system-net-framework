using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;
namespace WHMsystemDAL
{
    public class OrderItemRepository
    {
        public OrderItem GetOrderItem(int orderItemId)
        {
            string query = @"SELECT * FROM order_items WHERE order_item_id = @OrderItemId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@OrderItemId", orderItemId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new OrderItem()
                    {
                        OrderItemId = (int)reader["order_item_id"],
                        OrderId = (int)reader["order_id"],
                        ItemId = (int)reader["item_id"],
                        SectionId = (int)reader["section_id"],
                        Quantity = (int)reader["quantity"],
                        UnitPrice = (double)reader["price"]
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
        public bool UpdateOrderItem(OrderItem orderItem)
        {
            string query = @"UPDATE order_items SET quantity = @Quantity, price = @UnitPrice, section_id = @SectionId WHERE order_item_id = @OrderItemId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@OrderItemId", orderItem.OrderItemId);
            cmd.Parameters.AddWithValue("@Quantity", orderItem.Quantity);
            cmd.Parameters.AddWithValue("@UnitPrice", orderItem.UnitPrice);
            cmd.Parameters.AddWithValue("@SectionId", orderItem.SectionId);

            try
            {
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return false;
        }
        public bool DeleteOrderItem(int orderItemId)
        {
            string query = @"DELETE FROM order_items WHERE order_item_id = @OrderItemId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@OrderItemId", orderItemId);

            try
            {
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return false;
        }
        public bool DeleteAllOrderItemsForOrder(int OrderId)
        {
            string query = @"DELETE FROM order_items WHERE order_id = @OrderId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@OrderId", OrderId);

            try
            {
                connection.Open();
                int rowsAffected = cmd.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return false;
        }
        public bool AddOrderItem(OrderItem orderItem)
        {
            string query = @"INSERT INTO order_items (order_id, item_id, section_id, quantity, price) VALUES (@OrderId, @ItemId , @SectionId , @Quantity , @UnitPrice);SELECT SCOPE_IDENTITY()";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@OrderId", orderItem.OrderId);
            cmd.Parameters.AddWithValue("@ItemId", orderItem.ItemId);
            if (orderItem.SectionId != null)
                cmd.Parameters.AddWithValue("@SectionId", orderItem.SectionId);
            else
                cmd.Parameters.AddWithValue("@SectionId", DBNull.Value);

            cmd.Parameters.AddWithValue("@Quantity", orderItem.Quantity);
            cmd.Parameters.AddWithValue("@UnitPrice", orderItem.UnitPrice);


            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    orderItem.OrderItemId = insertedId;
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
        public List<OrderItem> GetAllOrderItemsByOrderId(int OrderId)
        {
            List<OrderItem> orderItems = new List<OrderItem>();
            string query = "SELECT * FROM order_items";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows)
                    return null;

                while (reader.Read())
                {
                    orderItems.Add(new OrderItem()
                    {
                        OrderItemId = (int)reader["order_item_id"],
                        OrderId = OrderId,
                        ItemId = (int)reader["item_id"],
                        SectionId = reader["section_id"] == DBNull.Value ? null : (int?)reader["section_id"],
                        Quantity = (int)reader["quantity"],
                        UnitPrice = (double)Convert.ToDouble(reader["price"])
                    });
                }
                return orderItems;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return null;
        }

    }
}
