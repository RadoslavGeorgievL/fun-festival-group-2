using Classes;
using Enums;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;

namespace DataAccessLayer
{
    public class DBProduct : IProductManager
    {
        private readonly string _connectionString;

        public DBProduct(DAL dal)
        {
            _connectionString = dal.GetConnectionString();
        }

        public Product CreateProduct(Product product)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Product (ProductID, ProductName, Price, Quantity, ProductCategory, ProductVat) " +
                                         "VALUES (@ProductID, @ProductName, @Price, @Quantity, @ProductCategory, @ProductVat)", conn);

                cmd.Parameters.AddWithValue("@ProductID", product.GetId()); // Use GetId to get the ProductID
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.Parameters.AddWithValue("@ProductCategory", (int)product.Type);
                cmd.Parameters.AddWithValue("@ProductVat", product.ProductVat);

                cmd.ExecuteNonQuery();
            }

            return product;
        }

        public bool UpdateProduct(Product product)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(
                    "UPDATE Product " +
                    "SET ProductName = @ProductName, Price = @Price, Quantity = @Quantity, ProductVat = @ProductVat, ProductCategory = @ProductCategory " +
                    "WHERE ProductID = @ProductID",
                    conn);

                cmd.Parameters.AddWithValue("@ProductID", product.GetId()); // Use GetId to get the ProductID
                cmd.Parameters.AddWithValue("@ProductName", product.ProductName);
                cmd.Parameters.AddWithValue("@Price", product.Price);
                cmd.Parameters.AddWithValue("@Quantity", product.Quantity);
                cmd.Parameters.AddWithValue("@ProductCategory", (int)product.Type);
                cmd.Parameters.AddWithValue("@ProductVat", product.ProductVat);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public bool DeleteProduct(Guid productId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM Product WHERE ProductID = @ProductID", conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                return cmd.ExecuteNonQuery() > 0;
            }
        }

        public Product GetProductById(Guid productId)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Product WHERE ProductID = @ProductID", conn);
                cmd.Parameters.AddWithValue("@ProductID", productId);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int productTypeId = (int)reader["ProductCategory"];
                        ProductType productType = (ProductType)productTypeId;
                        Product product = new Product(productId, reader["ProductName"].ToString(), (decimal)reader["Price"], (int)reader["Quantity"], (int)reader["ProductCategory"], productType, (double)reader["ProductVat"]);
                        return product;
                    }
                }
            }

            return null;
        }

        public List<Product> SearchProduct(ProductType? category, string? query)
        {
            List<Product> foundMatches = new List<Product>();
            string searchQuery;

            if (category == null && query != null)
            {
                searchQuery = "SELECT * FROM Product WHERE ProductName LIKE '%' + @query + '%';";
            }
            else if (category != null && query == null)
            {
                searchQuery = "SELECT * FROM Product WHERE ProductCategory = @category;";
            }
            else if (category != null && query != null)
            {
                searchQuery = "SELECT * FROM Product WHERE ProductName LIKE '%' + @query + '%' AND ProductCategory = @category;";
            }
            else
            {
                throw new ArgumentException("Invalid search parameters.");
            }

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand(searchQuery, conn);

                if (query != null)
                {
                    cmd.Parameters.AddWithValue("@query", query);
                }

                if (category != null)
                {
                    cmd.Parameters.AddWithValue("@category", (int)category);
                }

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Guid uid = reader.GetGuid(reader.GetOrdinal("ProductID"));
                        string name = reader.GetString(reader.GetOrdinal("ProductName"));
                        int productTypeId = (int)reader["ProductCategory"];
                        decimal price = reader.GetDecimal(reader.GetOrdinal("Price"));
                        ProductType productType = (ProductType)productTypeId;
                        int quantity = reader.GetInt32(reader.GetOrdinal("Quantity"));
                        int categoryValue = reader.GetInt32(reader.GetOrdinal("ProductCategory"));
                        double vat = reader.GetDouble(reader.GetOrdinal("ProductVat"));

                        Product product = new Product(uid, name, price, quantity, categoryValue, productType, vat);
                        foundMatches.Add(product);
                    }
                }
            }

            return foundMatches;
        }

        public List<Product> GetAllProducts()
        {
            var products = new List<Product>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Product", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        Guid productId = reader.GetGuid(reader.GetOrdinal("ProductID"));
                        string productName = reader.GetString(reader.GetOrdinal("ProductName"));
                        decimal price = reader.GetDecimal(reader.GetOrdinal("Price"));
                        int quantity = reader.GetInt32(reader.GetOrdinal("Quantity"));
                        int productCategory = reader.GetInt32(reader.GetOrdinal("ProductCategory"));
                        ProductType productType = (ProductType)productCategory;
                        double vat = reader.GetDouble(reader.GetOrdinal("ProductVat"));

                        products.Add(new Product(productId, productName, price, quantity, productCategory, productType, vat));
                    }
                }
            }

            return products;
        }
    }
}