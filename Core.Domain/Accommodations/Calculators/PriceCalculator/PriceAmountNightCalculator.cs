using Core.Domain.Accommodations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Calculators.PriceCalculator
{
    public class PriceAmountNightCalculator : IPriceCalculator
    {
        public decimal Calculate(decimal price, int nightsAmount)
        {
            decimal calculatedPrice = price * nightsAmount;

            return calculatedPrice;
        }

    }
}
