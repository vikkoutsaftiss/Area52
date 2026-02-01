using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;
using Core.Domain.Accommodations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Calculators.PersonNightCalculator
{
    public class CampingspotNightCostPerPerson : IPersonNightCalculator
    {
        public decimal CalculateNightPersonCost(decimal discountedPrice, int personAmount)
        {
            decimal finalPrice = discountedPrice * personAmount;

            return finalPrice;
        }
    }
}
