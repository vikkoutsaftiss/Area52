using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject.Mock
{
    internal class CleaningCostMock : ICleaningCostCalculator
    {
        private readonly decimal _fixedCleaningCost;

        public CleaningCostMock(decimal fixedCleaningCost = 0)
        {
            _fixedCleaningCost = fixedCleaningCost;
        }

        public decimal CalculateCleaningCost(int personAmount, Cost cost)
        {
            return _fixedCleaningCost;
        }
    }
}
