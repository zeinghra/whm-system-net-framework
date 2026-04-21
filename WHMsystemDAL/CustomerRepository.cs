using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;

namespace WHMsystemDAL
{
    public class CustomerRepository
    {
        public Customer GetCustomerById(int customerId)
        {
            string query = "SELECT * FROM customers WHERE customer_id = @customer_id";
            SqlConnection cnn = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, cnn);
            cmd.Parameters.AddWithValue("@customer_id", customerId);

            try
            {
                cnn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Customer
                    {
                        CustomerId = (int)reader["customer_id"],
                        FirstName = (string)reader["first_name"],
                        LastName = (string)reader["last_name"],
                        Email = reader["email"] == DBNull.Value ? string.Empty : (string)reader["email"],
                        Phone = (string)reader["phone"],
                        Address = reader["address"] == DBNull.Value ? string.Empty : (string)reader["address"]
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

        public bool AddNewCustomer(Customer customer)
        {
            customer.CustomerId = -1;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"INSERT INTO Customers(first_name,last_name,email,phone,address)
                             Values(@FirstName,@LastName,@Email,@Phone,@Address);
                              Select SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
            cmd.Parameters.AddWithValue("@LastName", customer.LastName);
            cmd.Parameters.AddWithValue("@Phone", customer.Phone);
            if (!string.IsNullOrWhiteSpace(customer.Email))
                cmd.Parameters.AddWithValue("@Email", customer.Email);
            else
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);

            if (!string.IsNullOrWhiteSpace(customer.Address))
                cmd.Parameters.AddWithValue("@Address", customer.Address);
            else
                cmd.Parameters.AddWithValue("@Address", DBNull.Value);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    customer.CustomerId = insertedId;
                }
            }

            catch (Exception ex)
            {

            }

            finally
            {
                conn.Close();
            }

            return customer.CustomerId != -1;
        }

        public bool DeleteCustomer(int CustomerId)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Delete from Customers 
                                   WHERE customer_id=@CustomerId";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@CustomerId", CustomerId);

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

        public bool UpdateCustomer(Customer customer)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Update Customer
                             set first_name=@FirstName,
                                 last_name=@LastName,
                                 email=@Email,
                                 phone=@Phone,
                                 address=@Address
                             WHERE customer_id=@CustomerId;";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CustomerId", customer.CustomerId);
            cmd.Parameters.AddWithValue("@FirstName", customer.FirstName);
            cmd.Parameters.AddWithValue("@LastName", customer.LastName);
            cmd.Parameters.AddWithValue("@Phone", customer.Phone);
            if (!string.IsNullOrWhiteSpace(customer.Email))
                cmd.Parameters.AddWithValue("@Email", customer.Email);
            else
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);

            if (!string.IsNullOrWhiteSpace(customer.Address))
                cmd.Parameters.AddWithValue("@Address", customer.Address);
            else
                cmd.Parameters.AddWithValue("@Address", DBNull.Value);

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

        public List<Customer> GetAllCustomers()
        {
            List<Customer> list = new List<Customer>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from Customers";

            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Customer customer = new Customer
                    {
                        CustomerId = (int)reader["customer_id"],
                        FirstName = (string)reader["first_name"],
                        LastName = (string)reader["last_name"],
                        Email = reader["email"] == DBNull.Value ? string.Empty : (string)reader["email"],
                        Phone = (string)reader["phone"],
                        Address = reader["address"] == DBNull.Value ? string.Empty : (string)reader["address"]
                    };
                    list.Add(customer);
                }
            }

            catch (Exception ex)
            {

            }
            finally { conn.Close(); }
            return list;
        }
    }

}

