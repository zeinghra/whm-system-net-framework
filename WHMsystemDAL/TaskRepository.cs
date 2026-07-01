using System.Collections.Generic;
using System.Data.SqlClient;

namespace WHMsystemDAL
{
    public class TaskRepository
    {
        public WHMsystem.Models.Task GetTaskById(int taskId)
        {
            string query = "SELECT * FROM tasks WHERE task_id=@taskId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@taskId", taskId);


            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new WHMsystem.Models.Task
                    {
                        TaskId = taskId,
                        WorkerId = (int)reader["worker_id"],
                        OrderId = (int)reader["order_id"],
                        ItemId = (int)reader["item_id"],
                        SectionId = (int)reader["section_id"],
                        QuantityToPick = (int)reader["quantity_to_pick"],
                        Status = (WHMsystem.Models.Task.enTaskStatus)reader["status"]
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
        public bool AddNewTask(WHMsystem.Models.Task task)
        {
            string query = @"INSERT INTO tasks (worker_id, order_id, item_id, section_id, quantity_to_pick, status)
                                        VALUES (@WorkerId, @OrderId, @ItemId, @SectionId, @QuantityToPick, @Status);
                                        SELECT SCOPE_IDENTITY();";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@WorkerId", task.WorkerId);
            cmd.Parameters.AddWithValue("@OrderId", task.OrderId);
            cmd.Parameters.AddWithValue("@ItemId", task.ItemId);
            cmd.Parameters.AddWithValue("@SectionId", task.SectionId);
            cmd.Parameters.AddWithValue("@QuantityToPick", task.QuantityToPick);
            cmd.Parameters.AddWithValue("@Status", task.Status);


            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    task.TaskId = insertedId;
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
        public bool UpdateTask(WHMsystem.Models.Task task)
        {
            string query = @"UPDATE tasks
                             SET order_id = @OrderId,
                                 worker_id = @WorkerId,
                                 item_id = @ItemId,
                                 section_id = @SectionId,
                                 quantity_to_pick = @QuantityToPick,
                                 status = @Status
                            WHERE task_id = @TaskId;";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@TaskId", task.TaskId);
            cmd.Parameters.AddWithValue("@WorkerId", task.WorkerId);
            cmd.Parameters.AddWithValue("@OrderId", task.OrderId);
            cmd.Parameters.AddWithValue("@ItemId", task.ItemId);
            cmd.Parameters.AddWithValue("@SectionId", task.SectionId);
            cmd.Parameters.AddWithValue("@QuantityToPick", task.QuantityToPick);
            cmd.Parameters.AddWithValue("@Status", task.Status);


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
        public bool DeleteTask(int taskId)
        {
            string query = "DELETE FROM tasks WHERE task_id = @TaskId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand command = new SqlCommand(query, connection);

            command.Parameters.AddWithValue("@TaskId", taskId);

            try
            {
                connection.Open();
                int rowsAffected = command.ExecuteNonQuery();
                return rowsAffected > 0;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return false;
        }
        public bool CompleteAllTasks()
        {
            string query = @"UPDATE tasks
                             SET 
                     status = @Status";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Status", WHMsystem.Models.Task.enTaskStatus.Done);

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
        public List<WHMsystem.Models.Task> GetAllTasks()
        {
            List<WHMsystem.Models.Task> tasks = new List<WHMsystem.Models.Task>();

            string query = "SELECT * FROM tasks";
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
                    tasks.Add(new WHMsystem.Models.Task
                    {
                        TaskId = (int)reader["task_id"],
                        WorkerId = (int)reader["worker_id"],
                        OrderId = (int)reader["order_id"],
                        ItemId = (int)reader["item_id"],
                        SectionId = (int)reader["section_id"],
                        QuantityToPick = (int)reader["quantity_to_pick"],
                        Status = (WHMsystem.Models.Task.enTaskStatus)reader["status"]
                    });
                }
                return tasks;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return null;
        }
        public List<WHMsystem.Models.Task> GetTasksByOrderId(int orderId)
        {
            List<WHMsystem.Models.Task> tasks = new List<WHMsystem.Models.Task>();

            string query = "SELECT * FROM tasks where order_id = @OrderId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@OrderId", orderId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows)
                    return null;

                while (reader.Read())
                {
                    tasks.Add(new WHMsystem.Models.Task
                    {
                        TaskId = (int)reader["task_id"],
                        WorkerId = (int)reader["worker_id"],
                        OrderId = (int)reader["order_id"],
                        ItemId = (int)reader["item_id"],
                        SectionId = (int)reader["section_id"],
                        QuantityToPick = (int)reader["quantity_to_pick"],
                        Status = (WHMsystem.Models.Task.enTaskStatus)reader["status"]
                    });
                }
                return tasks;
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return null;
        }
        public List<WHMsystem.Models.Task> GetTasksByWorkerId(int worker)
        {
            List<WHMsystem.Models.Task> tasks = new List<WHMsystem.Models.Task>();

            string query = "SELECT * FROM tasks where worker_id = @WorkerId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@WorkerId", worker);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows)
                    return null;

                while (reader.Read())
                {
                    tasks.Add(new WHMsystem.Models.Task
                    {
                        TaskId = (int)reader["task_id"],
                        WorkerId = (int)reader["worker_id"],
                        OrderId = (int)reader["order_id"],
                        ItemId = (int)reader["item_id"],
                        SectionId = (int)reader["section_id"],
                        QuantityToPick = (int)reader["quantity_to_pick"],
                        Status = (WHMsystem.Models.Task.enTaskStatus)reader["status"]
                    });
                }
                return tasks;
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