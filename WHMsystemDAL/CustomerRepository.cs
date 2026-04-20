using System;
using System.Data.SqlClient;
using WHMsystemModels;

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
    }
}
