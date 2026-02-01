using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Calculators.PriceCalculator;
using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Accommodations.Models.Reservation;
using Core.Domain.Helpers.AccommodationHelpers;
using Org.BouncyCastle.Asn1.Mozilla;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestProject.Mock;

namespace UnitTestProject.Builders.Reservations
{
    internal class BungalowReservationBuilder
    {
        private int _id = 1;
        private DateOnly _startDate = DateOnly.FromDateTime(DateTime.Today);
        private DateOnly _endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(1));
        private int _personAmount = 3;
        private AccommodationCustomer _customer;
        private Bungalow _bungalow = new BungalowBuilder().Build();
        private IPriceCalculator _priceCalculator = new PriceMock();
        private IDiscountCalculator _discountCalculator = new DiscountMock();
        private ICleaningCostCalculator _cleaningCostCalculator = new CleaningCostMock();
       

        public BungalowReservationBuilder()
        {
            _customer = new AccommodationCustomer("Henk", "henk@henk.nl", "0612345678");            
        }

        public BungalowReservationBuilder AddDaysToStartDate(int amount)
        {
            _startDate = DateOnly.FromDateTime(DateTime.Today.AddDays(amount));
            return this;
        }

        public BungalowReservationBuilder AddDaysToEndDate(int amount)
        {
            _endDate = DateOnly.FromDateTime(DateTime.Today.AddDays(amount + 1));
            return this;
        }

        public BungalowReservationBuilder WithPersons(int amount)
        {
            _personAmount = amount;
            return this;
        }

        public BungalowReservationBuilder WithBungalow(Bungalow bungalow)
        {
            _bungalow = bungalow;
            return this;
        }

        public BungalowReservationBuilder WithPriceCalculator(IPriceCalculator priceCalculator)
        {
            _priceCalculator = priceCalculator;
            return this;
        }

        public BungalowReservationBuilder WithDiscountCalculator(IDiscountCalculator discountCalculator)
        {
            _discountCalculator = discountCalculator;
            return this;
        }

        public BungalowReservationBuilder WithCleaningCostCalculator(ICleaningCostCalculator cleaningCostCalculator)
        {
            _cleaningCostCalculator = cleaningCostCalculator;
            return this;
        }

        public BungalowReservationBuilder WithMockedPrice(decimal price)
        {
            _priceCalculator = new PriceMock(price);
            return this;
        }

        public BungalowReservationBuilder WithMockedDiscount(decimal discount)
        {
            _discountCalculator = new DiscountMock(discount);
            return this;
        }

        public BungalowReservation Build()
        {
            return new BungalowReservation(_startDate, _endDate, _personAmount, _bungalow, _customer, _priceCalculator, _discountCalculator, _cleaningCostCalculator);
        }    
        
    }
}
