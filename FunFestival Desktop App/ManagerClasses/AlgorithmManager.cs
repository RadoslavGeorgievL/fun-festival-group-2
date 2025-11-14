using Classes;
using Classes.location;
using DataAccessLayer;
using Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagerClasses
{
    public class AlgorithmManager : IRecommendStrategy
    {
        const double averageAttendeeSpace = 2.0; // Avg space per attendee in sq. meters
        const double bufferPercentage = 0.25; // 25% buffer space

        private double campingSpotSizeSM = 0;
        private double standSizeSM = 0;

        public AlgorithmManager() 
        {

        }

        public AlgorithmManager(double CampingSpotSizeSM, double StandSizeSM)
        {
            this.standSizeSM = StandSizeSM;
            this.campingSpotSizeSM = CampingSpotSizeSM;
        }

        public double RecommendSize(List<LocationSpace> locationSpaces, int ticketAmount)
        {
            if (locationSpaces.Count > 0 && ticketAmount > 0)
            {
                double campersPercentage = 0.5; // 50% attendees will camp
                double standsPerAttendee = 0.01; // 1 stand per 100 attendees

                double totalSize = 0;

                foreach (var location in locationSpaces)
                {
                    double locationSize = 0;

                    // Space for attendees
                    locationSize += ticketAmount * averageAttendeeSpace;

                    if (campingSpotSizeSM != 0 && location is CampingSpot campingSpot)
                    {
                        locationSize += ticketAmount * campersPercentage * campingSpotSizeSM;
                    }
                    else if (standSizeSM != 0 && location is Stand stand)
                    {
                        locationSize += Math.Ceiling(ticketAmount * standsPerAttendee) * standSizeSM;
                    }
                    else
                    {
                        // Assuming there is an undefined type of LocationSPace

                        locationSize += Math.Ceiling(ticketAmount * standsPerAttendee) * 5;
                    }

                    // Add buffer space
                    locationSize += locationSize * bufferPercentage;

                    // Ensure the estimated size does not exceed the location's rent as a proxy for capacity (if applicable)
                    if (locationSize > location.Rent * 100) // Assuming rent correlates to maximum size
                    {
                        throw new InvalidOperationException($"Estimated size exceeds reasonable limits for the location: {location.Rent * 100} square meters.");
                    }

                    totalSize += locationSize;
                } 

                return totalSize;
            }
            else
            {
                throw new ArgumentException("Invalid location spaces or ticket amount!");
            }
        }

        public int RecommendTicketAmount(List<LocationSpace> locationSpaces)
        {
            if (locationSpaces == null || locationSpaces.Count == 0)
            {
                throw new ArgumentException("Location spaces list cannot be null or empty!");
            }

            double totalAvailableSpace = 0;

            foreach (var location in locationSpaces)
            {
                // Assuming rent correlates to maximum size, scale rent to space
                totalAvailableSpace += location.Rent / 50; // Calculates space based on average square meter festival price
            }

            // Calculate ticket amount based on average attendee space and buffer
            double maxTickets = (totalAvailableSpace / (averageAttendeeSpace * (1 + bufferPercentage))) * 50;

            return (int)Math.Floor(maxTickets); // Return the maximum possible whole number of tickets
        }

        public int RecommendLocationAmount(int ticketAmount)
        {
            if (ticketAmount <= 0)
            {
                throw new ArgumentException("Ticket amount must be greater than zero!");
            }

            // Calculate the total space needed for the given ticket amount
            double totalSpaceNeeded = ticketAmount * averageAttendeeSpace * (1 + bufferPercentage);

            // Estimate locations needed assuming average location rent correlates to size
            const double averageLocationRent = 500;
            double averageLocationSize = averageLocationRent * 100;

            int locationCount = (int)Math.Ceiling(totalSpaceNeeded / averageLocationSize);

            return locationCount;
        }
    }
}
