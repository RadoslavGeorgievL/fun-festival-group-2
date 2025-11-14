using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    public class GroupTicket : Ticket
    {
        private int groupSize;
        public GroupTicket(int numberOfPeople) : base(Guid.NewGuid(), numberOfPeople, false, false)
        {
            this.groupSize = numberOfPeople;
        }

        public GroupTicket(Guid ticketID, int numberOfPeople, bool ticketSuspended, bool ticketUsed) : base(ticketID, numberOfPeople, ticketSuspended, ticketUsed)
        {
        }

        public override double CalculatePrice()
        {
            return groupSize * 15;
        }
    }
}
