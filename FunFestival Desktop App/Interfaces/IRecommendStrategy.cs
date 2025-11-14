using Classes;
using Classes.location;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IRecommendStrategy
    {
        public double RecommendSize(List<LocationSpace> locationSpaces, int ticketAmount); // In square meters
        public int RecommendTicketAmount(List<LocationSpace> locationSpaces);
        public int RecommendLocationAmount(int ticketAmount);
    }
}
