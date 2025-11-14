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
    public class DBBalance : IDBalance
    {
        private readonly DAL _dal;

        public DBBalance(DAL dal)
        {
            _dal = dal;
        }

        public Balance GetBalanceById(Guid balanceId)
        {
            string query = "SELECT BalanceId,Name, UserId, Amount, LastUpdated FROM Balances WHERE BalanceId = @BalanceId";
            using (var connection = new SqlConnection(_dal.GetConnectionString()))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@BalanceId", balanceId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new Balance
                            {
                                BalanceId = reader.GetGuid(0),
                                Name = reader.GetString(1),
                                UserId = reader.GetGuid(2),
                                Amount = reader.GetDecimal(3),
                                LastUpdated = reader.GetDateTime(4)
                            };
                        }
                        return null;
                    }
                }
            }
        }

        public List<Balance> GetBalancesByUser(Guid userId)
        {
            string query = "SELECT BalanceId, UserId, Name, Amount, LastUpdated FROM Balances WHERE UserId = @UserId";
            var balances = new List<Balance>();

            using (var connection = new SqlConnection(_dal.GetConnectionString()))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            balances.Add(new Balance
                            {
                                BalanceId = reader.GetGuid(0),
                                UserId = reader.GetGuid(1),
                                Name = reader.GetString(2),
                                Amount = reader.GetDecimal(3),
                                LastUpdated = reader.GetDateTime(4)
                            });
                        }
                    }
                }
            }

            return balances;
        }

        public bool UpdateBalanceName(Guid balanceId, string name)
        {
            string query = "UPDATE Balances SET Name = @Name WHERE BalanceId = @BalanceId";

            using (var connection = new SqlConnection(_dal.GetConnectionString()))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Name", name);
                    cmd.Parameters.AddWithValue("@BalanceId", balanceId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool CreateBalance(Balance balance)
        {
            string query = "INSERT INTO Balances (BalanceId, UserId, Name, Amount, LastUpdated) VALUES (@BalanceId, @UserId, @Name, @Amount, @LastUpdated)";
            using (var connection = new SqlConnection(_dal.GetConnectionString()))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@BalanceId", balance.BalanceId);
                    cmd.Parameters.AddWithValue("@UserId", balance.UserId);
                    cmd.Parameters.AddWithValue("@Name", balance.Name);
                    cmd.Parameters.AddWithValue("@Amount", balance.Amount);
                    cmd.Parameters.AddWithValue("@LastUpdated", balance.LastUpdated);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public List<Balance> GetBalancesByUserId(Guid userId)
        {
            string query = "SELECT BalanceId, UserId, Name, Amount, LastUpdated FROM Balances WHERE UserId = @UserId";
            var balances = new List<Balance>();

            using (var connection = new SqlConnection(_dal.GetConnectionString()))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@UserId", userId);

                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            balances.Add(new Balance
                            {
                                BalanceId = reader.GetGuid(0),
                                UserId = reader.GetGuid(1),
                                Name = reader.GetString(2),
                                Amount = reader.GetDecimal(3),
                                LastUpdated = reader.GetDateTime(4)
                            });
                        }
                    }
                }
            }

            return balances;
        }

        public bool UpdateBalance(Balance balance)
        {
            string query = "UPDATE Balances SET Amount = @Amount, LastUpdated = @LastUpdated WHERE BalanceId = @BalanceId";
            using (var connection = new SqlConnection(_dal.GetConnectionString()))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Amount", balance.Amount);
                    cmd.Parameters.AddWithValue("@LastUpdated", balance.LastUpdated);
                    cmd.Parameters.AddWithValue("@BalanceId", balance.BalanceId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool UpdateBalanceAmount(Guid balanceId, decimal amount)
        {
            string query = @"
            UPDATE Balances
            SET Amount = Amount + @Amount, LastUpdated = @LastUpdated
            WHERE BalanceId = @BalanceId";

            using (var connection = new SqlConnection(_dal.GetConnectionString()))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@Amount", amount);
                    cmd.Parameters.AddWithValue("@LastUpdated", DateTime.Now);
                    cmd.Parameters.AddWithValue("@BalanceId", balanceId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }

        public bool DeleteBalance(Guid balanceId)
        {
            string query = "DELETE FROM Balances WHERE BalanceId = @BalanceId";
            using (var connection = new SqlConnection(_dal.GetConnectionString()))
            {
                connection.Open();
                using (var cmd = new SqlCommand(query, connection))
                {
                    cmd.Parameters.AddWithValue("@BalanceId", balanceId);
                    return cmd.ExecuteNonQuery() > 0;
                }
            }
        }
    }
}