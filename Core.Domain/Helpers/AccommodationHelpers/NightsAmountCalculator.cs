using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Helpers.AccommodationHelpers
{
    internal static class NightsAmountCalculator
    {
        internal static int CalculateNights(DateOnly startDate, DateOnly endDate)
        {
            int nightsAmount = endDate.DayNumber - startDate.DayNumber;
            
            return nightsAmount;
        }
    }
}
