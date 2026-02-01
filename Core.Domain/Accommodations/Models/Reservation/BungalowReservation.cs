using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Calculators.PriceCalculator;
using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;
using Core.Domain.Accommodations.Models.Accommodation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Models.Reservation
{
    public class BungalowReservation : AccommodationReservation
    {
        private readonly IPriceCalculator _priceCalculator;
        private readonly IDiscountCalculator _discountCalculator;
        private readonly ICleaningCostCalculator _cleaningCostCalculator;

        public Bungalow Bungalow { get; private set; }


        public BungalowReservation(DateOnly startDate, DateOnly endDate, int personAmount, Bungalow bungalow, AccommodationCustomer customer, IPriceCalculator priceCalculator, IDiscountCalculator discountCalculator, ICleaningCostCalculator cleaningCostCalculator) 
            : base(startDate, endDate, personAmount, customer)
        {
            _priceCalculator = priceCalculator;
            _discountCalculator = discountCalculator;
            _cleaningCostCalculator = cleaningCostCalculator;
            Bungalow = bungalow;
            CalculatePrice();
        }

        public BungalowReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Bungalow bungalow, AccommodationCustomer customer, decimal price, decimal undiscountedPrice, decimal discount)
            : base(id, startDate, endDate, personAmount, customer, price, undiscountedPrice, discount)
        {
            Bungalow = bungalow;
        }
        
        protected override void CalculatePrice()
        {
            decimal price = _priceCalculator.Calculate(Bungalow.BasePrice, NightsAmount);

            UndiscountedPrice = price + _cleaningCostCalculator.CalculateCleaningCost(PersonAmount, Bungalow.CleaningCost);

            Discount = _discountCalculator.CalculateDiscount(UndiscountedPrice, Bungalow, NightsAmount);

            Price = UndiscountedPrice - Discount;
        }

        //public override void SetID(int id)
        //{
        //    Id = id;
        //}

        public override Accommodation.Accommodation Accommodation => Bungalow;
    }
}
