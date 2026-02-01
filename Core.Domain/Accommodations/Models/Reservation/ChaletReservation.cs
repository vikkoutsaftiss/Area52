using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Calculators.EnergyCostCalculator;
using Core.Domain.Accommodations.Calculators.PriceCalculator;
using Core.Domain.Accommodations.Models.Accommodation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Models.Reservation
{
    public class ChaletReservation : AccommodationReservation
    {
        private readonly IPriceCalculator _priceCalculator;
        private readonly IDiscountCalculator _discountCalculator;
        private readonly IEnergyCostCalculator _energyCostCalculator;

        public Chalet Chalet { get; private set; }

        public ChaletReservation(DateOnly startDate, DateOnly endDate, int personAmount, Chalet chalet, AccommodationCustomer customer, IPriceCalculator priceCalculator, IDiscountCalculator discountCalculator, IEnergyCostCalculator energyCostCalculator)
            : base(startDate, endDate, personAmount, customer)
        {
            _priceCalculator = priceCalculator;
            _discountCalculator = discountCalculator;
            _energyCostCalculator = energyCostCalculator;
            Chalet = chalet;
            CalculatePrice();
        }

        public ChaletReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Chalet chalet, AccommodationCustomer customer, decimal price, decimal undiscountedPrice, decimal discount)
            : base(id, startDate, endDate, personAmount, customer, price, undiscountedPrice, discount)
        {
            Chalet = chalet;
        }

        protected override void CalculatePrice()
        {
            decimal price = _priceCalculator.Calculate(Chalet.BasePrice, NightsAmount);

            UndiscountedPrice = price + _energyCostCalculator.CalculateEnergyCost(price, NightsAmount, Chalet.EnergyCost);

            Discount = _discountCalculator.CalculateDiscount(UndiscountedPrice, Chalet, NightsAmount);

            Price = UndiscountedPrice - Discount;
        }

        public override Accommodation.Accommodation Accommodation => Chalet;

    }
}