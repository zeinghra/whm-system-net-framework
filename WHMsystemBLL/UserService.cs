using System;
using System.Collections.Generic;
using System.Linq;
using WHMsystem.Models;
using WHMsystem.Models.ViewModels;
using WHMsystemDAL;


namespace WHMsystemBLL
{
    public class UserService
    {
        private readonly UserRepository _usersRepo;
        private readonly ActivityLogService _activityLogService;

        public UserService(ActivityLogService activityLogService)
        {
            _usersRepo = new UserRepository();
            _activityLogService = activityLogService;
        }

        private bool _GenerateLogInLog(int userId, string UserName)
        {
            ActivityLog log = new ActivityLog()
            {
                UserId = userId,
                Action = ActivityLog.enActivityAction.Login,
                TimeStamp = DateTime.Now,
                Details = $"{UserName} Logged In"
            };
            return _activityLogService.AddNewLog(log);
        }
        private bool _GenerateLogOutLog(int userId, string UserName)
        {
            ActivityLog log = new ActivityLog()
            {
                UserId = userId,
                Action = ActivityLog.enActivityAction.Logout,
                TimeStamp = DateTime.Now,
                Details = $"{UserName} Logged Out"
            };
            return _activityLogService.AddNewLog(log);
        }

        public bool Login(string username, string password)
        {

            User user = _usersRepo.GetUserByUsername(username);

            if (user == null) return false; // user doesn't exist

            if (!VerifyPasswordHash(password, user.Password))
                return false;

            UserSession.UserId = user.UserId;
            UserSession.Username = user.Username;
            UserSession.Role = _usersRepo.GetRoleNameById(user.RoleId);

            if (!_GenerateLogInLog(UserSession.UserId, UserSession.Username)) return false;

            return true;
        }

        public void Logout()
        {
            _GenerateLogOutLog(UserSession.UserId, UserSession.Username);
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
        public List<UserViewModel> GetAllUsersWithRoleName()
        {
            return _usersRepo.GetAllUsersWithRoleName();
        }
        public List<UserViewModel> GetAllUsersWithRoleNamee()
        {
            List<User> users = _usersRepo.GetAllUsers().Where(i => i.IsActive == true).ToList();
            List<Role> roles = AppServices.RoleService.GetAllRoles();

            return users.Select(u =>
            {
                var role = roles.FirstOrDefault(r => r.RoleId == u.RoleId);

                return new UserViewModel
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    FirstName = u.FirstName,
                    RoleName = role.Name,
                    LastName = u.LastName,
                    Email = u.Email,
                    CreatedAt = u.CreatedAt
                };
            }).ToList();
        }
    }
}
