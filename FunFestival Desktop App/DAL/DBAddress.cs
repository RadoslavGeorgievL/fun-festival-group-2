using Classes;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class DBAddress : IAddressManager
    {
        private readonly string _connectionString;

        public DBAddress(DAL dal)
        {
            _connectionString = dal.GetConnectionString();
        }

        public Address CreateAddress(Address address)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Addresses (AddressID, StreetName, StreetNumber, PostalCode, City, Country) " +
                                         "VALUES (@AddressID, @StreetName, @StreetNumber, @PostalCode, @City, @Country)", conn);

                address.AddressID = Guid.NewGuid(); // Generate a new ID
                cmd.Parameters.AddWithValue("@AddressID", address.AddressID);
                cmd.Parameters.AddWithValue("@StreetName", address.StreetName);
                cmd.Parameters.AddWithValue("@StreetNumber", address.StreetNumber);
                cmd.Parameters.AddWithValue("@PostalCode", address.PostalCode);
                cmd.Parameters.AddWithValue("@City", address.City);
                cmd.Parameters.AddWithValue("@Country", address.Country);

                cmd.ExecuteNonQuery();
            }

            return address;
        }

        public bool UpdateAddress(Address address)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Addresses SET StreetName = @StreetName, StreetNumber = @StreetNumber, " +
                                         "PostalCode = @PostalCode, City = @City, Country = @Country WHERE AddressID = @AddressID", conn);

                cmd.Parameters.AddWithValue("@AddressID", address.AddressID);
                cmd.Parameters.AddWithValue("@StreetName", address.StreetName);
                cmd.Parameters.AddWithValue("@StreetNumber", address.StreetNumber);
                cmd.Parameters.AddWithValue("@PostalCode", address.PostalCode);
                cmd.Parameters.AddWithValue("@City", address.City);
                cmd.Parameters.AddWithValue("@Country", address.Country);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteAddress(Guid addressId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Addresses WHERE AddressID = @AddressID", conn);
                cmd.Parameters.AddWithValue("@AddressID", addressId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Address GetAddressById(Guid addressId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Addresses WHERE AddressID = @AddressID", conn);
                cmd.Parameters.AddWithValue("@AddressID", addressId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Address
                        {
                            AddressID = (Guid)reader["AddressID"],
                            StreetName = reader["StreetName"].ToString(),
                            StreetNumber = (int)reader["StreetNumber"],
                            PostalCode = (string)reader["PostalCode"],
                            City = reader["City"].ToString(),
                            Country = reader["Country"].ToString()
                        };
                    }
                }
            }

            return null;
        }

        public List<Address> GetAllAddresses()
        {
            var addresses = new List<Address>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Addresses", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        addresses.Add(new Address
                        {
                            AddressID = (Guid)reader["AddressID"],
                            StreetName = reader["StreetName"].ToString(),
                            StreetNumber = (int)reader["StreetNumber"],
                            PostalCode = (string)reader["PostalCode"],
                            City = reader["City"].ToString(),
                            Country = reader["Country"].ToString()
                        });
                    }
                }
            }

            return addresses;
        }
    }
}