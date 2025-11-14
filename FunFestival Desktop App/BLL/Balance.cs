using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    public class Balance
    {
        public Guid BalanceId { get; set; }
        public string Name { get; set; } = "Balance";

        public Guid UserId { get; set; }

        public decimal Amount { get; set; }

        public DateTime LastUpdated { get; set; }

        public Balance(Guid userId)
        {
            BalanceId = Guid.NewGuid();
            UserId = userId;
            Amount = 0;
            LastUpdated = DateTime.Now;
        }

        public Balance()
        { }

        public void AddAmount(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("Amount to add cannot be negative.");

            Amount += amount;
            LastUpdated = DateTime.Now;
        }

        public void DeductAmount(decimal amount)
        {
            if (amount < 0)
                throw new ArgumentException("Amount to deduct cannot be negative.");

            if (Amount < amount)
                throw new InvalidOperationException("Insufficient balance.");

            Amount -= amount;
            LastUpdated = DateTime.Now;
        }

        public override string ToString()
        {
            return $"€BalanceId: {BalanceId}, UserId: {UserId}, Amount: {Amount:C}, LastUpdated: {LastUpdated}";
        }
    }
}