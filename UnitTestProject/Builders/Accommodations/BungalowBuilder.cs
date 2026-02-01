using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject.Builders
{
    internal class BungalowBuilder
    {
        private int _id = 1;
        private string _name = "Standaard Bungalow";
        private int _capacity = 4;
        private AccommodationType _type = AccommodationType.Bungalow;
        private decimal _basePrice = 130m;
        private Cost _cost;

        public BungalowBuilder()
        {
            _cost = new Cost(AccommodationType.Bungalow, "Cleaning", 40);
        }

        public BungalowBuilder WithID(int id)
        {
            _id = id;
            return this;
        }

        public BungalowBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public BungalowBuilder WithCapacity(int capacity)
        {
            _capacity = capacity;
            return this;
        }

        public BungalowBuilder WithPrice(decimal price)
        {
            _basePrice = price;
            return this;
        }

        public BungalowBuilder WithCost(Cost cost)
        {
            _cost = cost;
            return this;
        }

        public Bungalow Build()
        {
            return new Bungalow(_id, _name, _capacity, _type, _basePrice, _cost);
        }

        
    }
}
