using Classes.location;
using Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IPaymentTransactionManager
    {
        void LogProductTransaction(Product product, Guid? cashierId, int quantity, Guid balanceId);

        void LogTicketTransaction(Ticket ticket, Guid? cashierId, Guid balanceId);

        void LogLocationTransaction(LocationSpace location, Guid? cashierId, Guid standId, Guid balanceId);
    }
}