using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Calculators.PersonNightCalculator
{
    public interface IPersonNightCalculator
    {
        public decimal CalculateNightPersonCost(decimal discountedPrice, int personAmount);
    }
}
