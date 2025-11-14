using Classes;
using DataAccessLayer;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FunFestival_Desktop_App
{
    public class UserManager : IUserManager
    {
        private readonly IUserManager _dbUser;

        public UserManager(IUserManager dbUser)
        {
            _dbUser = dbUser;
        }

        public void CreateUser(User user, string password)
        {
            // Hash the password
            var (hashedPassword, salt) = PasswordHelper.HashPassword(password);

            user.SetPassword(password, (hashedPassword, salt));

            _dbUser.CreateUser(user, password);
        }

        public bool DeleteUser(Guid userId)
        {
            return _dbUser.DeleteUser(userId);
        }

        public List<User> GetAllUsers()
        {
            return _dbUser.GetAllUsers();
        }

        public User GetUserById(Guid userId)
        {
            return _dbUser.GetUserById(userId);
        }

        public bool UpdateUser(User user)
        {
            if (!string.IsNullOrEmpty(user.password))
            {
                var (hashedPassword, salt) = PasswordHelper.HashPassword(user.password);
                user.PasswordHash = hashedPassword;
                user.PasswordSalt = salt;
            }

            // Delegate to DB Layer
            return _dbUser.UpdateUser(user);
        }

        public bool VerifyUserPassword(User user, string password)
        {
            // Verify the password using the hash and salt stored in the user
            return PasswordHelper.VerifyPassword(password, user.PasswordHash, user.PasswordSalt);
        }

        User IUserManager.CreateUser(User user, string password)
        {
            throw new NotImplementedException();
        }

        public User UserLogin(string email, string password) => _dbUser.UserLogin(email, password);

        public List<string> GetAllRoles() => _dbUser.GetAllRoles();

        public void CreateRole(string roleName) => _dbUser.CreateRole(roleName);

        public bool UpdateRole(string oldRoleName, string newRoleName) => _dbUser.UpdateRole(oldRoleName, newRoleName);

        public bool DeleteRole(string roleName) => _dbUser.DeleteRole(roleName);
    }
}