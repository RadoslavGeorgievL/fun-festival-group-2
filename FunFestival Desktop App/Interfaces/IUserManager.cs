using Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IUserManager
    {
        User CreateUser(User user, string password);

        bool UpdateUser(User user);

        bool DeleteUser(Guid userId);

        User GetUserById(Guid userId);

        List<User> GetAllUsers();

        void CreateRole(string roleName);

        List<string> GetAllRoles();

        bool UpdateRole(string oldRoleName, string newRoleName);

        bool DeleteRole(string roleName);

        User UserLogin(string email, string password);
    }
}