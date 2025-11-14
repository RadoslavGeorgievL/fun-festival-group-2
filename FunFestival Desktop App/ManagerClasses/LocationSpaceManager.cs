using Classes.location;
using Interfaces;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagerClasses
{
    public class LocationSpaceManager
    {
        private IDBLocationSpace DBLocRepo;

        public LocationSpaceManager(IDBLocationSpace repo)
        {
            DBLocRepo = repo;
        }

        public void UpdateLocationSpace(LocationSpace locationSpace)
        {
            DBLocRepo.UpdateLocationSpace(locationSpace);
        }

        public List<LocationSpace> GetLocationSpaces()
        {
                return DBLocRepo.GetLocationSpaces();
        }
        public List<Stand> GetStands()
        {
            return DBLocRepo.getStands();
        }
        public List<CampingSpot> GetCampingSpots()
        {
            return DBLocRepo.getCampingSpots();
        }

        public bool CreateLocationSpace(LocationSpace newlocationSpace, Stand stand, string address)
        {
            if (newlocationSpace == null)
            {
                throw new ArgumentException("A locationspace cannot be empty!");
            }
            else
            {
                LocationSpace createdlocation = DBLocRepo.CreateLocationSpace(newlocationSpace, stand, address);
                if (createdlocation == null)
                {
                    throw new ArgumentException("Something happened while trying to store your location");
                }
                else
                {
                    return true;
                }
            }
        }
        public bool UpdateStand(Stand stand)
        {
                LocationSpace Locationspace = DBLocRepo.UpdateStand(stand);
                if (Locationspace == null)
                {
                    throw new ArgumentException("Something happened while trying to store your location");
                }
                else
                {
                    return true;
                }
            
        }
        public bool CreateCampingSpot(LocationSpace newlocationSpace, CampingSpot campingSpot)
        {
            if (newlocationSpace == null)
            {
                throw new ArgumentException("A locationspace cannot be empty!");
            }
            else
            {
                LocationSpace createdlocation = DBLocRepo.CreateCampingSpot(newlocationSpace, campingSpot);
                if (createdlocation == null)
                {
                    throw new ArgumentException("Something happened while trying to store your location");
                }
                else
                {
                    return true;
                }
            }
        }
        public bool UpdateCampingSpot(CampingSpot campingSpot)
        {
            LocationSpace Locationspace = DBLocRepo.UpdateCampingSpot(campingSpot);
            if (Locationspace == null)
            {
                throw new ArgumentException("Something happened while trying to store your location");
            }
            else
            {
                return true;
            }
        }
    }
}

