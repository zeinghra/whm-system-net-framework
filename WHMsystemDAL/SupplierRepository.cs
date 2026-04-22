using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;



namespace WHMsystemDAL
{
    public class SupplierRepository
    {
        public Supplier GetSupplierById(int SupplierId)
        {
            string query = "SELECT * FROM Suppliers WHERE Supplier_id = @Supplier_id";
            SqlConnection cnn = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, cnn);
            cmd.Parameters.AddWithValue("@Supplier_id", SupplierId);

            try
            {
                cnn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Supplier
                    {
                        SupplierId = (int)reader["Supplier_id"],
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

        public bool AddNewSupplier(Supplier Supplier)
        {
            Supplier.SupplierId = -1;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"INSERT INTO Suppliers(first_name,last_name,email,phone,address)
                             Values(@FirstName,@LastName,@Email,@Phone,@Address);
                              Select SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@FirstName", Supplier.FirstName);
            cmd.Parameters.AddWithValue("@LastName", Supplier.LastName);
            cmd.Parameters.AddWithValue("@Phone", Supplier.Phone);
            if (!string.IsNullOrWhiteSpace(Supplier.Email))
                cmd.Parameters.AddWithValue("@Email", Supplier.Email);
            else
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);

            if (!string.IsNullOrWhiteSpace(Supplier.Address))
                cmd.Parameters.AddWithValue("@Address", Supplier.Address);
            else
                cmd.Parameters.AddWithValue("@Address", DBNull.Value);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    Supplier.SupplierId = insertedId;
                }
            }

            catch (Exception ex)
            {

            }

            finally
            {
                conn.Close();
            }

            return Supplier.SupplierId != -1;
        }

        public bool DeleteSupplier(int SupplierId)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Delete from Suppliers 
                                   WHERE Supplier_id=@SupplierId";

            SqlCommand cmd = new SqlCommand(query, conn);

            cmd.Parameters.AddWithValue("@SupplierId", SupplierId);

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

        public bool UpdateSupplier(Supplier Supplier)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Update Supplier
                             set first_name=@FirstName,
                                 last_name=@LastName,
                                 email=@Email,
                                 phone=@Phone,
                                 address=@Address
                             WHERE Supplier_id=@SupplierId;";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@SupplierId", Supplier.SupplierId);
            cmd.Parameters.AddWithValue("@FirstName", Supplier.FirstName);
            cmd.Parameters.AddWithValue("@LastName", Supplier.LastName);
            cmd.Parameters.AddWithValue("@Phone", Supplier.Phone);
            if (!string.IsNullOrWhiteSpace(Supplier.Email))
                cmd.Parameters.AddWithValue("@Email", Supplier.Email);
            else
                cmd.Parameters.AddWithValue("@Email", DBNull.Value);

            if (!string.IsNullOrWhiteSpace(Supplier.Address))
                cmd.Parameters.AddWithValue("@Address", Supplier.Address);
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

        public List<Supplier> GetAllSuppliers()
        {
            List<Supplier> list = new List<Supplier>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from Suppliers";

            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    Supplier Supplier = new Supplier
                    {
                        SupplierId = (int)reader["Supplier_id"],
                        FirstName = (string)reader["first_name"],
                        LastName = (string)reader["last_name"],
                        Email = reader["email"] == DBNull.Value ? string.Empty : (string)reader["email"],
                        Phone = (string)reader["phone"],
                        Address = reader["address"] == DBNull.Value ? string.Empty : (string)reader["address"]
                    };
                    list.Add(Supplier);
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
