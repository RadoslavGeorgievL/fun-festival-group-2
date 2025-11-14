using Classes;
using Interfaces;
using System;
using System.Collections.Generic;

namespace ManagerClasses
{
    public class BalanceManager
    {
        private readonly IDBalance _DBbalance;

        public BalanceManager(IDBalance DBbalance)
        {
            _DBbalance = DBbalance;
        }

        public Balance GetBalanceById(Guid balanceId)
        {
            if (balanceId == Guid.Empty)
                throw new ArgumentException("Invalid balance ID.");

            return _DBbalance.GetBalanceById(balanceId);
        }

        public List<Balance> GetBalancesByUser(Guid userId)
        {
            if (userId == Guid.Empty)
                throw new ArgumentException("Invalid user ID.");

            return _DBbalance.GetBalancesByUserId(userId);
        }

        public bool CreateBalance(Balance balance)
        {
            if (balance == null)
            {
                throw new ArgumentNullException(nameof(balance), "Balance cannot be null.");
            }

            if (balance.UserId == Guid.Empty)
            {
                throw new ArgumentException("User ID must be provided for the balance.");
            }

            if (string.IsNullOrWhiteSpace(balance.Name))
            {
                balance.Name = "Balance";
            }

            return _DBbalance.CreateBalance(balance);
        }

        public bool AddToBalance(Guid balanceId, decimal amount)
        {
            if (balanceId == Guid.Empty)
                throw new ArgumentException("Invalid balance ID.");

            if (amount <= 0)
                throw new ArgumentException("Amount to add must be greater than zero.");

            return _DBbalance.UpdateBalanceAmount(balanceId, amount);
        }

        public bool DeductFromBalance(Guid balanceId, decimal amount)
        {
            if (balanceId == Guid.Empty)
                throw new ArgumentException("Invalid balance ID.");

            if (amount <= 0)
                throw new ArgumentException("Amount to deduct must be greater than zero.");

            var balance = _DBbalance.GetBalanceById(balanceId);

            if (balance == null)
                throw new InvalidOperationException("Balance not found for the specified ID.");

            if (balance.Amount < amount)
                throw new InvalidOperationException("Insufficient balance.");

            return _DBbalance.UpdateBalanceAmount(balanceId, -amount);
        }

        public bool UpdateBalanceName(Guid balanceId, string newName)
        {
            if (balanceId == Guid.Empty)
                throw new ArgumentException("Invalid balance ID.");
            if (string.IsNullOrWhiteSpace(newName))
                throw new ArgumentException("Name cannot be empty.");

            return _DBbalance.UpdateBalanceName(balanceId, newName);
        }

        public bool UpdateBalance(Balance balance)
        {
            if (balance == null || balance.BalanceId == Guid.Empty)
                throw new ArgumentException("Invalid balance details.");

            return _DBbalance.UpdateBalance(balance);
        }

        public bool DeleteBalance(Guid balanceId)
        {
            if (balanceId == Guid.Empty)
                throw new ArgumentException("Invalid balance ID.");

            return _DBbalance.DeleteBalance(balanceId);
        }
    }
}