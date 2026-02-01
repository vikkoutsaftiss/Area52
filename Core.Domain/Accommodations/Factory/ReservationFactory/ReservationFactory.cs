using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Calculators.EnergyCostCalculator;
using Core.Domain.Accommodations.Calculators.PersonNightCalculator;
using Core.Domain.Accommodations.Calculators.PriceCalculator;
using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Accommodations.Models.Reservation;

using Core.Domain.Helpers.AccommodationHelpers;

namespace Core.Domain.Accommodations.Factory.ReservationFactory.ReservationFactory
{
    public class ReservationFactory : IAccommodationReservationFactory
    {
        public AccommodationReservation CreateReservation(DateOnly startDate,  DateOnly endDate, int personAmount, Accommodation accommodation, AccommodationCustomer customer)
        {
            return accommodation switch
            {
                Bungalow bungalow => CreateBungalowReservation(startDate, endDate, personAmount, bungalow, customer),
                Chalet chalet => CreateChaletReservation(startDate, endDate, personAmount, chalet, customer),
                CampingSpot campingSpot => CreateCampingSpotReservation(startDate, endDate, personAmount, campingSpot, customer)
            };
        }

        public AccommodationReservation CreateReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Accommodation accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount)
        {
            return accommodation switch
            {
                Bungalow bungalow => CreateBungalowReservation(id, startDate, endDate, personAmount, bungalow, customer, finalPrice, grossPrice, discount),
                Chalet chalet => CreateChaletReservation(id, startDate, endDate, personAmount, chalet, customer, finalPrice, grossPrice, discount),
                CampingSpot campingSpot => CreateCampingSpotReservation(id, startDate, endDate, personAmount, campingSpot, customer, finalPrice, grossPrice, discount)
            };
        }

        public AccommodationReservation CreateBungalowReservation(DateOnly startDate, DateOnly endDate, int personAmount, Bungalow bungalow, AccommodationCustomer customer)
        {
            var priceCalculator = new PriceAmountNightCalculator();
            var bungalowDiscount = new BungalowChaletDiscount();
            var bungalowCleaningCost = new BungalowCleaningCost();

            return new BungalowReservation(
                startDate,
                endDate,
                personAmount,
                bungalow,
                customer,
                priceCalculator,
                bungalowDiscount,
                bungalowCleaningCost
                );
        }

        public AccommodationReservation CreateBungalowReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Bungalow accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount)
        {
            return new BungalowReservation(
                id, 
                startDate, 
                endDate, 
                personAmount, 
                accommodation, 
                customer, 
                finalPrice, 
                grossPrice, 
                discount);
        }

        public AccommodationReservation CreateChaletReservation(DateOnly startDate, DateOnly endDate, int personAmount, Chalet chalet, AccommodationCustomer customer)
        {
            var priceCalculator = new PriceAmountNightCalculator();
            var chaletDiscount = new BungalowChaletDiscount();
            var chaletEnergyCost = new ChaletEnergyCost();

            

            return new ChaletReservation(
                startDate,
                endDate,
                personAmount,
                chalet,
                customer,
                priceCalculator,
                chaletDiscount,
                chaletEnergyCost
                );
        }

        public AccommodationReservation CreateChaletReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Chalet accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount)
        {
            return new ChaletReservation(
                id, 
                startDate, 
                endDate, 
                personAmount, 
                accommodation, 
                customer, 
                finalPrice, 
                grossPrice,
                discount);
        }

        public AccommodationReservation CreateCampingSpotReservation(DateOnly startDate, DateOnly endDate, int personAmount, CampingSpot campingSpot, AccommodationCustomer customer)
        {
            var priceCalculator = new PriceAmountNightCalculator();
            var campingspotDiscount = new CampingSpotDiscount();
            var personNightCost = new CampingspotNightCostPerPerson();

            return new CampingspotReservation(
                startDate,
                endDate,
                personAmount,
                campingSpot,
                customer,
                priceCalculator,
                campingspotDiscount,
                personNightCost
                );
        }

        public AccommodationReservation CreateCampingSpotReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, CampingSpot accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount)
        {
            return new CampingspotReservation(
                id, 
                startDate, 
                endDate, 
                personAmount, 
                accommodation, 
                customer, 
                finalPrice, 
                grossPrice, 
                discount);
        }
    }
}
