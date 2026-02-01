using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Calculators.EnergyCostCalculator;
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
    internal class ChaletReservationBuilder
    {
        private int _id = 1;
        private DateOnly _startDate = DateOnly.FromDateTime(DateTime.Today);
        private DateOnly _endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        private int _personAmount = 3;
        private AccommodationCustomer _customer;
        private Chalet _chalet = new ChaletBuilder().Build();
        private IPriceCalculator _priceCalculator = new PriceMock();
        private IDiscountCalculator _discountCalculator = new DiscountMock();
        private IEnergyCostCalculator _energyCostCalculator = new EnergyCostMock();

        public ChaletReservationBuilder()
        {
            _customer = new AccommodationCustomer("Henk", "henk@henk.nl", "0612345678");
        }

        public ChaletReservationBuilder AddDaysToStartDate(int amount)
        {
            _startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(amount));
            return this;
        }

        public ChaletReservationBuilder AddDaysToEndDate(int amount)
        {
            _endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(amount + 1));
            return this;
        }

        public ChaletReservationBuilder WithPersons(int amount)
        {
            _personAmount = amount;
            return this;
        }

        public ChaletReservationBuilder WithBungalow(Chalet chalet)
        {
            _chalet = chalet;
            return this;
        }

        public ChaletReservationBuilder WithPriceCalculator(IPriceCalculator priceCalculator)
        {
            _priceCalculator = priceCalculator;
            return this;
        }

        public ChaletReservationBuilder WithDiscountCalculator(IDiscountCalculator discountCalculator)
        {
            _discountCalculator = discountCalculator;
            return this;
        }

        public ChaletReservationBuilder WithEnergyCostCalculator(IEnergyCostCalculator energyCostCalculator)
        {
            _energyCostCalculator = energyCostCalculator;
            return this;
        }

        public ChaletReservationBuilder WithMockedPrice(decimal price)
        {
            _priceCalculator = new PriceMock(price);
            return this;
        }

        public ChaletReservationBuilder WithMockedDiscount(decimal discount)
        {
            _discountCalculator = new DiscountMock(discount);
            return this;
        }

        public ChaletReservationBuilder WithMockedEnergyCost(decimal energyCost)
        {
            _energyCostCalculator = new EnergyCostMock(energyCost);
            return this;
        }

        public ChaletReservation Build()
        {
            return new ChaletReservation(_startDate, _endDate, _personAmount, _chalet, _customer, _priceCalculator, _discountCalculator, _energyCostCalculator);
        }
    }
}
