using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Calculators.DiscountCalculator
{
    public interface IDiscountCalculator
    {
        decimal CalculateDiscount(decimal calculatedPrice, Accommodation accommodation, int nightsAmount);
    }
}
