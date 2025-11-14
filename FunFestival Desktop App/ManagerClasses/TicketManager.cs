using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Classes;
using DataAccessLayer;

namespace ManagerClasses
{
    public class TicketManager
    {
        private new List<Ticket> tickets = new List<Ticket>();
        private DBTicket dbTicket = new DBTicket();

        public bool SuspendTicket(Guid ticketID)
        {
            foreach (Ticket t in tickets)
            {
                if (t.GetId() == ticketID)
                {
                    t.SuspendTicket();
                    dbTicket.UpdateTicket(ticketID, t);
                    return true;
                }
            }
            return false;
        }

        public Ticket GetNewistTicket()
        {
            return tickets[tickets.Count - 1];
        }

        public bool UseTicket(Guid ticketID)
        {
            foreach (Ticket t in tickets)
            {
                if (t.GetId() == ticketID)
                {
                    t.UseTicket();
                    dbTicket.UpdateTicket(ticketID, t);
                    return true;
                }
            }
            return false;
        }

        public Ticket CreateTicket(int people)
        {
            if (people == 1)
            {
                SingleTicket st = new SingleTicket();
                tickets.Add(st);
                return st;
            }
            else
            {
                GroupTicket gt = new GroupTicket(people);
                tickets.Add(gt);
                return gt;
            }
        }

        public Ticket CreateSingleTicket()
        {
            SingleTicket st = new SingleTicket();
            tickets.Add(st);
            return st;
        }

        public Ticket GetTicketByID(Guid ticketID)
        {
            tickets.Add(dbTicket.GetTicketByID(ticketID));
            return dbTicket.GetTicketByID(ticketID);
        }

        public List<Ticket> GetTicketsByUserID(Guid userID)
        {
            tickets.AddRange(dbTicket.GetTicketsByUserID(userID));
            return dbTicket.GetTicketsByUserID(userID);
        }
    }
}