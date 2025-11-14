using Classes;
using System.Data.SqlClient;

namespace DataAnalyzer
{
    public class DBRestaurant
    {
        private readonly string _connectionString = "Server=mssqlstud.fhict.local;Database=dbi521999_i521999;User Id=dbi521999_i521999;Password=i521999;";

        public DBRestaurant()
        {
        }
        public List<byte[]> GetRestaurantImages(Guid restaurantID)
        {
            List<byte[]> images = new List<byte[]>();
            try
            {
                using (SqlConnection connection = new SqlConnection(_connectionString))
                {
                    connection.Open();
                    string query = "SELECT PhotoBinary FROM RestaurantPictures WHERE RestaurantID = @RestaurantID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@RestaurantID", restaurantID);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                images.Add((byte[])reader["PhotoBinary"]);
                            }
                            return images;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                throw new Exception("Error while getting restaurant images: " + e.Message);
            }
        }
    }
}
