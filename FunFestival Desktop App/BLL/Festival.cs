using Classes.location;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Classes
{
    public class Festival
    {
        public Festival(Guid festivalID, string name, DateTime startDate, DateTime endDate, double festivalSize, int numberOfTickets, List<Guid>? locationIDs, List<byte[]> pictures, bool isActive, double price, double groupPrice)
        {
            IsActive = isActive;
            FestivalID = festivalID;
            Name = name;
            FestivalSize = festivalSize;
            StartDate = startDate;
            EndDate = endDate;
            NumberOfTickets = numberOfTickets;
            LocationIDs = locationIDs;
            this.pictures = pictures;
            this.price = price;
            this.groupPrice = groupPrice;
        }
        public bool IsActive { get; set; }
        public Guid FestivalID { get; set; }
        public string Name { get; set; }

        public int NumberOfTickets { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public double FestivalSize { get; set; }

        public List<byte[]> pictures;
        public List<Guid> LocationIDs { get; set; }

        public double price { get; set; }

        public double groupPrice { get; set; }
        public void SetLocationIDs(List<Guid> locationIDs)
        {
            LocationIDs = locationIDs;
        }   
        public void SetPictures(List<byte[]> pictures)
        {
            this.pictures = pictures;
        }
    }
}
