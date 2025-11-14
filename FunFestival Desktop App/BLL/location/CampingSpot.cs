using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes.location
{
    public class CampingSpot : LocationSpace
    {
        public CampingSpot(Guid id, double rent, double size, bool hasElectricity, Guid locationID, string CampingSpotName, bool available = true, Guid? UserID = null, int? CampingSpotID = null) : base(id, rent)
        {
            this.Size = size;
            this.hasElectricity = hasElectricity;
            this.LocationID = locationID;
            Available = available;
            this.CampingSpotName = CampingSpotName;
            this.UserID = UserID;
            this.CampingSpotID = CampingSpotID;
        }
        public CampingSpot(double size, bool hasElectricity, Guid locationID, string CampingSpotName, bool available = true, Guid? UserID = null, int? CampingSpotID = null)
        {
            this.Size = size;
            this.hasElectricity = hasElectricity;
            this.LocationID = locationID;
            Available = available;
            this.CampingSpotName = CampingSpotName;
            this.UserID = UserID;
            this.CampingSpotID = CampingSpotID;
        }
        public int? CampingSpotID { get; private set; }
        public Guid? UserID { get; private set; }
        public bool Available {  get; private set; }
        public double Size { get; private set; }
        public bool hasElectricity { get; private set; }
        public Guid LocationID { get; private set; }
        public string CampingSpotName { get; set; }
        public override string ToString()
        {
            return $"Camping spot";
        }
    }
}
