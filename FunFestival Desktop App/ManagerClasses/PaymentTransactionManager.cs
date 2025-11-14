using System;
using Classes;
using Classes.location;
using DataAccessLayer;
using Interfaces;

namespace Managers
{
    public class PaymentTransactionManager : IPaymentTransactionManager
    {
        private readonly DBPaymentTransaction _dal;

        public PaymentTransactionManager(DBPaymentTransaction dal)
        {
            _dal = dal ?? throw new ArgumentNullException(nameof(dal), "DBPaymentTransaction cannot be null.");
        }

        public void LogProductTransaction(Product product, Guid? cashierId, int quantity, Guid balanceId)
        {
            var transactionId = Guid.NewGuid();
            var amount = (int)(product.Price * quantity);
            _dal.LogTransaction(
                transactionId,
                $"Product Purchase: {product.ProductName}",
                product.GetId(),
                cashierId,
                amount,
                null,
                DateTime.Now,
                balanceId
            );
        }

        public void LogTicketTransaction(Ticket ticket, Guid? cashierId, Guid balanceId)
        {
            var transactionId = Guid.NewGuid();
            var amount = (int)ticket.CalculatePrice();
            _dal.LogTransaction(
                transactionId,
                $"Ticket Purchase",
                ticket.GetId(),
                cashierId,
                amount,
                null,
                DateTime.Now,
                balanceId
            );
        }

        public void LogLocationTransaction(LocationSpace location, Guid? cashierId, Guid standId, Guid balanceId)
        {
            var transactionId = Guid.NewGuid();
            var amount = (int)location.Rent;
            _dal.LogTransaction(
                transactionId,
                $"Location Booking: {location.LocationAddress}",
                location.GetId(),
                cashierId,
                amount,
                standId,
                DateTime.Now,
                balanceId
            );
        }
    }
}