using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class UserService
    {
        private readonly UserRepository _usersRepo = new UserRepository();

        public bool Login(string username, string password)
        {
            User user = _usersRepo.GetUserByUsername(username);

            if (user == null) return false; // user doesn't exist

            if (!VerifyPasswordHash(password, user.Password))
                return false;

            UserSession.UserId = user.UserId;
            UserSession.Username = user.Username;
            UserSession.Role = _usersRepo.GetRoleNameById(user.RoleId);

            return true;
        }

        public void Logout()
        {
            UserSession.Clear();
        }

        private bool VerifyPasswordHash(string password, string storedHash)
        {
            return (password == storedHash);
        }

        public List<User> GetAllUsers()
        {
            return _usersRepo.GetAllUsers();
        }

        // Get a User by its id
        public User GetUserById(int id)
        {
            return _usersRepo.GetUserById(id);
        }

        // Create a new User
        public bool AddNewUser(User user)
        {
            return _usersRepo.AddNewUser(user);
        }

        // Update an existing user
        public bool UpdateUser(User user)
        {
            return _usersRepo.UpdateUser(user);
        }

        // Delete a user by id
        public bool DeleteUser(int id)
        {
            return _usersRepo.DeleteUser(id);
        }
    }
}
