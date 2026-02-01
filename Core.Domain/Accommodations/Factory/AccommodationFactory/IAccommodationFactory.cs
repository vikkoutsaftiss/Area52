using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Factory.AccommodationFactory
{
    public interface IAccommodationFactory
    {
        Accommodation CreateAccommodation(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost cost);
        Accommodation CreateBungalow(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost cost);
        Accommodation CreateChalet(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost cost);
        Accommodation CreateCampingspot(int id, string name, int capacity, AccommodationType type, decimal basePrice, Cost cost);
        
    }
}
