using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    public abstract class Ticket : PurchasableItem
    {
        public int numberOfPeople { get; private set; }
        public bool ticketSuspended { get; private set; }

        public bool ticketUsed { get; private set; }

        public abstract double CalculatePrice();

        public Ticket(Guid ticketID, int numberOfPeople, bool ticketSuspended, bool ticketUsed) : base(ticketID)
        {
            this.numberOfPeople = numberOfPeople;
            this.ticketSuspended = ticketSuspended;
            this.ticketUsed = ticketUsed;
        }

        public void UseTicket()
        {
            this.ticketUsed = !this.ticketUsed;
        }

        public void SuspendTicket()
        {
            this.ticketSuspended = !this.ticketSuspended;
        }
    }
}