using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class UserService
    {
        private readonly UserRepository _usersRepo = new UserRepository();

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
