using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Calculators.PersonNightCalculator;
using Core.Domain.Accommodations.Calculators.PriceCalculator;
using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Accommodations.Models.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestProject.Mock;

namespace UnitTestProject.Builders.Reservations
{
    internal class CampingspotReservationBuilder
    {
        private int _id = 1;
        private DateOnly _startDate = DateOnly.FromDateTime(DateTime.Today);
        private DateOnly _endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        private int _personAmount = 3;
        private AccommodationCustomer _customer;
        private CampingSpot _campingSpot = new CampingspotBuilder().Build();
        private IPriceCalculator _priceCalculator = new PriceMock();
        private IDiscountCalculator _discountCalculator = new DiscountMock();
        private IPersonNightCalculator _personNightCalculator = new PersonNightMock();


        public CampingspotReservationBuilder()
        {
            _customer = new AccommodationCustomer("Henk", "henk@henk.nl", "0612345678");
        }

        public CampingspotReservationBuilder AddDaysToStartDate(int amount)
        {
            _startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(amount));
            return this;
        }

        public CampingspotReservationBuilder AddDaysToEndDate(int amount)
        {
            _endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(amount + 1));
            return this;
        }

        public CampingspotReservationBuilder WithPersons(int amount)
        {
            _personAmount = amount;
            return this;
        }

        public CampingspotReservationBuilder WithCampingSpot(CampingSpot campingSpot)
        {
            _campingSpot = campingSpot;
            return this;
        }

        public CampingspotReservationBuilder WithPriceCalculator(IPriceCalculator priceCalculator)
        {
            _priceCalculator = priceCalculator;
            return this;
        }

        public CampingspotReservationBuilder WithDiscountCalculator(IDiscountCalculator discountCalculator)
        {
            _discountCalculator = discountCalculator;
            return this;
        }

        public CampingspotReservationBuilder WithPersonNightCalculator(IPersonNightCalculator personNightCalculator)
        {
            _personNightCalculator = personNightCalculator;
            return this;
        }

        public CampingspotReservationBuilder WithMockedPrice(decimal price)
        {
            _priceCalculator = new PriceMock(price);
            return this;
        }

        public CampingspotReservationBuilder WithMockedDiscount(decimal discount)
        {
            _discountCalculator = new DiscountMock(discount);
            return this;
        }

        public CampingspotReservation Build()
        {
            return new CampingspotReservation(_startDate, _endDate, _personAmount, _campingSpot, _customer, _priceCalculator, _discountCalculator, _personNightCalculator);
        }
    }
}
