using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;

namespace WHMsystemDAL
{
    public class CategoryRepository
    {
        public Category GetCategoryById(int categoryId)
        {
            string query = "SELECT * FROM categories WHERE category_id = @CategoryId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@CategoryId", categoryId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (reader.Read())
                {
                    return new Category
                    {
                        CategoryId = categoryId,
                        CategoryName = (string)reader["category_name"]
                    };
                }
            }

            catch
            {
            }

            finally
            {
                connection.Close();
            }
            return null;
        }

        public List<Category> GetAllCategories()
        {
            string query = "SELECT * FROM categories";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            List<Category> Categories = new List<Category>();

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    Categories.Add(new Category()
                    {
                        CategoryId = (int)reader["category_id"],
                        CategoryName = (string)reader["category_name"],
                    });
                }
                reader.Close();
            }

            catch
            {
            }

            finally
            {
                connection.Close();
            }

            return Categories;
        }

        public bool AddNewCategory(Category category)
        {
            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Insert Into categories (category_name)
                             Values(@CategoryName);
                             Select SCOPE_IDENTITY();";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);

            try
            {
                conn.Open();
                object result = cmd.ExecuteScalar();

                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    category.CategoryId = insertedId;
                    return true;
                }
            }

            catch
            {
            }

            finally
            {
                conn.Close();
            }

            return false;
        }

        public bool UpdateCategory(Category category)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = @"Update categories
                             Set category_name = @CategoryName
                             Where category_id = @CategoryId;";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@CategoryId", category.CategoryId);
            cmd.Parameters.AddWithValue("@CategoryName", category.CategoryName);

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

        public bool DeleteCategory(int categoryId)
        {
            int rowsAffected = 0;

            SqlConnection conn = ConnectionFactory.GetConnection();

            string query = "Delete from categories where category_id=@categoryId";

            SqlCommand cmd = new SqlCommand(query, conn);
            cmd.Parameters.AddWithValue("@categoryId",categoryId);

            try
            {
                conn.Open();
                rowsAffected = cmd.ExecuteNonQuery();
            }

            catch
            { }

            finally
            {
                conn.Close();
            }
            return rowsAffected > 0;
        }
    }
}
