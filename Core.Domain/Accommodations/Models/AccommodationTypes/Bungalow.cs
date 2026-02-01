using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Models.Accommodation
{
    public class Bungalow : Accommodation
    {
        public Cost CleaningCost { get; private set; }

        public Bungalow(string name, int capacity, AccommodationType type, decimal basePrice)
            : base(name, capacity, type, basePrice)
        {
           
        }

        public Bungalow(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost cleaningCost)
            : base(id, name, capacity, type, basePrice)
        {
            CleaningCost = cleaningCost;
        }       

    }
}
