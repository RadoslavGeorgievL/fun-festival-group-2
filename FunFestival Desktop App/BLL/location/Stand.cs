using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes.location
{
    public class Stand : LocationSpace
    {
        public Stand(Guid id, double rent,string standName, string standCategory, double deposit, Guid locationID) : base(id, rent)
        {
            StandName = standName;
            StandCategory = standCategory;
            Deposit = deposit;
            LocationID = locationID;
        }
        public Stand(string standName, string standCategory, double deposit, Guid locationID)
        {
            StandName= standName;
            StandCategory = standCategory;
            Deposit = deposit;
            LocationID = locationID;
        }

        public string StandName { get; private set; }
        public string StandCategory { get; private set; }
        public double Deposit { get; private set; }
        public Guid LocationID { get; private set; }

        public override string ToString()
        {
            return $"{StandName}";

        }
    }
}
