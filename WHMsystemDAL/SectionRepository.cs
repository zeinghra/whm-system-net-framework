using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;

namespace WHMsystemDAL
{
    public class SectionRepository
    {
        // get single section
        public Section GetSectionById(int SectionId)
        {
            string query = "SELECT * FROM sections WHERE section_id = @SectionId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);
            cmd.Parameters.AddWithValue("@SectionId", SectionId);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Section()
                    {
                        SectionId = (int)reader["section_id"],
                        Name = (string)reader["name"],
                        Location = (string)reader["location"],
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
        // get all sections
        public List<Section> GetAllSections()
        {
            string query = "SELECT * FROM sections";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            List<Section> sections = new List<Section>();

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    sections.Add(new Section()
                    {
                        SectionId = (int)reader["section_id"],
                        Name = (string)reader["name"],
                        Location = (string)reader["location"],
                    });
                }
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return sections;
        }
        // update section
        public bool UpdateSection(Section section)
        {
            // Build update query matching column names used elsewhere
            string query = "UPDATE sections SET name = @Name, location = @Location WHERE section_id = @SectionId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Name", section.Name);
            cmd.Parameters.AddWithValue("@Location", section.Location);
            cmd.Parameters.AddWithValue("@SectionId", section.SectionId);

            try
            {
                connection.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return false;
        }
        // add new section
        public bool AddNewSection(Section section)
        {
            
            string query = "INSERT INTO sections (name, location) VALUES (@Name, @Location); SELECT SCOPE_IDENTITY();";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Name", section.Name);
            cmd.Parameters.AddWithValue("@Location", section.Location);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    section.SectionId = insertedId;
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
        // delete section
        public bool DeleteSection(int sectionId)
        {
            string query = "DELETE FROM sections WHERE section_id = @SectionId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@SectionId", sectionId);

            try
            {
                connection.Open();
                int rows = cmd.ExecuteNonQuery();
                return rows > 0;
            }
            catch { }
            finally
            {
                connection.Close();
            }

            return false;
        }
    }
}
