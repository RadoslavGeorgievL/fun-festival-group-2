using Classes;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IDBalance
    {
        Balance GetBalanceById(Guid balanceId);

        List<Balance> GetBalancesByUserId(Guid userId);

        bool CreateBalance(Balance balance);

        bool UpdateBalance(Balance balance);

        bool UpdateBalanceAmount(Guid balanceId, decimal amount);

        bool UpdateBalanceName(Guid balanceId, string name);

        bool DeleteBalance(Guid balanceId);
    }
}