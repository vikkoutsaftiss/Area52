using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Models.Accommodation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject.Mock
{
    internal class DiscountMock : IDiscountCalculator
    {
        private readonly decimal _fixedDiscount;

        public DiscountMock(decimal fixedDiscount = 0)
        {
            _fixedDiscount = fixedDiscount;
        }

        public decimal CalculateDiscount(decimal calculatedPrice, Accommodation accommodation, int nightsAmount)
        {
            return _fixedDiscount;
        }
    }
}
