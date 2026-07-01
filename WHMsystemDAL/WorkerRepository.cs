using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;

namespace WHMsystemDAL
{
    public class WorkerRepository
    {
        public Worker GetWorkerById(int workerId)
        {
            string query = "SELECT * FROM workers WHERE worker_id = @worker_id";
            SqlConnection cnn = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, cnn);
            cmd.Parameters.AddWithValue("@worker_id", workerId);

            try
            {
                cnn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Worker
                    {
                        WorkerId = workerId,
                        FirstName = (string)reader["first_name"],
                        LastName = (string)reader["last_name"],
                        Email = reader["email"] == DBNull.Value ? null : (string)reader["email"],
                        Phone = (string)reader["phone"],
                        Address = reader["address"] == DBNull.Value ? null : (string)reader["address"],
                        IsAvailable = (bool)reader["is_available"],
                        LastAssignedTask = reader["last_assigned_task"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["last_assigned_task"],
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

        public bool AddNewWorker(Worker worker)
        {
            worker.WorkerId = -1;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"INSERT INTO workers(first_name,last_name,email,phone,address,is_available, last_assigned_task)
                             Values(@FirstName,@LastName,@Email,@Phone,@Address,@IsAvailable, @LastAssignedTask);
                              Select SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FirstName", worker.FirstName);
            cmd.Parameters.AddWithValue("@LastName", worker.LastName);
            cmd.Parameters.AddWithValue("@Phone", worker.Phone);
            if (!string.IsNullOrWhiteSpace(worker.Email))
                cmd.Parameters.AddWithValue("@Email", worker.Email);
            else
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);

            if (!string.IsNullOrWhiteSpace(worker.Address))
                cmd.Parameters.AddWithValue("@Address", worker.Address);
            else
                cmd.Parameters.AddWithValue("@Address", DBNull.Value);

            cmd.Parameters.AddWithValue("@IsAvailable", worker.IsAvailable);

            if (worker.LastAssignedTask != null)
                cmd.Parameters.AddWithValue("@LastAssignedTask", worker.LastAssignedTask);
            else
                cmd.Parameters.AddWithValue("@LastAssignedTask", DBNull.Value);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    worker.WorkerId = insertedId;
                }
            }

            catch (Exception ex)
            {

            }

            finally
            {
                conn.Close();
            }

            return worker.WorkerId != -1;
        }

        public bool DeleteWorker(int WorkerId)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Delete from workers 
                                   WHERE worker_id=@WorkerId";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@WorkerId", WorkerId);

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

        public bool UpdateWorker(Worker worker)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Update workers
                             set first_name=@FirstName,
                                 last_name=@LastName,
                                 email=@Email,
                                 phone=@Phone,
                                 address=@Address
                                 is_available=@IsAvailable
                                 last_assigned_task=@LastAssignedTask
                             WHERE worker_id=@WorkerId;";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@WorkerId", worker.WorkerId);
            cmd.Parameters.AddWithValue("@FirstName", worker.FirstName);
            cmd.Parameters.AddWithValue("@LastName", worker.LastName);
            cmd.Parameters.AddWithValue("@Phone", worker.Phone);
            if (!string.IsNullOrWhiteSpace(worker.Email))
                cmd.Parameters.AddWithValue("@Email", worker.Email);
            else
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);

            if (!string.IsNullOrWhiteSpace(worker.Address))
                cmd.Parameters.AddWithValue("@Address", worker.Address);
            else
                cmd.Parameters.AddWithValue("@Address", DBNull.Value);

            cmd.Parameters.AddWithValue("@IsAvailable", worker.IsAvailable);

            if (worker.LastAssignedTask != null)
                cmd.Parameters.AddWithValue("@LastAssignedTask", worker.LastAssignedTask);
            else
                cmd.Parameters.AddWithValue("@LastAssignedTask", DBNull.Value);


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

        public List<Worker> GetAllWorkers()
        {
            List<Worker> list = new List<Worker>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from workers";

            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Worker worker = new Worker
                    {
                        WorkerId = (int)reader["worker_id"],
                        FirstName = (string)reader["first_name"],
                        LastName = (string)reader["last_name"],
                        Email = reader["email"] == DBNull.Value ? null : (string)reader["email"],
                        Phone = (string)reader["phone"],
                        Address = reader["address"] == DBNull.Value ? null : (string)reader["address"],
                        IsAvailable = (bool)reader["is_available"],
                        LastAssignedTask = reader["last_assigned_task"] == DBNull.Value ? null : (DateTime?)reader["last_assigned_task"],
                    };
                    list.Add(worker);
                }
            }

            catch (Exception ex)
            {

            }
            finally { conn.Close(); }
            return list;
        }
        public List<Worker> GetAllAvailableWorkers()
        {
            List<Worker> list = new List<Worker>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from workers where is_available = 1";

            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Worker worker = new Worker
                    {
                        WorkerId = (int)reader["worker_id"],
                        FirstName = (string)reader["first_name"],
                        LastName = (string)reader["last_name"],
                        Email = reader["email"] == DBNull.Value ? null : (string)reader["email"],
                        Phone = (string)reader["phone"],
                        Address = reader["address"] == DBNull.Value ? null : (string)reader["address"],
                        IsAvailable = (bool)reader["is_available"],
                        LastAssignedTask = reader["last_assigned_task"] == DBNull.Value ? (DateTime?)null : (DateTime)reader["last_assigned_task"],
                    };
                    list.Add(worker);
                }
            }

            catch (Exception ex)
            {

            }
            finally { conn.Close(); }
            return list;
        }
        public bool UpdateWorkerLastAssignedDate(int workerId, DateTime lastAssignedTaskDate)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Update workers
                             set last_assigned_task=@LastAssignedTask
                             WHERE worker_id=@WorkerId;";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@LastAssignedTask", lastAssignedTaskDate);
            cmd.Parameters.AddWithValue("@WorkerId", workerId);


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
    }
}
