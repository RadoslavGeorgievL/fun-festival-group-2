using Interfaces;
using Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace StrategyPatterns
{
    public class TicketTypeDiscountStrategy : ITicketDiscountStrategy
    {
        private Guid typeId;
        private string typeName;
        private double discountPercentage;
        private Ticket ticket;

        public TicketTypeDiscountStrategy(string TypeName, double DiscountPercentage, Ticket Ticket) 
        {
            this.typeName = TypeName;
            this.discountPercentage = DiscountPercentage;
            this.ticket = Ticket;
        }

        public TicketTypeDiscountStrategy(Guid TypeId, string TypeName, double DiscountPercentage, Ticket Ticket)
        {
            this.typeId = TypeId;
            this.typeName = TypeName;
            this.discountPercentage = DiscountPercentage;
            this.ticket = Ticket;
        }

        public double CalculatePriceWithDiscount()
        {
            double price = 0;

            if(ticket is GroupTicket gc)
            {
                price = ticket.CalculatePrice();
            }
            else if(ticket is SingleTicket st)
            {
                price = ticket.CalculatePrice();
            }
            else
            {
                throw new ArgumentException("Unsupported type of ticket!");
            }

            price = price * (discountPercentage / 100);

            return price;
        }
    }
}
