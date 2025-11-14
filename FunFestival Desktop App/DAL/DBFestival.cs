using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Classes;
using System.Data.SqlClient;
using System.Xml.Linq;
using System.Data;

namespace DataAccessLayer
{
    public class DBFestival : DAL, IDBFestival
    {
        public DBFestival()
        {

        }
        public List<Festival> GetUpComingFestivals()
        {
            List<Festival> festivals = new List<Festival>();

            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Festival WHERE StartDate > GETDATE()", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        festivals.Add(new Festival(
                            reader.GetGuid(reader.GetOrdinal("ID")),
                            reader.GetString(reader.GetOrdinal("Name")),
                            reader.GetDateTime(reader.GetOrdinal("StartDate")),
                            reader.GetDateTime(reader.GetOrdinal("EndDate")),
                            reader.GetDouble(reader.GetOrdinal("FestivalSize")),
                            reader.GetInt32(reader.GetOrdinal("NumberOfTickets")),
                            GetFestivalLocations(reader.GetGuid(reader.GetOrdinal("ID"))),
                            null,
                            reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            reader.GetDouble(reader.GetOrdinal("Price")),
                            reader.GetDouble(reader.GetOrdinal("GroupPrice"))
                        ));
                    }
                }
            }
            return festivals;
        }

        public void SoldATicket(Guid festivalID)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Festival SET NumberOfTickets = NumberOfTickets - 1 WHERE ID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", festivalID);
                cmd.ExecuteNonQuery();
            }
        }

        public List<Festival> GetFestivalsWithoutImages()
        {
            List<Festival> festivals = new List<Festival>();

            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Festival", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        festivals.Add(new Festival(
                            reader.GetGuid(reader.GetOrdinal("ID")),
                            reader.GetString(reader.GetOrdinal("Name")),
                            reader.GetDateTime(reader.GetOrdinal("StartDate")),
                            reader.GetDateTime(reader.GetOrdinal("EndDate")),
                            reader.GetDouble(reader.GetOrdinal("FestivalSize")),
                            reader.GetInt32(reader.GetOrdinal("NumberOfTickets")),
                            GetFestivalLocations(reader.GetGuid(reader.GetOrdinal("ID"))),
                            null,
                            reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            reader.GetDouble(reader.GetOrdinal("Price")),
                            reader.GetDouble(reader.GetOrdinal("GroupPrice"))
                        ));
                    }
                }
            }

            return festivals;
        }
        public bool CreateFestival(Festival festival)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO Festival (ID, Name, StartDate, EndDate, IsActive, Price, GroupPrice) " +
                                         "VALUES (@ID, @Name, @StartDate, @EndDate, @IsActive, @Price, @GroupPrice)", conn);

                cmd.Parameters.AddWithValue("@ID", festival.FestivalID);
                cmd.Parameters.AddWithValue("@Name", festival.Name);
                cmd.Parameters.AddWithValue("@StartDate", festival.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", festival.EndDate);
                cmd.Parameters.AddWithValue("@FestivalSize", festival.FestivalSize);
                cmd.Parameters.AddWithValue("NumberOfTickets", festival.NumberOfTickets);
                cmd.Parameters.AddWithValue("@IsActive", festival.IsActive);
                cmd.Parameters.AddWithValue("@Price", festival.price);
                cmd.Parameters.AddWithValue("@GroupPrice", festival.groupPrice);

                cmd.ExecuteNonQuery();
            }

            return true;
        }
        public List<Festival> GetActiveFestivalsByPages(int pageNumber, int pageSize)
        {
            try
            {
                int offset = (pageNumber - 1) * pageSize;
                string query =
                    "SELECT * " +
                    "FROM [dbo].[Festival] " +
                    "WHERE [IsActive] = 1" +
                    "ORDER BY [ID] OFFSET @Offset " +
                    "ROWS FETCH NEXT @PageSize " +
                    "ROWS ONLY;";
                List<Festival> festivals = new List<Festival>();

                using (var conn = new SqlConnection(GetConnectionString()))
                {
                    conn.Open();
                    var cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@Offset", offset);
                    cmd.Parameters.AddWithValue("@PageSize", pageSize);

                    using (var reader = cmd.ExecuteReader())
                    {

                        while (reader.Read())
                        {
                            festivals.Add(new Festival(
                                reader.GetGuid(reader.GetOrdinal("ID")),
                                reader.GetString(reader.GetOrdinal("Name")),
                                reader.GetDateTime(reader.GetOrdinal("StartDate")),
                                reader.GetDateTime(reader.GetOrdinal("EndDate")),
                                reader.GetDouble(reader.GetOrdinal("FestivalSize")),
                                reader.GetInt32(reader.GetOrdinal("NumberOfTickets")),
                                null,
                                null,
                                reader.GetBoolean(reader.GetOrdinal("IsActive")),
                                reader.GetDouble(reader.GetOrdinal("Price")),
                                reader.GetDouble(reader.GetOrdinal("GroupPrice"))
                            ));
                        }
                    }
                }
                return festivals;
            }
            catch
            {
                throw new Exception("Error in GetActiveFestivalsByPages");
            }
            
        }
        public List<Festival> GetAllFestivals()
        {
            List<Festival> festivals = new List<Festival>();

            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Festival", conn);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        festivals.Add(new Festival(
                            reader.GetGuid(reader.GetOrdinal("ID")),
                            reader.GetString(reader.GetOrdinal("Name")),
                            reader.GetDateTime(reader.GetOrdinal("StartDate")),
                            reader.GetDateTime(reader.GetOrdinal("EndDate")),
                            reader.GetDouble(reader.GetOrdinal("FestivalSize")),
                            reader.GetInt32(reader.GetOrdinal("NumberOfTickets")),
                            null,
                            null,
                            reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            reader.GetDouble(reader.GetOrdinal("Price")),
                            reader.GetDouble(reader.GetOrdinal("GroupPrice"))
                        ));
                    }
                }
            }

            return festivals;
        }

        public List<Festival> SearchFestivalByName(string name)
        {

            List<Festival> festivals = new List<Festival>();

            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Festival WHERE Name = @Name", conn);
                cmd.Parameters.AddWithValue("@Name", name);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        festivals.Add(new Festival(
                            reader.GetGuid(reader.GetOrdinal("ID")),
                            reader.GetString(reader.GetOrdinal("Name")),
                            reader.GetDateTime(reader.GetOrdinal("StartDate")),
                            reader.GetDateTime(reader.GetOrdinal("EndDate")),
                            reader.GetDouble(reader.GetOrdinal("FestivalSize")),
                            reader.GetInt32(reader.GetOrdinal("NumberOfTickets")),
                            GetFestivalLocations(reader.GetGuid(reader.GetOrdinal("ID"))),
                            null,
                            reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            reader.GetDouble(reader.GetOrdinal("Price")),
                            reader.GetDouble(reader.GetOrdinal("GroupPrice"))
                        ));
                    }
                }
            }

            return festivals;
        }

        public void UpdateFestivalLocations(Festival festival)
        {
            List<Guid> lID = festival.LocationIDs;
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM FestivalLocationJunction WHERE FestivalID = @FestivalID", conn);
                cmd.Parameters.AddWithValue("@FestivalID", festival.FestivalID);
                cmd.ExecuteNonQuery();
                foreach (Guid i in lID)
                {
                    var cmd2 = new SqlCommand("INSERT INTO FestivalLocationJunction (FestivalID, LocationID) " +
                                             "VALUES (@FestivalID, @LocationID)", conn);
                    cmd2.Parameters.AddWithValue("@FestivalID", festival.FestivalID);
                    cmd2.Parameters.AddWithValue("@LocationID", i);
                    cmd2.ExecuteNonQuery();
                }
            }
        }
        public void UpdateFestival(Festival festival)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("UPDATE Festival SET Name = @Name, StartDate = @StartDate, EndDate = @EndDate, " +
                    "IsActive = @IsActive, FestivalSize = @FestivalSize, NumberOfTickets = @NumberOfTickets, Price = @Price, " +
                    "GroupPrice = @GroupPrice WHERE ID = @ID", conn);

                cmd.Parameters.AddWithValue("@ID", festival.FestivalID);
                cmd.Parameters.AddWithValue("@Name", festival.Name);
                cmd.Parameters.AddWithValue("@StartDate", festival.StartDate);
                cmd.Parameters.AddWithValue("@EndDate", festival.EndDate);
                cmd.Parameters.AddWithValue("@FestivalSize", festival.FestivalSize);
                cmd.Parameters.AddWithValue("@NumberOfTickets", festival.NumberOfTickets);
                cmd.Parameters.AddWithValue("@IsActive", festival.IsActive);
                cmd.Parameters.AddWithValue("@Price", festival.price);
                cmd.Parameters.AddWithValue("@GroupPrice", festival.groupPrice);

                cmd.ExecuteNonQuery();
            }
        }
        public List<byte[]> GetPhotosFromDatabase(Festival festival)
        {
            List<byte[]> photoBinarys = new List<byte[]>();
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM FestivalPictures WHERE FestivalID = @FestivalID", conn);
                cmd.Parameters.AddWithValue("@FestivalID", festival.FestivalID);

                using (var reader = cmd.ExecuteReader())
                {
                    if (!reader.HasRows)
                    {
                        throw new Exception("No photos found for festival with ID: " + festival.FestivalID);
                    }
                    while (reader.Read())
                    {
                        var b = (byte[])reader["photoBinary"];
                        photoBinarys.Add((byte[])reader["photoBinary"]);
                    }
                }
                return photoBinarys;
            }
        }
        public void AddLocationToDatabase(Guid festivalID, Guid locationID)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("INSERT INTO FestivalLocationJunction (FestivalID, LocationID) " +
                                         "VALUES (@FestivalID, @LocationID)", conn);

                cmd.Parameters.AddWithValue("@FestivalID", festivalID);
                cmd.Parameters.AddWithValue("@LocationID", locationID);

                cmd.ExecuteNonQuery();
            }
        }
        public List<Guid> GetFestivalLocations(Guid festivalID)
        {
            List<Guid> locationIDs = new List<Guid>();

            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM FestivalLocationJunction WHERE FestivalID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", festivalID);

                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        locationIDs.Add(reader.GetGuid(reader.GetOrdinal("LocationID")));
                    }
                }
            }

            return locationIDs;
        }
        public Festival GetFestivalByID(Guid guid)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Festival WHERE ID = @ID", conn);
                cmd.Parameters.AddWithValue("@ID", guid);

                using (var reader = cmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        return new Festival(
                            reader.GetGuid(reader.GetOrdinal("ID")),
                            reader.GetString(reader.GetOrdinal("Name")),
                            reader.GetDateTime(reader.GetOrdinal("StartDate")),
                            reader.GetDateTime(reader.GetOrdinal("EndDate")),
                            reader.GetDouble(reader.GetOrdinal("FestivalSize")),
                            reader.GetInt32(reader.GetOrdinal("NumberOfTickets")),
                            GetFestivalLocations(guid),
                            null,
                            reader.GetBoolean(reader.GetOrdinal("IsActive")),
                            reader.GetDouble(reader.GetOrdinal("Price")),
                            reader.GetDouble(reader.GetOrdinal("GroupPrice"))
                        );
                    }
                    else
                    {
                        return null;
                    }
                }
            }
        }

        public int GetFestivalsNumber()
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT COUNT(*) FROM Festival", conn);

                return (int)cmd.ExecuteScalar();
            }
        }
        public void SavePhotoToDatabase(Guid festivalID, List<byte[]> photoBinarys)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                foreach (var photoBinary in photoBinarys)
                {
                    var cmd = new SqlCommand("INSERT INTO FestivalPictures (FestivalID, photoBinary) " +
                                             "VALUES (@FestivalID, @photoBinary)", conn);

                    cmd.Parameters.AddWithValue("@FestivalID", festivalID);
                    cmd.Parameters.AddWithValue("@photoBinary", photoBinary);

                    cmd.ExecuteNonQuery();
                }
            }
        }

        public void RemovePhotoFromDatabase(Guid festivalID, byte[] photoBinary)
        {
            using (var conn = new SqlConnection(GetConnectionString()))
            {
                conn.Open();
                var cmd = new SqlCommand("DELETE FROM FestivalPictures WHERE FestivalID = @FestivalID AND photoBinary = @photoBinary", conn);
                cmd.Parameters.AddWithValue("@FestivalID", festivalID);
                cmd.Parameters.AddWithValue("@photoBinary", photoBinary);

                cmd.ExecuteNonQuery();
            }
        }
    }


}
