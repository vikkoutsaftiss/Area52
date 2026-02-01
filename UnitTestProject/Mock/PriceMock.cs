using Core.Domain.Accommodations.Calculators.PriceCalculator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject.Mock
{
    internal class PriceMock : IPriceCalculator
    {
        private readonly decimal _fixedPrice;
        public PriceMock(decimal fixedPrice = 0)
        {
            _fixedPrice = fixedPrice;
        }
        public decimal Calculate(decimal price, int nightsAmount)
        {
           return _fixedPrice;
        }
    }
}
