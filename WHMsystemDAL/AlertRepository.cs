using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;


namespace WHMsystemDAL
{
    public class AlertRepository
    {
        public Alert GetAlertById(int alertId)
        {
            string query = "SELECT * FROM alerts WHERE alert_id = @AlertId";

            SqlConnection cnn = ConnectionFactory.GetConnection();

            SqlCommand cmd = new SqlCommand(query, cnn);

            cmd.Parameters.AddWithValue("@AlertId", alertId);

            try
            {
                cnn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Alert()
                    {
                        AlertId = alertId,
                        ItemId = (int)reader["item_id"],
                        SectionId = (int)reader["section_id"],
                        AlertType = (int)reader["alert_type"],
                        Message = (string)reader["message"],
                        IsResolved = (bool)reader["is_resolved"],
                        CreatedAt = (DateTime)reader["created_at"]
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

        public List<Alert> GetAllAlerts()
        {
            List<Alert> Alerts = new List<Alert>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from alerts";

            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Alerts.Add(new Alert()
                    {
                        AlertId = (int)reader["alert_id"],
                        ItemId = (int)reader["item_id"],
                        SectionId = (int)reader["section_id"],
                        AlertType = (int)reader["alert_type"],
                        Message = (string)reader["message"],
                        IsResolved = (bool)reader["is_resolved"],
                        CreatedAt = (DateTime)reader["created_at"]
                    });
                }
            }

            catch (Exception ex)
            {

            }
            finally { conn.Close(); }

            return Alerts;
        }

        public bool AddNewAlert(Alert alert)
        {
            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"INSERT INTO alerts(item_id,section_id,alert_type,message,is_resolved,created_at)
                             Values(@item_id,@section_id,@alert_type,@message,@is_resolved,@created_at);
                              Select SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@item_id", alert.ItemId);

            cmd.Parameters.AddWithValue("@section_id", alert.SectionId);

            cmd.Parameters.AddWithValue("@alert_type", alert.AlertType);

            cmd.Parameters.AddWithValue("@message", alert.Message);

            cmd.Parameters.AddWithValue("@is_resolved", alert.IsResolved);

            cmd.Parameters.AddWithValue("@created_at", alert.CreatedAt);

            try
            {
                conn.Open();

                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    alert.AlertId = insertedId;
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

        //better than UpdateAlert
        public bool ResolveAlert(int AlertId)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Update alerts 
                             Set is_resolved = 1 
                             Where alert_id=@AlertId;";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@AlertId",AlertId);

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


        public bool DeleteAlert(int alertId)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "Delete From alerts where alert_id = @AlertId";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@AlertId", alertId);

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
