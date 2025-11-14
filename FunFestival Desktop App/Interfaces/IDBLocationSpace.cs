using Classes.location;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IDBLocationSpace
    {
        public List<LocationSpace> GetLocationSpaces();
        public List<Stand> getStands();
        public List<CampingSpot> getCampingSpots();
        public LocationSpace CreateCampingSpot(LocationSpace locationSpace, CampingSpot campingSpot);
        public LocationSpace CreateLocationSpace (LocationSpace locationSpace, Stand stand, string locationAddress);
        public LocationSpace UpdateCampingSpot(CampingSpot campingSpot);
        public LocationSpace UpdateStand(Stand stand);

        public void UpdateLocationSpace(LocationSpace locationSpace);
    }
}
