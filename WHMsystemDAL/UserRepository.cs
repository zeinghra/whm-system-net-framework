using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
namespace WHMsystemDAL
{
    public class UserRepository
    {
        public List<User> GetAllUsers()
        {
            List<User> users = new List<User>();
            string query = "SELECT * FROM users";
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
                    users.Add(new User()
                    {
                        UserId = (int)reader["user_id"],
                        Username = (string)reader["username"],
                        Password = (string)reader["password"],
                        FirstName = (string)reader["first_name"],
                        LastName = (string)reader["last_name"],
                        Email = (string)reader["email"],
                        IsActive = (bool)reader["is_active"],
                        CreatedAt = (DateTime)reader["created_at"],
                        RoleId = (int)reader["role_id"],

                    });
                }
                reader.Close();
            }
            catch { }
            finally
            {
                connection.Close();
            }
            return users;
        }
        public User GetUserById(int id)
        {
            string query = "SELECT * FROM users WHERE user_id = @UserId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@UserId", id);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new User()
                    {
                        UserId = id,
                        Username = (string)reader["username"],
                        Password = (string)reader["password"],
                        FirstName = (string)reader["first_name"],
                        LastName = (string)reader["last_name"],
                        Email = (string)reader["email"],
                        IsActive = (bool)reader["is_active"],
                        CreatedAt = (DateTime)reader["created_at"],
                        RoleId = (int)reader["role_id"],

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
        public User GetUserByUsername(string username)
        {
            string query = "SELECT * FROM users WHERE username = @Username";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Username", username);

            try
            {
                connection.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    return new User()
                    {
                        UserId = (int)reader["user_id"],
                        Username = username,
                        Password = (string)reader["password"],
                        FirstName = (string)reader["first_name"],
                        LastName = (string)reader["last_name"],
                        Email = (string)reader["email"],
                        IsActive = (bool)reader["is_active"],
                        CreatedAt = (DateTime)reader["created_at"],
                        RoleId = (int)reader["role_id"],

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
        public bool UpdateUser(User user)
        {
            string query = @"UPDATE users
   SET username = @Username
      ,password = @Password
      ,first_name = @FirstName
      ,last_name = @LastName
      ,email = @Email
      ,is_active = @IsActive
      ,role_id = @RoleId
 WHERE user_id = @UserId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
            cmd.Parameters.AddWithValue("@LastName", user.LastName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
            cmd.Parameters.AddWithValue("@RoleId", user.RoleId);

            cmd.Parameters.AddWithValue("@UserId", user.UserId);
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
        public bool DeleteUser(int id)
        {
            string query = "DELETE FROM users WHERE user_id = @UserId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@UserId", id);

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
        public bool AddNewUser(User user)
        {
            string query = @"INSERT INTO users
           (username
           ,password
           ,first_name
           ,last_name
           ,email
           ,is_active
           ,created_at
           ,role_id)
     VALUES
           ( @Username
           , @Password
           , @FirstName
           , @LastName
           , @Email
           , @IsActive
           , @CreatedAt
           , @RoleId);SELECT SCOPE_IDENTITY()";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@Username", user.Username);
            cmd.Parameters.AddWithValue("@Password", user.Password);
            cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
            cmd.Parameters.AddWithValue("@LastName", user.LastName);
            cmd.Parameters.AddWithValue("@Email", user.Email);
            cmd.Parameters.AddWithValue("@IsActive", user.IsActive);
            // set the User created at time
            user.CreatedAt = DateTime.Now;
            cmd.Parameters.AddWithValue("@CreatedAt", user.CreatedAt);
            cmd.Parameters.AddWithValue("@RoleId", user.RoleId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null && int.TryParse(result.ToString(), out int insertedId))
                {
                    user.UserId = insertedId;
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

        public string GetRoleNameById(int roleId)
        {
            string query = "SELECT role_name FROM roles WHERE role_id = @roleId";
            SqlConnection connection = ConnectionFactory.GetConnection();
            SqlCommand cmd = new SqlCommand(query, connection);

            cmd.Parameters.AddWithValue("@roleId", roleId);

            try
            {
                connection.Open();
                object result = cmd.ExecuteScalar();
                if (result != null)
                {
                    return result.ToString();
                }

            }
            catch { }
            finally
            {
                connection.Close();
            }
            return null;
        }

        public List<UserViewModel> GetAllUsersWithRoleName()
        {
            List<UserViewModel> users = new List<UserViewModel>();
            SqlConnection conn = ConnectionFactory.GetConnection();
            string query = @"select users.*,roles.role_name
                            from users inner join roles on
                            users.role_id=roles.role_id
                            where users.is_active=1;";
            SqlCommand cmd = new SqlCommand(query, conn);

            try
            {
                conn.Open();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    users.Add(new UserViewModel
                    {

                        UserId = (int)reader["user_id"],
                        Username = (string)reader["username"],
                        FirstName = (string)reader["first_name"],
                        LastName = (string)reader["last_name"],
                        Email = (string)reader["email"],
                        CreatedAt = (DateTime)reader["created_at"],
                        RoleName = (string)reader["role_name"]
                    }
                    );
                }
                reader.Close();
            }
            catch { }
            finally { conn.Close(); }
            return users;
        }
    }
}
