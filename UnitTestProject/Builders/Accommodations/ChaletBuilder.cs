using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject.Builders
{
    internal class ChaletBuilder
    {
        private int _id = 1;
        private string _name = "Standaard Chalet";
        private int _capacity = 4;
        private AccommodationType _type = AccommodationType.Chalet;
        private decimal _basePrice = 100m;
        private Cost _cost;

        public ChaletBuilder()
        {
            _cost = new Cost(_type, "Energy", 10);
        }

        public ChaletBuilder WithID(int id)
        {
            _id = id;
            return this;
        }

        public ChaletBuilder WithName(string name)
        {
            _name = name;
            return this;
        }

        public ChaletBuilder WithCapacity(int capacity)
        {
            _capacity = capacity;
            return this;
        }

        public ChaletBuilder WithPrice(decimal price)
        {
            _basePrice = price;
            return this;
        }

        public ChaletBuilder WithCost(Cost cost)
        {
            _cost = cost;
            return this;
        }

        public Chalet Build()
        {
            return new Chalet(_id, _name, _capacity,_type, _basePrice, _cost);
        }
    }
}
