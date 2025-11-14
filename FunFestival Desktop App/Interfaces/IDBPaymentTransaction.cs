using Classes;
using System.Transactions;

namespace Interfaces
{
    public interface IDBPaymentTransaction
    {
        public PaymentTransaction GetPaymentTransactionById(Guid id);
        public PaymentTransaction CreatePaymentTransaction(PaymentTransaction transactionToBeUpdated);
        public bool UpdatePaymentTransaction(PaymentTransaction transactionToBeUpdated);
        public List<PaymentTransaction> GetTransactionsByUserId(Guid userId);
    }
}
