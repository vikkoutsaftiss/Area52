using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Calculators.PriceCalculator;
using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Helpers.AccommodationHelpers;

namespace Core.Domain.Accommodations.Models.Reservation
{
    public abstract class AccommodationReservation
    {
        public int Id { get; private set; }
        public DateOnly StartDate { get; private set; }
        public DateOnly EndDate { get; private set; }
        public int NightsAmount { get; private set; }
        public int PersonAmount { get; private set; }
        public AccommodationCustomer Customer { get; private set; }
        public abstract Accommodation.Accommodation Accommodation { get; }
        public decimal Price { get; protected set; }
        public decimal UndiscountedPrice { get; protected set; }
        public decimal Discount { get; protected set; }


        public AccommodationReservation(DateOnly startDate, DateOnly endDate, int personAmount, AccommodationCustomer customer)
        {
            StartDate = startDate;
            EndDate = endDate;
            PersonAmount = personAmount;
            Customer = customer;
            NightsAmount = NightsAmountCalculator.CalculateNights(StartDate, EndDate);
            
        }

        public AccommodationReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, AccommodationCustomer customer, decimal price, decimal undiscountedPrice, decimal discount)
        {
            Id = id;
            StartDate = startDate;
            EndDate = endDate;
            PersonAmount = personAmount;
            Customer = customer;
            Price = price;
            UndiscountedPrice = undiscountedPrice;
            Discount = discount;
        }


        protected abstract void CalculatePrice();

        public void SetID(int id)
        {
            Id = id;
        }
    }
}
