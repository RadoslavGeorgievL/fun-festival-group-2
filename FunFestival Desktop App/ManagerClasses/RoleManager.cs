using Classes;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagerClasses
{
    public class RoleManager
    {
        private readonly IDBRole _roleDal;

        public RoleManager(IDBRole roleDal)
        {
            _roleDal = roleDal;
        }

        public void CreateRole(string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Role name cannot be empty.");
            }

            Role role = new Role(name);
            _roleDal.Add(role);
        }

        public void EditRole(int id, string name)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Role name cannot be empty.");
            }

            Role role = _roleDal.GetById(id);
            if (role == null)
            {
                throw new KeyNotFoundException("Role not found.");
            }

            role.name = name;
            _roleDal.Update(role);
        }

        public void RemoveRole(int id)
        {
            Role role = _roleDal.GetById(id);
            if (role == null)
            {
                throw new KeyNotFoundException("Role not found.");
            }

            _roleDal.Delete(id);
        }

        public Role GetRole(int id)
        {
            Role role = _roleDal.GetById(id);
            if (role == null)
            {
                throw new KeyNotFoundException("Role not found.");
            }

            return role;
        }

        public List<Role> GetAllRoles()
        {
            return _roleDal.GetAll();
        }
    }
}