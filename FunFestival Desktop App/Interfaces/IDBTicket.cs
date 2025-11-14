using Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IDBTicket
    {
        public void CreateTicket(Ticket ticket, Guid userID);
        public void UpdateTicket(Guid ticketId, Ticket updatedTicket);
        public Ticket GetTicketByID(Guid ticketId);
        public List<Ticket> GetTicketsByUserID(Guid userId);
    }
}
