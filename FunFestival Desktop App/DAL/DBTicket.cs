using DataAccessLayer;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    public class DBTicket : DAL, IDBTicket
    {
        public void CreateTicket(Ticket ticket, Guid userID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string ticketQuery = "INSERT INTO Tickets (TicketID, NumberOfPeople, Suspended, Used) VALUES (@TicketID, @NumberOfPeople, @Suspended, @Used)";
                    string userTicketQuery = "INSERT INTO UserTickets (UserID, TicketID) VALUES (@UserID, @TicketID)";
                    using (SqlCommand command = new SqlCommand(ticketQuery, connection))
                    {
                        command.Parameters.AddWithValue("@TicketID", ticket.GetId);
                        command.Parameters.AddWithValue("@NumberOfPeople", ticket.numberOfPeople);
                        command.Parameters.AddWithValue("@Suspended", ticket.ticketSuspended);
                        command.Parameters.AddWithValue("@Used", ticket.ticketUsed);
                        command.ExecuteNonQuery();
                    }
                    using (SqlCommand command = new SqlCommand(userTicketQuery, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userID);
                        command.Parameters.AddWithValue("@TicketID", ticket.GetId);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public Ticket GetTicketByID(Guid ticketId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "SELECT * FROM Tickets WHERE TicketID = @TicketID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TicketID", ticketId);

                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                if (reader.GetByte(1) == 1)
                                {
                                    return new SingleTicket(ticketId, reader.GetBoolean(2), reader.GetBoolean(3));
                                }
                                else
                                {
                                    return new GroupTicket(ticketId, Convert.ToInt32(reader.GetByte(1)), reader.GetBoolean(2), reader.GetBoolean(3));
                                }
                            }
                            return null;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }

        public List<Ticket> GetTicketsByUserID(Guid userId)
        {
            List<Ticket> tickets = new List<Ticket>();
            try
            {
                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "SELECT t.* FROM Tickets t INNER JOIN UserTickets ut ON t.TicketID = ut.TicketID WHERE ut.UserID = @userId";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@UserID", userId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                byte tinyIntValue = (byte)reader["NumberOfPeople"];
                                if ((int)tinyIntValue != 1)
                                {
                                    tickets.Add(new GroupTicket(reader.GetGuid(0), (int)tinyIntValue, reader.GetBoolean(2), reader.GetBoolean(3)));
                                }
                                else
                                {
                                    tickets.Add(new SingleTicket(reader.GetGuid(0), reader.GetBoolean(2), reader.GetBoolean(3)));
                                }
                            }
                        }
                    }
                }
                return tickets;
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }

        public Guid GetTheUserIDByTicketID(Guid ticketId)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "SELECT UserID FROM UserTickets WHERE TicketID = @TicketID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TicketID", ticketId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return reader.GetGuid(0);
                            }
                            return Guid.Empty;
                        }
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return Guid.Empty;
            }
        }

        public List<Guid> GetUserIDByTicketID(Guid ticketId)
        {
            List<Guid> userIds = new List<Guid>();
            try
            {
                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "SELECT UserID FROM UserTickets WHERE TicketID = @TicketID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TicketID", ticketId);
                        using (SqlDataReader reader = command.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                foreach (Guid id in reader)
                                {
                                    userIds.Add(id);
                                    return userIds;
                                }
                                return userIds;
                            }
                        }
                        return userIds;
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
                return null;
            }
        }

        public void UpdateTicket(Guid ticketId, Ticket updatedTicket)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "UPDATE Tickets SET NumberOfPeople = @NumberOfPeople, Suspended = @Suspended, Used = @Used WHERE TicketID = @TicketID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TicketID", ticketId);
                        command.Parameters.AddWithValue("@NumberOfPeople", updatedTicket.numberOfPeople);
                        command.Parameters.AddWithValue("@Suspended", updatedTicket.ticketSuspended);
                        command.Parameters.AddWithValue("@Used", updatedTicket.ticketUsed);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public void SuspendTicket(Guid ticketID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "UPDATE Tickets SET Suspended = @Suspended WHERE TicketID = @TicketID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TicketID", ticketID);
                        command.Parameters.AddWithValue("@Suspended", true);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }

        public void UnSuspendTicket(Guid ticketID)
        {
            try
            {
                using (SqlConnection connection = new SqlConnection(GetConnectionString()))
                {
                    connection.Open();
                    string query = "UPDATE Tickets SET Suspended = @Suspended WHERE TicketID = @TicketID";
                    using (SqlCommand command = new SqlCommand(query, connection))
                    {
                        command.Parameters.AddWithValue("@TicketID", ticketID);
                        command.Parameters.AddWithValue("@Suspended", false);
                        command.ExecuteNonQuery();
                    }
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message);
            }
        }
    }
}