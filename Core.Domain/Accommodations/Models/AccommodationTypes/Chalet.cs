using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Models.Accommodation
{
    public class Chalet : Accommodation
    {
        public Cost EnergyCost { get; private set; }

        public Chalet(string name, int capacity, AccommodationType type, decimal basePrice)
            : base(name, capacity, type, basePrice)
        {
            
        }

        public Chalet(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost energyCost)
            : base(id, name, capacity, type, basePrice)
        {
            EnergyCost = energyCost;
        }        
    }
}
