using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject.Builders
{
    internal class CampingspotBuilder
    {
        private int _id = 1;
        private string _name = "Standaard Campingspot";
        private int _capacity = 6;
        private AccommodationType _type = AccommodationType.Campingspot;
        private decimal _basePrice = 30m;
        private Cost _cost;

        public CampingspotBuilder()
        {
            _cost = new Cost(_type, "None", 0);
        }

        public CampingspotBuilder WithID(int id)
        {
            _id = id;
            return this;
        }

        public CampingspotBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public CampingspotBuilder WithCapacity(int capacity)
        {
            _capacity = capacity;
            return this;
        }

        public CampingspotBuilder WithPrice(decimal price)
        {
            _basePrice = price;
            return this;
        }

        public CampingspotBuilder WithCost(Cost cost)
        {
            _cost = cost;
            return this;
        }

        public CampingSpot Build()
        {
            return new CampingSpot(_id, _name, _capacity, _type, _basePrice, _cost);
        }
    }
}
