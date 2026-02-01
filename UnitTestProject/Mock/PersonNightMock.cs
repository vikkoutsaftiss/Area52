using Core.Domain.Accommodations.Calculators.PersonNightCalculator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject.Mock
{
    internal class PersonNightMock : IPersonNightCalculator
    {
        private readonly decimal _fixedPersonNightPrice;

        public PersonNightMock(decimal fixedPersonNightPrice = 0)
        {
            _fixedPersonNightPrice =fixedPersonNightPrice;
        }
        public decimal CalculateNightPersonCost(decimal discountedPrice, int personAmount)
        {
            return _fixedPersonNightPrice;
        }
    }
}
