using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using WHMsystem.Models;
using System.Data.SqlClient;
using Microsoft.SqlServer.Server;
using System.Runtime.InteropServices;

namespace WHMsystemDAL
{
    public class ActivityLogRepository
    {
        public List<ActivityLog> GetAllLogs()
        {
            List<ActivityLog> logs = new List<ActivityLog>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from activity_log;";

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
                        logs.Add(new ActivityLog()
                        {
                            LogId = (int)reader["log_id"],
                            UserId = (int)reader["user_id"],
                            Action = (ActivityLog.enActivityAction)Enum.Parse(typeof(ActivityLog.enActivityAction), reader["action"].ToString()),

                            TableName = reader["table_name"] == DBNull.Value ? null : (string)reader["table_name"],
                            RecordId = reader["record_id"] == DBNull.Value ? null : (int?)reader["record_id"],
                            Details = reader["details"] == DBNull.Value ? null : (string)reader["details"],
                            TimeStamp = reader["timestamp"] == DBNull.Value ? null : (DateTime?)reader["timestamp"]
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

            return logs;
        }

        //Later we can add more methods to filter logs by user, action, date range, etc.

        public bool AddNewLog(ActivityLog log)
        {
            bool IsAdded = false;

            string query = @"INSERT INTO activity_log (user_id, action, table_name, record_id, details,timestamp)
                             VALUES (@UserId, @Action, @TableName, @RecordId, @Details,@Timestamp);
                             Select SCOPE_IDENTITY();" ;

            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@UserId", log.UserId);
            cmd.Parameters.AddWithValue("@Action", log.Action.ToString());
            if (log.TableName == null) cmd.Parameters.AddWithValue("@TableName", DBNull.Value); 
            else cmd.Parameters.AddWithValue("@TableName", log.TableName);

            if(log.RecordId==null)cmd.Parameters.AddWithValue("@RecordId", DBNull.Value);
            else cmd.Parameters.AddWithValue("@RecordId", log.RecordId);

            if (log.Details == null) cmd.Parameters.AddWithValue("@Details", DBNull.Value); 
            else cmd.Parameters.AddWithValue("@Details", log.Details);

            if(log.TimeStamp==null)log.TimeStamp = DateTime.Now;
            if (log.TimeStamp == null) cmd.Parameters.AddWithValue("@Timestamp", DBNull.Value);
            else cmd.Parameters.AddWithValue("@Timestamp", log.TimeStamp);
            
            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                
                if(result!=null&&int.TryParse(result.ToString(), out int insertedId))
                {
                    log.LogId = insertedId;
                    IsAdded = true;
                }
            }
            catch (Exception ex)
            {
                // Log the exception or handle it as needed
                return false;
            }
            finally
            {
                connection.Close();
            }
            return IsAdded;

        }

        public bool DeleteLog(int logId)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();
            
            string query = "delete from activity_log where log_id = @LogId;";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@LogId", logId);

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch(Exception ex)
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
