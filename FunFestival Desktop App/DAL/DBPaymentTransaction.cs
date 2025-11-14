using System.Data.Common;
using System.Data.SqlClient;
using System.Net;
using System.Reflection;
using System.Transactions;
using Classes;
using Interfaces;

namespace DataAccessLayer
{
    public class DBPaymentTransaction : DAL
    {
        private readonly string _connectionString;

        public DBPaymentTransaction(DAL dal)
        {
            _connectionString = dal.GetConnectionString();
        }

        public void LogTransaction(Guid id, string name, Guid productId, Guid? cashierId, int amount, Guid? standId, DateTime dateTime, Guid balanceId)
        {
            using (SqlConnection connection = new SqlConnection(_connectionString))
            {
                string query = @"
                    INSERT INTO PaymentTransactions (id, name, productId, cashierId, amount, standId, dateTime, balanceId)
                    VALUES (@id, @name, @productId, @cashierId, @amount, @standId, @dateTime, @balanceId)";

                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@id", id);
                command.Parameters.AddWithValue("@name", name);
                command.Parameters.AddWithValue("@productId", productId);
                command.Parameters.AddWithValue("@cashierId", cashierId.HasValue ? (object)cashierId.Value : DBNull.Value);
                command.Parameters.AddWithValue("@amount", amount);
                command.Parameters.AddWithValue("@standId", standId.HasValue ? (object)standId.Value : DBNull.Value);
                command.Parameters.AddWithValue("@dateTime", dateTime);
                command.Parameters.AddWithValue("@balanceId", balanceId);

                connection.Open();
                command.ExecuteNonQuery();
            }
        }
    }
}