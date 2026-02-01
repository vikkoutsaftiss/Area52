using Core.Domain.Accommodations.Factory.AccommodationFactory;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.DataAccess.Factory
{
    public class AccommodationFactory : IAccommodationFactory
    {
        public Accommodation CreateAccommodation(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost cost)
        {
            return type switch
            {
                AccommodationType.Bungalow => CreateBungalow(id, name, capacity, type, basePrice, cost),
                AccommodationType.Chalet => CreateChalet(id, name, capacity, type, basePrice, cost),
                AccommodationType.Campingspot => CreateCampingspot(id, name, capacity, type, basePrice, cost)
            };
        }

        public Accommodation CreateBungalow(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost cost)
        {
            return new Bungalow(id, name, capacity, type, basePrice, cost);
        }

        public Accommodation CreateCampingspot(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost cost)
        {
            return new CampingSpot(id, name, capacity, type, basePrice, cost);
        }

        public Accommodation CreateChalet(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost cost)
        {
            return new Chalet(id, name, capacity, type, basePrice, cost);
        }
    }
}
