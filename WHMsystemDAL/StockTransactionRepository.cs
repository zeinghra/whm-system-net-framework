using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SqlClient;
using WHMsystem.Models;
using static System.Collections.Specialized.BitVector32;
using System.Runtime.InteropServices;
using System.Threading;

namespace WHMsystemDAL
{
    public class StockTransactionRepository
    {
        public List<StockTransaction> GetAllTransactions()
        {
            List<StockTransaction> list = new List<StockTransaction>();

            SqlConnection conn = ConnectionFactory.GetConnection();
            
            string query = "select * from stock_transactions";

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
                        list.Add(new StockTransaction()
                        {
                            TransactionId = (int)reader["transaction_id"],
                            ItemId = (int)reader["item_id"],
                            SectionId = (int)reader["section_id"],
                            UserId = (int)reader["user_id"],
                            Type = (StockTransaction.enTransactionType)reader["type"],
                            Quantity = (int)reader["quantity"],
                            ReferenceType = (StockTransaction.enReferenceType)reader["reference_type"],
                            ReferenceId = (reader["reference_id"]==DBNull.Value)? null : (int?)reader["reference_id"],
                            TransactionDate = (DateTime)reader["transaction_date"]
                        });
                    }
                }
            }
            catch (Exception ex)
            { }
            finally
            {
                conn.Close();
            }
            return list;
        }
        public StockTransaction GetTransactionById(int transactionId)
        {
            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from stock_transaction where transaction_id = @TransactionId";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TransactionId",transactionId);

            try
            {
                conn.Open();

                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.HasRows) 
                {
                    return new StockTransaction()
                    {
                        TransactionId = (int)reader["transaction_id"],
                        ItemId = (int)reader["item_id"],
                        SectionId = (int)reader["section_id"],
                        UserId = (int)reader["user_id"],
                        Type = (StockTransaction.enTransactionType)reader["type"],
                        Quantity = (int)reader["quantity"],
                        ReferenceType = (StockTransaction.enReferenceType)reader["reference_type"],
                        ReferenceId = (reader["reference_id"] == DBNull.Value) ? null : (int?)reader["reference_id"],
                        TransactionDate = (DateTime)reader["transaction_date"]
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
        public List<StockTransaction> GetTransactionsByItem(int itemId)
        {
            List<StockTransaction> list = new List<StockTransaction>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from stock_transactions where item_id = @ItemId";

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
                        list.Add(new StockTransaction()
                        {
                            TransactionId = (int)reader["transaction_id"],
                            ItemId = (int)reader["item_id"],
                            SectionId = (int)reader["section_id"],
                            UserId = (int)reader["user_id"],
                            Type = (StockTransaction.enTransactionType)reader["type"],
                            Quantity = (int)reader["quantity"],
                            ReferenceType = (StockTransaction.enReferenceType)reader["reference_type"],
                            ReferenceId = (reader["reference_id"] == DBNull.Value) ? null : (int?)reader["reference_id"],
                            TransactionDate = (DateTime)reader["transaction_date"]
                        });
                    }
                }
            }
            catch (Exception ex)
            { }
            finally
            {
                conn.Close();
            }
            return list;
        }
        public List<StockTransaction> GetTransactionsBySection(int sectionId)
        {
            List<StockTransaction> list = new List<StockTransaction>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from stock_transactions where section_id = @SectionId";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@SectionId", sectionId);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows) return null;
                else
                {
                    while (reader.Read())
                    {
                        list.Add(new StockTransaction()
                        {
                            TransactionId = (int)reader["transaction_id"],
                            ItemId = (int)reader["item_id"],
                            SectionId = (int)reader["section_id"],
                            UserId = (int)reader["user_id"],
                            Type = (StockTransaction.enTransactionType)reader["type"],
                            Quantity = (int)reader["quantity"],
                            ReferenceType = (StockTransaction.enReferenceType)reader["reference_type"],
                            ReferenceId = (reader["reference_id"] == DBNull.Value) ? null : (int?)reader["reference_id"],
                            TransactionDate = (DateTime)reader["transaction_date"]
                        });
                    }
                }
            }
            catch (Exception ex)
            { }
            finally
            {
                conn.Close();
            }
            return list;
        }
        public List<StockTransaction> GetTransactionsByItemInSection(int itemId,int sectionId)
        {
            List<StockTransaction> list = new List<StockTransaction>();

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "select * from stock_transactions where item_id = @ItemId and section_id = @SectionId";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ItemId", itemId);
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
                        list.Add(new StockTransaction()
                        {
                            TransactionId = (int)reader["transaction_id"],
                            ItemId = (int)reader["item_id"],
                            SectionId = (int)reader["section_id"],
                            UserId = (int)reader["user_id"],
                            Type = (StockTransaction.enTransactionType)reader["type"],
                            Quantity = (int)reader["quantity"],
                            ReferenceType = (StockTransaction.enReferenceType)reader["reference_type"],
                            ReferenceId = (reader["reference_id"] == DBNull.Value) ? null : (int?)reader["reference_id"],
                            TransactionDate = (DateTime)reader["transaction_date"]
                        });
                    }
                }
            }
            catch (Exception ex)
            { }
            finally
            {
                conn.Close();
            }
            return list;
        }
        
        //By User &By User on Item & by user on section & by user on item in section

        public bool AddNewTransaction(StockTransaction transaction)
        {
            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"INSERT INTO [dbo].[stock_transactions]
           ([item_id]
           ,[section_id]
           ,[user_id]
           ,[type]
           ,[quantity]
           ,[reference_type]
           ,[reference_id]
           ,[transaction_date])
     VALUES
           (@ItemId,@SectionId,@UserId,@Type,@Quantity,@ReferenceType,@ReferenceId,@TransactionDate);
     Select SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@ItemId", transaction.ItemId);
            cmd.Parameters.AddWithValue("@SectionId", transaction.SectionId);
            cmd.Parameters.AddWithValue("@UserId", transaction.UserId);
            cmd.Parameters.AddWithValue("@Type",(int)transaction.Type);
            cmd.Parameters.AddWithValue("@Quantity", transaction.Quantity);
            cmd.Parameters.AddWithValue("@ReferenceType",(int)transaction.ReferenceType);
            if (transaction.ReferenceId == null) cmd.Parameters.AddWithValue("@ReferenceId",DBNull.Value);
            else cmd.Parameters.AddWithValue("@ReferenceId",transaction.ReferenceId);
            cmd.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if(result!=null&&int.TryParse(result.ToString(),out int id))
                {
                    transaction.TransactionId = id;
                    return true;
                }
            }
            catch (Exception ex)
            {

            }
            finally
            { conn.Close(); }

            return false;

        }

        public bool DeleteTransaction(int transactionId)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "delete from stock_transaction where transaction_id = @TransactionId";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@TransactionId",transactionId);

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
        public bool UpdateTransaction(StockTransaction transaction)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"UPDATE [dbo].[stock_transactions]
                           SET [item_id] = @ItemId
                              ,[section_id] = @SectionId
                              ,[user_id] = @UserId
                              ,[type] = @Type
                              ,[quantity] = @Quantity
                              ,[reference_type] = @ReferenceType
                              ,[reference_id] = @ReferenceId
                              ,[transaction_date] =@TransactionDate
                         WHERE transaction_id = TransactionId;";

            SqlCommand cmd = new SqlCommand(query,conn);
            cmd.Parameters.AddWithValue("@ItemId", transaction.ItemId);
            cmd.Parameters.AddWithValue("@SectionId", transaction.SectionId);
            cmd.Parameters.AddWithValue("@UserId", transaction.UserId);
            cmd.Parameters.AddWithValue("@Type", (int)transaction.Type);
            cmd.Parameters.AddWithValue("@Quantity", transaction.Quantity);
            cmd.Parameters.AddWithValue("@ReferenceType", (int)transaction.ReferenceType);
            if (transaction.ReferenceId == null) cmd.Parameters.AddWithValue("@ReferenceId", DBNull.Value);
            else cmd.Parameters.AddWithValue("@ReferenceId", transaction.ReferenceId);
            cmd.Parameters.AddWithValue("@TransactionDate", transaction.TransactionDate);

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }
            catch (Exception ex)
            {

            }
            finally
            { conn.Close(); }

            return rowsAffected > 0;
        }
    }
}
