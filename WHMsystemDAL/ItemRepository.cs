using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;

namespace WHMsystemDAL
{
    public class ItemRepository
    {
        public Item GetItemById(int itemId)
        {
            string query = "SELECT * FROM items WHERE item_id = @ItemId";

            SqlConnection cnn = ConnectionFactory.GetConnection();
            
            SqlCommand cmd = new SqlCommand(query, cnn);
            
            cmd.Parameters.AddWithValue("@ItemId", itemId);

            try
            {
                cnn.Open();

                SqlDataReader reader = cmd.ExecuteReader();
                
                if (reader.Read())
                {
                    return new Item()
                    {
                        ItemId = itemId,
                        Name = (string)reader["name"],
                        Description = (reader["description"] == DBNull.Value) ? string.Empty : (string)reader["description"],
                        Unit = (string)reader["unit"],
                        CategoryId = (int)reader["category_id"],
                        SupplierId = (int)reader["supplier_id"],
                        ReorderLevel = (int)reader["reorder_level"],
                        IsActive = (bool)reader["is_active"]
                    };
                }
            }
            catch { }
            finally
            {
                cnn.Close();
            }
            return null;
        }

        public List<Item> GetAllItems()
        {
            List<Item> Items = new List<Item>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from items";

            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Items.Add( new Item()
                    {
                        ItemId = (int)reader["item_id"],
                        Name = (string)reader["name"],
                        Description = (reader["description"] == DBNull.Value) ? string.Empty : (string)reader["description"],
                        Unit = (string)reader["unit"],
                        CategoryId = (int)reader["category_id"],
                        SupplierId = (int)reader["supplier_id"],
                        ReorderLevel = (int)reader["reorder_level"],
                        IsActive = (bool)reader["is_active"]
                    });
                }
            }

            catch (Exception ex)
            {

            }
            finally { conn.Close(); }

            return Items;
        }

        public bool AddNewItem(Item item)
        {
            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"INSERT INTO items(name,description,unit,category_id,supplier_id,reorder_level,is_active)
                             Values(@Name,@Description,@Unit,@CategoryId,@SupplierId,@ReorderLevel,@IsActive);
                              Select SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@Name",item.Name);
            
            if(!string.IsNullOrWhiteSpace(item.Description))
            {
                cmd.Parameters.AddWithValue("@Description",item.Description);
            }
            else cmd.Parameters.AddWithValue("@Description",DBNull.Value);
            
            cmd.Parameters.AddWithValue("@Unit", item.Unit);

            cmd.Parameters.AddWithValue("@CategoryId",item.CategoryId);

            cmd.Parameters.AddWithValue("@SupplierId", item.SupplierId);

            cmd.Parameters.AddWithValue("@ReorderLevel", item.ReorderLevel);

            cmd.Parameters.AddWithValue("@IsActive", item.IsActive);

            try
            {
                conn.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    item.ItemId = insertedId;
                    return true;
                }
            }

            catch (Exception ex)
            {

            }

            finally
            {
                conn.Close();
            }

            return false;
        }

        public bool UpdateItem(Item item)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Update items
                             set name = @Name,
                                description=@Description,
                                unit=@Unit,
                                category_id=@CategoryId,
                                supplier_id=@SupplierId,
                                reorder_level=@ReorderLevel,
                                is_active=@IsActive
                             Where item_id = @ItemId;";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@ItemId",item.ItemId);

            cmd.Parameters.AddWithValue("@Name", item.Name);

            if (!string.IsNullOrWhiteSpace(item.Description))
            {
                cmd.Parameters.AddWithValue("@Description", item.Description);
            }
            else cmd.Parameters.AddWithValue("@Description", DBNull.Value);

            cmd.Parameters.AddWithValue("@Unit", item.Unit);

            cmd.Parameters.AddWithValue("@CategoryId", item.CategoryId);

            cmd.Parameters.AddWithValue("@SupplierId", item.SupplierId);

            cmd.Parameters.AddWithValue("@ReorderLevel", item.ReorderLevel);

            cmd.Parameters.AddWithValue("@IsActive", item.IsActive);

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }

            catch
            {

            }

            finally
            {
                conn.Close();
            }

            return rowsAffected > 0;

        }

        public bool DeleteItem(int itemId)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "Delete From items where item_id = @ItemId";

            SqlCommand cmd = new SqlCommand(query,conn);
            cmd.Parameters.AddWithValue("@ItemId",itemId);

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }

            catch
            {
            }

            finally
            {
                conn.Close(); 
            }

            return rowsAffected > 0;
        }
    }
}
