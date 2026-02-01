using Core.Domain.Accommodations.Calculators.EnergyCostCalculator;
using Core.Domain.Accommodations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject.Mock
{
    internal class EnergyCostMock : IEnergyCostCalculator
    {
        private readonly decimal _fixedEnergyCost;

        public EnergyCostMock(decimal fixedEnergyCost = 0)
        {
            _fixedEnergyCost = fixedEnergyCost;
        }

        public decimal CalculateEnergyCost(decimal discountedPrice, int nightsAmount, Cost cost)
        {
            return _fixedEnergyCost;
        }
    }
}
