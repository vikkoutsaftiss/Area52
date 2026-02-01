using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Calculators.PersonNightCalculator;
using Core.Domain.Accommodations.Calculators.PriceCalculator;
using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;
using Core.Domain.Accommodations.Models.Accommodation;

namespace Core.Domain.Accommodations.Models.Reservation
{
    public class CampingspotReservation : AccommodationReservation
    {
        private readonly IPriceCalculator _priceCalculator;
        private readonly IDiscountCalculator _discountCalculator;
        private readonly IPersonNightCalculator _personNightCalculator;

        public CampingSpot CampingSpot { get; private set; }

        public CampingspotReservation(DateOnly startDate, DateOnly endDate, int personAmount, CampingSpot campingSpot, AccommodationCustomer customer, IPriceCalculator priceCalculator, IDiscountCalculator discountCalculator, IPersonNightCalculator personNightCalculator) 
            : base(startDate, endDate, personAmount, customer)
        {
            _priceCalculator = priceCalculator;
            _discountCalculator = discountCalculator;
            _personNightCalculator = personNightCalculator;
            CampingSpot = campingSpot;
            CalculatePrice();
        }

        public CampingspotReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, CampingSpot campingSpot, AccommodationCustomer customer, decimal price, decimal undiscountedPrice, decimal discount)
            : base(id, startDate, endDate, personAmount, customer, price, undiscountedPrice, discount)
        {
            CampingSpot = campingSpot;
        }

        protected override void CalculatePrice()
        {
            decimal price = _priceCalculator.Calculate(CampingSpot.BasePrice, NightsAmount);     
            
            UndiscountedPrice = _personNightCalculator.CalculateNightPersonCost(price, PersonAmount);

            Discount = _discountCalculator.CalculateDiscount(UndiscountedPrice, CampingSpot, NightsAmount);

            Price = UndiscountedPrice - Discount;
        }        

        public override Accommodation.Accommodation Accommodation => CampingSpot;
    }
}