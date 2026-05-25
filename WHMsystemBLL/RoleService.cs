using System.Collections.Generic;
using WHMsystem.Models;
using WHMsystemDAL;

namespace WHMsystemBLL
{
    public class RoleService
    {
        private readonly RoleRepository _roleRepo;

        public RoleService() { _roleRepo = new RoleRepository(); }

        public List<Role> GetAllRoles()
        {
            return _roleRepo.GetAllRoles();
        }

        // Get a Role by its id
        public Role GetRoleById(int id)
        {
            return _roleRepo.GetRoleById(id);
        }

        // Create a new Role
        public bool AddNewRole(Role user)
        {
            return _roleRepo.AddNewRole(user);
        }

        // Update an existing user
        public bool UpdateRole(Role user)
        {
            return _roleRepo.UpdateRole(user);
        }

        // Delete a user by id
        public bool DeleteRole(int id)
        {
            return _roleRepo.DeleteRole(id);
        }
    }
}
