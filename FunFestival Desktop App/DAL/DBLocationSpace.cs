using Classes.location;
using Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace DataAccessLayer
{
    public class DBLocationSpace : DAL, IDBLocationSpace
    {
        public LocationSpace GetLocationByID(Guid id)
        {
            SqlConnection conn = new SqlConnection(GetConnectionString());
            conn.Open();
            try
            {
                string query = "SELECT * FROM [LocationSpace] WHERE LocID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", id);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    LocationSpace locationSpace = new LocationSpace(
                        (Guid)reader["LocID"],
                        Convert.ToDouble(reader["Rent"]),
                        Convert.ToString(reader["LocationAddress"])
                    );
                    return locationSpace;
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new ArgumentException("An error has occured while trying to store your data!");
            }
            finally { conn.Close(); }
        }

        public LocationSpace CreateLocationSpace(LocationSpace locationSpace, Stand stand, string locationAddress)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "INSERT INTO [LocationSpace] (LocID, Rent) " +
                    "VALUES (@locid, @rent);" +
                    "INSERT INTO [Stand] (StandName, StandCategory, Deposit, LocationID)" +
                    "VALUES (@standname, @standcategory, @deposit, @LocationID)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@locid", locationSpace.GetId);
                        cmd.Parameters.AddWithValue("@rent", locationSpace.Rent);
                        cmd.Parameters.AddWithValue("standname", stand.StandName);
                        cmd.Parameters.AddWithValue("@standcategory", stand.StandCategory);
                        cmd.Parameters.AddWithValue("@deposit", stand.Deposit);
                        cmd.Parameters.AddWithValue("@LocationID", stand.LocationID);
                        cmd.Parameters.AddWithValue("@LocationAddress", locationAddress);
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        return locationSpace;
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex is SqlException)
                {
                    throw new ArgumentException("Something happened while attempting to store your transaction details!");
                }
                else
                {
                    throw new ArgumentException("An unknown error has occured!");
                }
            }
        }

        public List<LocationSpace> GetLocations(List<Guid> LocationID)
        {
            if (LocationID == null || !LocationID.Any())
            {
                throw new ArgumentException("LocationID list cannot be null or empty.");
            }

            SqlConnection conn = new SqlConnection(GetConnectionString());
            conn.Open();
            try
            {
                string guids = string.Join(",", LocationID.Select(id => $"'{id}'"));
                string query = $"SELECT * FROM [LocationSpace] WHERE LocID IN ({guids})";
                SqlCommand cmd = new SqlCommand(query, conn);
                List<LocationSpace> locationSpaces = new List<LocationSpace>();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    LocationSpace locationSpace = new LocationSpace(
                        (Guid)reader["LocID"],
                        Convert.ToDouble(reader["Rent"]),
                        Convert.ToString(reader["LocationAddress"])
                    );
                    locationSpaces.Add(locationSpace);
                }
                return locationSpaces;
            }
            catch (SqlException ex)
            {
                throw new ArgumentException($"SQL error: {ex.Message}", ex);
            }
            finally
            {
                conn.Close();
            }
        }

        public List<CampingSpot> GetCampingSpotsByLocationID(Guid lID)
        {
            SqlConnection conn = new SqlConnection(GetConnectionString());
            conn.Open();
            try
            {
                string query = "SELECT c.*, l.Rent FROM CampingSpot c LEFT JOIN LocationSpace l ON c.LocationID = l.LocID  WHERE l.LocID = @id;";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", lID);
                List<CampingSpot> campingspots = new List<CampingSpot>();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (!reader.HasRows)
                    {
                        return campingspots;
                    }
                    else
                    {
                        CampingSpot campingspot = new CampingSpot(
                            (Guid)reader["LocationID"],
                            Convert.ToDouble(reader["Rent"]),
                            Convert.ToDouble(reader["Size"]),
                            Convert.ToBoolean(reader["HasElectricity"]),
                            (Guid)reader["LocationID"],
                            Convert.ToString(reader["CampingSpotName"]),
                            Convert.ToBoolean(reader["Available"]),
                            reader["UserID"] != DBNull.Value ? (Guid?)reader["UserID"] : null,
                            (int)reader["CampingSpotID"]
                        );
                        campingspots.Add(campingspot);
                    }
                }
                return campingspots;
            }
            catch (SqlException ex)
            {
                //Log exception
                return new List<CampingSpot>();
            }
            finally { conn.Close(); }
        }

        public List<Stand> GetStandsByLocationID(Guid lID)
        {
            SqlConnection conn = new SqlConnection(GetConnectionString());
            conn.Open();
            try
            {
                string query = "SELECT s.*, l.Rent FROM Stand s LEFT JOIN LocationSpace l ON s.LocationID = l.LocID WHERE l.LocID = @id;";

                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", lID);
                List<Stand> stands = new List<Stand>();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (!reader.HasRows)
                    {
                        return stands;
                    }
                    else
                    {
                        Stand stand = new Stand(
                            (Guid)reader["LocationID"],
                            Convert.ToDouble(reader["Rent"]),
                            (string)reader["StandName"],
                            (string)reader["StandCategory"],
                            Convert.ToDouble(reader["Deposit"]),
                            (Guid)reader["LocationID"]
                        );
                        stands.Add(stand);
                    }
                }
                return stands;
            }
            catch (SqlException ex)
            {
                //Log exception
                return new List<Stand>();
            }
            finally { conn.Close(); }
        }

        public List<Guid> GetLocationsID()
        {
            SqlConnection conn = new SqlConnection(GetConnectionString());
            conn.Open();
            try
            {
                string query = "SELECT LocID FROM [LocationSpace]";
                SqlCommand cmd = new SqlCommand(query, conn);
                List<Guid> locations = new List<Guid>();
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (!reader.HasRows)
                    {
                        return locations;
                    }
                    else
                    {
                        Guid location = (Guid)reader["LocID"];
                        locations.Add(location);
                    }
                }
                return locations;
            }
            catch (SqlException ex)
            {
                //Log exception
                return new List<Guid>();
            }
            finally { conn.Close(); }
        }

        public List<LocationSpace> GetLocationSpaces()
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "SELECT * FROM [LocationSpace]";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        List<LocationSpace> locationSpaces = new List<LocationSpace>();
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            if (!reader.HasRows)
                            {
                                return locationSpaces;
                            }
                            else
                            {
                                LocationSpace locationSpace = new LocationSpace(
                                    (Guid)reader["LocID"],
                                    Convert.ToDouble(reader["Rent"]),
                                    Convert.ToString(reader["LocationAddress"])
                                );
                                locationSpaces.Add(locationSpace);
                            }
                        }
                        return locationSpaces;
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex is SqlException)
                {
                    throw new ArgumentException("An error has occured while trying to store your data!");
                }
                else
                {
                    throw new ArgumentException("Something didn't work out on our end.");
                }
            }
        }

        public void UpdateLocationSpace(LocationSpace l)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "UPDATE [LocationSpace] " +
                        "SET Rent = @rent, LocationAddress = @locationaddress " +
                        "WHERE LocID = @id";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", l.GetId);
                        cmd.Parameters.AddWithValue("@rent", l.Rent);
                        cmd.Parameters.AddWithValue("@locationaddress", l.LocationAddress);
                        cmd.ExecuteNonQuery();
                        conn.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex is SqlException)
                {
                    throw new ArgumentException("An error has occured while trying to store your data!");
                }
                else
                {
                    throw new ArgumentException("Something didn't work out on our end.");
                }
            }
        }

        public LocationSpace UpdateStand(Stand stand)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "UPDATE [LocationSpace] " +
                       "SET Rent = @rent " +
                       "WHERE LocID = @id;" +
                       "UPDATE [Stand] " +
                       "SET StandName = @standname, StandCategory = @standcategory, Deposit = @deposit " +
                       "WHERE LocationID = @id;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", stand.LocationID);
                        cmd.Parameters.AddWithValue("@rent", stand.Rent);
                        cmd.Parameters.AddWithValue("@standname", stand.StandName);
                        cmd.Parameters.AddWithValue("@standcategory", stand.StandCategory);
                        cmd.Parameters.AddWithValue("@deposit", stand.Deposit);
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        return stand;
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex is SqlException)
                {
                    throw new ArgumentException("An error has occured while trying to store your data!");
                }
                else
                {
                    throw new ArgumentException("Something didn't work out on our end.");
                }
            }
        }

        public List<Stand> getStands()
        {
            SqlConnection conn = new SqlConnection(GetConnectionString());
            conn.Open();
            try
            {
                //Setup
                string query = "SELECT * FROM [LocationSpace]" +
                               "JOIN[Stand] ON LocationSpace.LocID = Stand.LocationID";
                SqlCommand cmd = new SqlCommand(query, conn);
                List<Stand> stands = new List<Stand>();

                //Read
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (!reader.HasRows)
                    {
                        return stands;
                    }
                    else
                    {
                        Stand stand = new Stand(
                            (Guid)reader["LocationID"],
                            Convert.ToDouble(reader["Rent"]),
                            (string)reader["standName"],
                            (string)reader["StandCategory"],
                            Convert.ToDouble(reader["Deposit"]),
                            (Guid)reader["LocationID"]
                        );
                        stands.Add(stand);
                    }
                }
                return stands;
            }
            catch (SqlException ex)
            {
                //Log exception
                return new List<Stand>();
            }
            finally { conn.Close(); }
        }

        public void ChangeCampingSpotStatue(string campingSpotName)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                try
                {
                    string query = "UPDATE [dbi529670_funfestiva].[dbo].[CampingSpot] " +
                           "SET [Available] = CASE WHEN [Available] = 1 THEN 0 ELSE 1 END " +
                           "WHERE [CampingSpotName] = @CampingSpotName";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CampingSpotName", campingSpotName);
                        cmd.ExecuteNonQuery();
                    }
                }
                catch (Exception ex)
                {
                }
            }
        }

        public CampingSpot GetCampingSpotByID(int cid)
        {
            SqlConnection conn = new SqlConnection(GetConnectionString());
            conn.Open();
            try
            {
                string query = "SELECT * FROM [CampingSpot] JOIN [LocationSpace] ON LocationSpace.LocID = CampingSpot.LocationID WHERE CampingSpotID = @id";
                SqlCommand cmd = new SqlCommand(query, conn);
                cmd.Parameters.AddWithValue("@id", cid);
                SqlDataReader reader = cmd.ExecuteReader();
                if (reader.Read())
                {
                    CampingSpot campingSpot = new CampingSpot(
                        (Guid)reader["LocationID"],
                        Convert.ToDouble(reader["Rent"]),
                        Convert.ToDouble(reader["Size"]),
                        Convert.ToBoolean(reader["HasElectricity"]),
                        (Guid)reader["LocationID"],
                        Convert.ToString(reader["CampingSpotName"]),
                        Convert.ToBoolean(reader["Available"]),
                        reader["UserID"] != DBNull.Value ? (Guid)reader["UserID"] : Guid.Empty,
                        (int)reader["CampingSpotID"]
                    );
                    return campingSpot;
                }
                return null;
            }
            catch (SqlException ex)
            {
                throw new ArgumentException("An error has occured while trying to store your data!");
            }
            finally
            {
                conn.Close();
            }
        }
        public List<CampingSpot> GetCampingSpotsByUserID(Guid userID)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                try
                {
                    string query = "SELECT * FROM [LocationSpace] " +
                               "JOIN[CampingSpot] ON LocationSpace.LocID = CampingSpot.LocationID " +
                                "WHERE UserID = @UserID;";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userID);
                        List<CampingSpot> campingSpots = new List<CampingSpot>();
                        SqlDataReader reader = cmd.ExecuteReader();
                        while (reader.Read())
                        {
                            CampingSpot campingSpot = new CampingSpot(
                                (Guid)reader["LocationID"],
                                Convert.ToDouble(reader["Rent"]),
                                Convert.ToDouble(reader["Size"]),
                                Convert.ToBoolean(reader["HasElectricity"]),
                                (Guid)reader["LocationID"],
                                Convert.ToString(reader["CampingSpotName"]),
                                Convert.ToBoolean(reader["Available"]),
                                userID,
                                (int)reader["CampingSpotID"]
                            );
                            campingSpots.Add(campingSpot);
                        }
                        return campingSpots;
                    }
                }
                catch (Exception ex)
                {
                    return null;
                }
            }
        }
        
        public void CancelRentCampingSpot(int campingSpotID)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                try
                {
                    string query = @"
                UPDATE [CampingSpot]
                SET Available = 1, UserID = NULL
                WHERE CampingSpotID = @CampingSpotID; ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@CampingSpotID", campingSpotID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new Exception("Camping spot does not exist.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    throw;
                }
            }
        }
        public void RentCampingSpots(int campingSpotID, Guid userId)
        {
            using (SqlConnection conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                try
                {
                    string query = @"
                UPDATE [CampingSpot]
                SET Available = 0, UserID = @UserID
                WHERE CampingSpotID = @CampingSpotID AND Available = 1; ";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserID", userId);
                        cmd.Parameters.AddWithValue("@CampingSpotID", campingSpotID);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected == 0)
                        {
                            throw new Exception("Camping spot is not available or does not exist.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                    throw;
                }
            }
        }

        public List<CampingSpot> getCampingSpots()
        {
            SqlConnection conn = new SqlConnection(GetConnectionString());
            conn.Open();
            try
            {
                //Setup
                string query = "SELECT * FROM [LocationSpace]" +
                               "JOIN[CampingSpot] ON LocationSpace.LocID = CampingSpot.LocationID";
                SqlCommand cmd = new SqlCommand(query, conn);
                List<CampingSpot> campingspots = new List<CampingSpot>();

                //Read
                SqlDataReader reader = cmd.ExecuteReader();
                while (reader.Read())
                {
                    if (!reader.HasRows)
                    {
                        return campingspots;
                    }
                    else
                    {
                        CampingSpot campingspot = new CampingSpot(
                            (Guid)reader["LocationID"],
                            Convert.ToDouble(reader["Rent"]),
                            Convert.ToDouble(reader["Size"]),
                            Convert.ToBoolean(reader["HasElectricity"]),
                            (Guid)reader["LocationID"],
                            Convert.ToString(reader["CampingSpotName"]),
                            Convert.ToBoolean(reader["Available"]),
                            reader["UserID"] != DBNull.Value ? (Guid)reader["UserID"] : Guid.Empty,
                            (int)reader["CampingSpotID"]
                        );
                        campingspots.Add(campingspot);
                    }
                }
                return campingspots;
            }
            catch (SqlException ex)
            {
                //Log exception
                return new List<CampingSpot>();
            }
            finally { conn.Close(); }
        }

        public LocationSpace CreateCampingSpot(LocationSpace locationSpace, CampingSpot campingSpot)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "INSERT INTO [LocationSpace] (LocID, Rent) " +
                    "VALUES (@locid, @rent);" +
                    "INSERT INTO [CampingSpot] (Size, HasElectricity, LocationID)" +
                    "VALUES (@size, @haselectricity, @LocationID)";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@locid", locationSpace.GetId);
                        cmd.Parameters.AddWithValue("@rent", locationSpace.Rent);
                        cmd.Parameters.AddWithValue("size", campingSpot.Size);
                        cmd.Parameters.AddWithValue("@haselectricity", campingSpot.hasElectricity);
                        cmd.Parameters.AddWithValue("@LocationID", campingSpot.LocationID);
                        cmd.Parameters.AddWithValue("@CampingSpotName", campingSpot.CampingSpotName);
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        return locationSpace;
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex is SqlException)
                {
                    throw new ArgumentException("Something happened while attempting to store your transaction details!");
                }
                else
                {
                    throw new ArgumentException("An unknown error has occured!");
                }
            }
        }

        public LocationSpace UpdateCampingSpot(CampingSpot campingSpot)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    string query = "UPDATE [LocationSpace] " +
                       "SET Rent = @rent " +
                       "WHERE LocID = @id;" +
                       "UPDATE [CampingSpot] " +
                       "SET Size = @size, HasElectricity = @haselectricity " +
                       "WHERE LocationID = @id;";

                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", campingSpot.LocationID);
                        cmd.Parameters.AddWithValue("@rent", campingSpot.Rent);
                        cmd.Parameters.AddWithValue("size", campingSpot.Size);
                        cmd.Parameters.AddWithValue("@haselectricity", campingSpot.hasElectricity);
                        cmd.Parameters.AddWithValue("@CampingSpotName", campingSpot.CampingSpotName);
                        cmd.ExecuteNonQuery();
                        conn.Close();

                        return campingSpot;
                    }
                }
            }
            catch (Exception ex)
            {
                if (ex is SqlException)
                {
                    throw new ArgumentException("An error has occured while trying to store your data!");
                }
                else
                {
                    throw new ArgumentException("Something didn't work out on our end.");
                }
            }
        }
    }
}