using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using WHMsystem.Models;
using System.Runtime.InteropServices;

namespace WHMsystemDAL
{
    public class DamagedItemRepository
    {
        public List<DamagedItem> GetAllDamageItems()
        {

            List<DamagedItem> list = new List<DamagedItem>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from damaged_items;";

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
                        list.Add(new DamagedItem()
                        {
                            DamagedId = (int)reader["damage_id"],
                            ItemId = (int)reader["item_id"],
                            SectionId = (int)reader["section_id"],
                            Quantity = (int)reader["quantity"],
                            Reason = (string)reader["reason"],
                            ReportedBy = (int)reader["reported_by"],
                            DateReported = (DateTime)reader["date_reported"]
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

        // List of damaged one Item in AllSections
        // List of AllDamagedItems in Section
        // DamageItem By Id

        public bool AddDamageItem(DamagedItem damagedItem)
        {
            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"INSERT INTO [dbo].[damaged_items]
                                   ([item_id]
                                   ,[section_id]
                                   ,[quantity]
                                   ,[reason]
                                   ,[reported_by]
                                   ,[date_reported])
                             VALUES
                                   (@ItemId,@SectionId,@Quantity,@Reason,@ReportedBy,@DateReported);
                             Select SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ItemId", damagedItem.ItemId);
            cmd.Parameters.AddWithValue("@SectionId", damagedItem.SectionId);
            cmd.Parameters.AddWithValue("@Quantity", damagedItem.Quantity);
            cmd.Parameters.AddWithValue("@Reason", damagedItem.Reason);
            cmd.Parameters.AddWithValue("@ReportedBy", damagedItem.ReportedBy);
            cmd.Parameters.AddWithValue("@DateReported", damagedItem.DateReported);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    damagedItem.DamagedId = insertedId;
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            finally { conn.Close(); }
            return false;

        }

        public bool DeleteDamageItem(int damagedId)
        {
            SqlConnection conn = ConnectionFactory.GetConnection();
            string query = @"DELETE FROM [dbo].[damaged_items]
                             WHERE damage_id=@DamageId;";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@DamageId", damagedId);
            try
            {
                conn.Open();

                int rowsAffected = cmd.ExecuteNonQuery();

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
            }
            finally { conn.Close(); }
            return false;
        }

        public bool UpdateDamageItem(DamagedItem damagedItem)
        {
            SqlConnection conn = ConnectionFactory.GetConnection();
            string query = @"UPDATE [dbo].[damaged_items]
                             SET item_id=@ItemId,
                                 section_id=@SectionId,
                                 quantity=@Quantity,
                                 reason=@Reason,
                                 reported_by=@ReportedBy,
                                 date_reported=@DateReported
                             WHERE damage_id=@DamageId;";
            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@DamageId", damagedItem.DamagedId);
            cmd.Parameters.AddWithValue("@ItemId", damagedItem.ItemId);
            cmd.Parameters.AddWithValue("@SectionId", damagedItem.SectionId);
            cmd.Parameters.AddWithValue("@Quantity", damagedItem.Quantity);
            cmd.Parameters.AddWithValue("@Reason", damagedItem.Reason);
            cmd.Parameters.AddWithValue("@ReportedBy", damagedItem.ReportedBy);
            cmd.Parameters.AddWithValue("@DateReported", damagedItem.DateReported);
            try
            {
                conn.Open();

                int rowsAffected = cmd.ExecuteNonQuery();

                return rowsAffected > 0;
            }
            catch (Exception ex)
            {
            }
            finally { conn.Close(); }
            return false;
        }
    }
}
