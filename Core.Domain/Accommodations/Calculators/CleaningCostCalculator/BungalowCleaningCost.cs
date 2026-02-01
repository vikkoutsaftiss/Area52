using Core.Domain.Accommodations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Calculators.UniqueCostCalculator
{
    public class BungalowCleaningCost : ICleaningCostCalculator
    {
        public decimal CalculateCleaningCost(int personAmount, Cost cost)
        {
            decimal cleaningCost = cost.Amount;
            decimal multiplier = 1;

            switch (personAmount)
            {
                case 1:
                    multiplier = 1;
                    break;
                case 2:
                    multiplier = 1.1m;
                    break;
                case 3:
                    multiplier = 1.2m;
                    break;
                case 4:
                    multiplier = 1.3m;
                    break;                    
                default:
                    if (personAmount > 4) 
                    {
                        multiplier = 1.4m;
                    }
                    break;
            }
            cleaningCost = cleaningCost * multiplier;
            
            return cleaningCost;
        }
    }
}
