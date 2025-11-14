using Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    public class PaymentTransaction
    {
        private Guid transactionId;
        private List<Product> purchasedProducts;
        private string name;
        private TransactionStatus status;

        public PaymentTransaction(Guid TransactionId, string Name, TransactionStatus Status, List<Product> PurchasedProducts)
        {
            this.transactionId = TransactionId;
            this.name = Name;
            this.status = Status;
            this.purchasedProducts = PurchasedProducts;
        }

        public PaymentTransaction(string Name, TransactionStatus Status, List<Product> PurchasedProducts)
        {
            this.transactionId = Guid.NewGuid();
            this.name = Name;
            this.status = Status;
            this.purchasedProducts = PurchasedProducts;
        }

        public Guid GetTransactionId() => this.transactionId;

        public string GetName() => this.name;

        public TransactionStatus GetTransactionStatus() => this.status;

        public List<Product> GetPurchasedProducts() => this.purchasedProducts;

        public void SetTransactionStatus(TransactionStatus newStatus)
        {
            if (this.status == TransactionStatus.COMPLETED && newStatus == TransactionStatus.PENDING || newStatus == TransactionStatus.REJECTED)
            {
                throw new ArgumentException("You cannot revert the status of an already completed transaction!");
            }
            else
            {
                this.status = newStatus;
            }
        }
    }
}