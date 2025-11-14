using Classes;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class DBRole : IDBRole
    {
        private readonly string _connectionString;

        public DBRole(DAL dal)
        {
            _connectionString = dal.GetConnectionString();
        }

        public void Add(Role role)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("INSERT INTO Role (name) VALUES (@name)", connection);
                command.Parameters.AddWithValue("@name", role.name);
                command.ExecuteNonQuery();
            }
        }

        public void Update(Role role)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("UPDATE Role SET name = @name WHERE id = @id", connection);
                command.Parameters.AddWithValue("@name", role.name);
                command.Parameters.AddWithValue("@id", role.id);
                command.ExecuteNonQuery();
            }
        }

        public void Delete(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("DELETE FROM Role WHERE id = @id", connection);
                command.Parameters.AddWithValue("@id", id);
                command.ExecuteNonQuery();
            }
        }

        public Role GetById(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT id, name FROM Role WHERE id = @id", connection);
                command.Parameters.AddWithValue("@id", id);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Role(reader["name"].ToString())
                        {
                            id = Convert.ToInt32(reader["id"])
                        };
                    }
                }
            }
            return null;
        }

        public List<Role> GetAll()
        {
            var roles = new List<Role>();
            using (var connection = new SqlConnection(_connectionString))
            {
                connection.Open();
                var command = new SqlCommand("SELECT id, name FROM Role", connection);

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new Role(reader["name"].ToString())
                        {
                            id = Convert.ToInt32(reader["id"])
                        });
                    }
                }
            }
            return roles;
        }
    }
}