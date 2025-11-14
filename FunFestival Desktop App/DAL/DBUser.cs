using Classes;
using Interfaces;
using System.Data;
using System.Data.SqlClient;
using System.Reflection;

namespace DataAccessLayer
{
    public class DBUser : DAL, IUserManager
    {
        private readonly string _connectionString;

        public DBUser()
        {
        }

        public bool UpdateUser(User user)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE [User] SET FirstName = @FirstName, LastName = @LastName, " +
                                         "Email = @Email WHERE UserId = @UserId", conn);

                cmd.Parameters.AddWithValue("@UserId", user.Userid);
                cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
                cmd.Parameters.AddWithValue("@LastName", user.LastName);
                cmd.Parameters.AddWithValue("@Email", user.Email);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteUser(Guid userId)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM [User] WHERE UserId = @UserId", conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public User GetUserById(Guid userId)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM [User] WHERE UserId = @UserId", conn);
                cmd.Parameters.AddWithValue("@UserId", userId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Userid = (Guid)reader["UserId"],
                            FirstName = reader["FirstName"].ToString(),
                            PhoneNumber = reader["PhoneNumber"].ToString(),
                            Gender = reader["Gender"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Email = reader["Email"].ToString(),
                            PasswordHash = reader["PasswordHash"].ToString(),
                            PasswordSalt = reader["PasswordSalt"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        public User GetUserByEmail(string email)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM [User] WHERE Email = @Email", conn);
                cmd.Parameters.AddWithValue("@Email", email);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new User
                        {
                            Userid = (Guid)reader["UserId"],
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Email = reader["Email"].ToString(),
                            Role = reader["Role"].ToString(),
                            PasswordHash = reader["PasswordHash"].ToString(),
                            PasswordSalt = reader["PasswordSalt"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        public List<User> GetAllUsers()
        {
            var users = new List<User>();

            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT UserID, FirstName, LastName, Email, PhoneNumber, DateOfBirth, Gender, Role, PasswordHash, PasswordSalt FROM [User]", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            Userid = (Guid)reader["UserID"],
                            FirstName = reader["FirstName"].ToString(),
                            LastName = reader["LastName"].ToString(),
                            Email = reader["Email"].ToString(),
                            PhoneNumber = reader["PhoneNumber"] != DBNull.Value ? reader["PhoneNumber"].ToString() : null,

                            DateOfBirth = (DateTime)reader["DateOfBirth"],
                            Gender = reader["Gender"] != DBNull.Value ? reader["Gender"].ToString() : null,
                            Role = reader["Role"] != DBNull.Value ? reader["Role"].ToString() : null,
                            PasswordHash = reader["PasswordHash"].ToString(),
                            PasswordSalt = reader["PasswordSalt"].ToString()
                        });
                    }
                }
            }

            return users;
        }

        public List<string> GetAllRoles()
        {
            var roles = new List<string>();
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT Name FROM [Role]", conn);
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(reader["Name"].ToString());
                    }
                }
            }
            return roles;
        }

        public void CreateRole(string roleName)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO [Role] (Name) VALUES (@Name)", conn);
                cmd.Parameters.AddWithValue("@Name", roleName);
                cmd.ExecuteNonQuery();
            }
        }

        public bool UpdateRole(string oldRoleName, string newRoleName)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE [Role] SET Name = @NewName WHERE Name = @OldName", conn);
                cmd.Parameters.AddWithValue("@NewName", newRoleName);
                cmd.Parameters.AddWithValue("@OldName", oldRoleName);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteRole(string roleName)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM [Role] WHERE Name = @Name", conn);
                cmd.Parameters.AddWithValue("@Name", roleName);
                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public User CreateUser(User user, string password)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO [User] (UserID, FirstName, LastName, Email, PhoneNumber, AddressID, DateOfBirth, Gender, Role, PasswordHash, PasswordSalt) " +
                                         "VALUES (@UserId, @FirstName, @LastName, @Email, @PhoneNumber, @AddressID, @DateOfBirth, @Gender, @Role, @PasswordHash, @PasswordSalt)", conn);

                cmd.Parameters.AddWithValue("@UserId", user.Userid);
                cmd.Parameters.AddWithValue("@FirstName", user.FirstName);
                cmd.Parameters.AddWithValue("@LastName", user.LastName);
                cmd.Parameters.AddWithValue("@Email", user.Email);
                cmd.Parameters.AddWithValue("@PhoneNumber", string.IsNullOrEmpty(user.PhoneNumber) ? DBNull.Value : (object)user.PhoneNumber);
                cmd.Parameters.AddWithValue("@AddressID", user.Address?.AddressID ?? Guid.NewGuid());
                cmd.Parameters.AddWithValue("@DateOfBirth", user.DateOfBirth);
                cmd.Parameters.AddWithValue("@Gender", string.IsNullOrEmpty(user.Gender) ? DBNull.Value : (object)user.Gender);
                cmd.Parameters.AddWithValue("@Role", string.IsNullOrEmpty(user.Role) ? DBNull.Value : (object)user.Role);
                cmd.Parameters.AddWithValue("@PasswordHash", user.PasswordHash);
                cmd.Parameters.AddWithValue("@PasswordSalt", user.PasswordSalt);

                cmd.ExecuteNonQuery();
            }

            return user;
        }

        public User UserLogin(string email, string password)
        {
            var user = GetUserByEmail(email);

            if (user != null && PasswordHelper.VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
            {
                return user;
            }

            return null;
        }
    }
}