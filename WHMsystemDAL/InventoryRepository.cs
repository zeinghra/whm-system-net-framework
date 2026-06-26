using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;

namespace WHMsystemDAL
{
    public class InventoryRepository
    {
        public List<Inventory> GetAllItemsInAllSections()
        {
            List<Inventory> list = new List<Inventory>();
            
            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from inventory";

            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows) return null;
                else
                {
                    while (reader.Read())
                    {
                        list.Add(new Inventory()
                        {
                            ItemId = (int)reader["item_id"],
                            SectionId = (int)reader["section_id"],
                            Quantity = (int)reader["quantity"],
                            LastUpdated = (reader["last_updated"] == DBNull.Value) ?  DateTime.MinValue : (DateTime)reader["last_updated"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                conn.Close();
            }

            return list;
        }

        public List<Inventory> GetItemInAllSections(int itemId)
        {
            List<Inventory> list = new List<Inventory>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"select * from inventory
                            Where item_id = @ItemId";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@ItemId",itemId);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows) return null;
                else
                {
                    while (reader.Read())
                    {
                        list.Add(new Inventory()
                        {
                            ItemId = itemId,
                            SectionId = (int)reader["section_id"],
                            Quantity = (int)reader["quantity"],
                            LastUpdated = (reader["last_updated"] == DBNull.Value) ? DateTime.MinValue : (DateTime)reader["last_updated"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                conn.Close();
            }

            return list;
        }

        public List<Inventory> GetAllItemsinSection(int sectionId)
        {
            List<Inventory> list = new List<Inventory>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"select * from inventory
                            Where section_id = @SectionId";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@SectionId",sectionId);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows) return null;
                else
                {
                    while (reader.Read())
                    {
                        list.Add(new Inventory()
                        {
                            ItemId = (int)reader["item_id"],
                            SectionId = sectionId,
                            Quantity = (int)reader["quantity"],
                            LastUpdated = (reader["last_updated"] == DBNull.Value) ? DateTime.MinValue : (DateTime)reader["last_updated"]
                        });
                    }
                }
            }
            catch (Exception ex)
            {

            }
            finally
            {
                conn.Close();
            }

            return list;
        }

        public List<InventoryViewModel> GetAllInventoriesWithItemAndSectionNames()
        {
            List<InventoryViewModel> inventories = new List<InventoryViewModel>();
            SqlConnection conn = ConnectionFactory.GetConnection();
            string query = @"select items.name as Item_name,sections.name as Section_name,inventory.quantity,inventory.last_updated 
                           from inventory inner join items on inventory.item_id=items.item_id 
                                       inner join sections on inventory.section_id=sections.section_id;";

            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while(reader.Read())
                {
                    inventories.Add(new InventoryViewModel()
                    {
                        ItemName = (string)reader["Item_name"],
                        SectionName = (string)reader["Section_name"],
                        Quantity = (int)reader["quantity"],
                        LastUpdated = (reader["last_updated"] == DBNull.Value) ? DateTime.MinValue : (DateTime)reader["last_updated"]
                    });
                }
            }
            catch { }

            finally { conn.Close(); }
           
            return inventories;
        }
        public List<InventoryViewModel> GetAllItemsInSectionWithItemAndSectionNames(int sectionId)
        {
            List<InventoryViewModel> inventories = new List<InventoryViewModel>();
            SqlConnection conn = ConnectionFactory.GetConnection();
            string query = @"select items.name as Item_name,sections.name as Section_name,inventory.quantity,inventory.last_updated 
                           from inventory inner join items on inventory.item_id=items.item_id 
                                       inner join sections on inventory.section_id=sections.section_id
                           Where sections.section_id=@SectionId;";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@SectionId", sectionId);
            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    inventories.Add(new InventoryViewModel()
                    {
                        ItemName = (string)reader["Item_name"],
                        SectionName = (string)reader["Section_name"],
                        Quantity = (int)reader["quantity"],
                        LastUpdated = (reader["last_updated"] == DBNull.Value) ? DateTime.MinValue : (DateTime)reader["last_updated"]
                    });
                }
            }
            catch { }

            finally { conn.Close(); }

            return inventories;
        }
        public Inventory GetIteminSection(int itemId,int sectionId)
        {
            
            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"select * from inventory
                            Where item_id = @ItemId and section_id = @SectionId";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ItemId", itemId);
            cmd.Parameters.AddWithValue("@SectionId", sectionId);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows)
                {
                    return new Inventory()
                        {
                            ItemId = itemId,
                            SectionId = sectionId,
                            Quantity = (int)reader["quantity"],
                            LastUpdated = (reader["last_updated"] == DBNull.Value) ? DateTime.MinValue : (DateTime)reader["last_updated"]
                        };
                    }
            }
            
            catch (Exception ex)
            {

            }
            finally
            {
                conn.Close();
            }
            return null;
        }
        

        public static int GetItemQuantityInSection(int ItemId, int SectionId)
        {
            

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"select quantity from inventory
                            Where item_id = @ItemId and section_id = @SectionId;";

            SqlCommand cmd = new SqlCommand(query,conn);
            cmd.Parameters.AddWithValue("@ItemId",ItemId);
            cmd.Parameters.AddWithValue("@SectionId",SectionId);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int quantity))
                {
                    return quantity;
                }

                
            }
            catch (Exception ex)
            {

            }
            finally { conn.Close(); }

            return 0;
        }

        public int GetTotalQuantity(int itemId)
        {
            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"select sum(quantity) from inventory
                            Where item_id = @ItemId;";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ItemId", itemId);
            

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int quantity))
                {
                    return quantity;
                }


            }
            catch (Exception ex)
            {

            }
            finally { conn.Close(); }

            return 0;
        }

        public static bool IsInventoryExists(int itemId,int sectionId)
        {
            

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"select found = 1 from inventory
                             where item_id=@ItemId and section_id = @sectionId;";

            SqlCommand cmd = new SqlCommand(query,conn);
            cmd.Parameters.AddWithValue("@ItemId", itemId);
            cmd.Parameters.AddWithValue("@SectionId", sectionId);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null)
                {
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            finally { conn.Close(); }

            return false;

        }

        public static bool AddIfNotExists(int itemId,int sectionId,int Quantity)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();
            string query = @"insert into inventory(item_id,section_id,quantity,last_updated)
                            Values(@ItemId,@SectionId,@Quantity,GetDate());";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ItemId", itemId);
            cmd.Parameters.AddWithValue("@SectionId", sectionId);
            cmd.Parameters.AddWithValue("@Quantity", Quantity);

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }

            catch (Exception ex)
            {

            }

            finally { conn.Close(); }

            return rowsAffected > 0;
        }

        public static bool UpdateQuantity(int ItemId,int SectionId,int Quantity)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Update inventory 
                             Set quantity = @Quantity,
                                 last_updated = GetDate()
                             Where item_id = @ItemId and section_id = @SectionId;";


            SqlCommand cmd = new SqlCommand(query, conn);   
            cmd.Parameters.AddWithValue("@ItemId", ItemId);
            cmd.Parameters.AddWithValue("@SectionId", SectionId);
            cmd.Parameters.AddWithValue("@Quantity",Quantity);
            

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }

            catch(Exception ex) 
            {

            }

            finally { conn.Close(); }

            return rowsAffected > 0;
        }


    }
}
