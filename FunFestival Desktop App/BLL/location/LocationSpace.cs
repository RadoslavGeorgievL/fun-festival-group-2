using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes.location
{
    public class LocationSpace : PurchasableItem
    {
        public LocationSpace()
        { }

        public LocationSpace(Guid locID, double rent) : base(locID)
        {
            Rent = rent;
        }

        public LocationSpace(Guid locID, double rent, string LocationAddress) : base(locID)
        {
            Rent = rent;
            this.LocationAddress = LocationAddress;
        }

        public LocationSpace(double rent)
        {
            if (rent < 0.1)
            {
                throw new ArgumentException("The rent cannot be a negative number!");
            }
            else
            {
                Rent = rent;
            }
        }

        public LocationSpace(string LocationAddress, double rent)
        {
            if (rent < 0.1)
            {
                throw new ArgumentException("The rent cannot be a negative number!");
            }
            else
            {
                Rent = rent;
            }
            this.LocationAddress = LocationAddress;
        }

        public double Rent { get; private set; }

        public string LocationAddress { get; private set; }
    }
}