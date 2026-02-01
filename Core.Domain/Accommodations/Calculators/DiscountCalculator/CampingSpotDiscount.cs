using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Helpers.AccommodationHelpers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Calculators.DiscountCalculator
{
    public class CampingSpotDiscount : IDiscountCalculator
    {
        public decimal CalculateDiscount(decimal calculatedPrice, Accommodation accommodation, int nightsAmount)
        {
            int discountStart = 4;
            decimal discount = 0;
            
            if (nightsAmount >= discountStart)
            {
                discount = accommodation.BasePrice;
            }
            return discount;
        }
    }
}
