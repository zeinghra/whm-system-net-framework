using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;
namespace WHMsystemDAL
{
    public class RoleRepository
    {
        public List<Role> GetAllRoles()
        {
            string query = "SELECT * FROM roles";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            List<Role> roles = new List<Role>();

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();

                if (!reader.HasRows)
                    return null;

                while (reader.Read())
                {
                    roles.Add(new Role()
                    {
                        RoleId = (int)reader["role_id"],
                        Name = (string)reader["role_name"],
                        //Permissions = (int)reader["permissions"]
                    });
                }
                reader.Close();
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return roles;
        }
        public Role GetRoleById(int RoleId)
        {
            string query = "SELECT * FROM roles where role_id = @RoleId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@RoleId", RoleId);


            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new Role()
                    {
                        RoleId = RoleId,
                        Name = (string)reader["role_name"],
                        //Permissions = (int)reader["permissions"]
                    };
                }
                reader.Close();
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return null;
        }
        public bool UpdateRole(Role role)
        {
            string query = "UDPATE roles set role_name = @Name WHERE role_id = @RoleId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@RoleId", role.RoleId);
            cmd.Parameters.AddWithValue("@Name", role.Name);
            //cmd.Parameters.AddWithValue("@Permissions", role.Permissions);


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
        public bool DeleteRole(int id)
        {
            string query = "DELETE FROM roles  WHERE role_id = @RoleId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@RoleId", id);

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
        public bool AddNewRole(Role role)
        {
            // string query = "INSERT INTO roles (name, permissions) VALUES ( @Name, @Permissions ); SELECT SCOPE_IDENTITY()";
            string query = "INSERT INTO roles (role_name) VALUES ( @Name); SELECT SCOPE_IDENTITY()";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Name", role.Name);
            //cmd.Parameters.AddWithValue("@Permissions", role.Permissions);


            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    role.RoleId = insertedId;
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

    }
}
