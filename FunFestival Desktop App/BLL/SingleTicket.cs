using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    public class SingleTicket : Ticket
    {
        public SingleTicket() : base(Guid.NewGuid(), 1, false, false)
        {
        }

        public SingleTicket(Guid ticketID, bool ticketSuspended, bool ticketUsed) : base(ticketID, 1,ticketSuspended, ticketUsed)
        {

        }

        public override double CalculatePrice()
        {
            return 20.0;
        }

    }
}
