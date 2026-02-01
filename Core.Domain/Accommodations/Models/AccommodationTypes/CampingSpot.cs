using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Models.Accommodation
{
    public class CampingSpot : Accommodation
    {
        public Cost Cost { get; private set; }

        public CampingSpot(string name, int capacity, AccommodationType type, decimal basePrice)
            : base(name, capacity, type, basePrice)
        {
            
        }

        public CampingSpot(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost cost)
            : base(id, name, capacity, type, basePrice)
        {
            Cost = cost;
        }
    }
}
