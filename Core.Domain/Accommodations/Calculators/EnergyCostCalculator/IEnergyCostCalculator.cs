using Core.Domain.Accommodations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Calculators.EnergyCostCalculator
{
    public interface IEnergyCostCalculator
    {
        decimal CalculateEnergyCost(decimal discountedPrice, int nightsAmount, Cost cost);
    }
}
