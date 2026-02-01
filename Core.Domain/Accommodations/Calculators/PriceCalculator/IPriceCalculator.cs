using Core.Domain.Accommodations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Calculators.PriceCalculator
{
    public interface IPriceCalculator
    {
        decimal Calculate(decimal price, int nightsAmount);
    }
}
