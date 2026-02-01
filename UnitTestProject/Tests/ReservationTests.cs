using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Calculators.PersonNightCalculator;
using Core.Domain.Accommodations.Calculators.PriceCalculator;
using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;
using Core.Domain.Accommodations.Factory;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Accommodations.Models.Reservation;
using UnitTestProject.Builders;
using UnitTestProject.Builders.Reservations;
using UnitTestProject.Mock;

namespace UnitTestProject.Tests
{
    public class ReservationTests
    {
        [Fact]
        public void CheckIfInterfacesAreCoupledWhenInstantiatingBungalowReservation()
        {
            //Arrange

            var builder = new BungalowReservationBuilder()
                .WithPriceCalculator(new PriceMock(0))
                .WithCleaningCostCalculator(new CleaningCostMock(0))
                .WithDiscountCalculator(new DiscountMock(0));

            //Act
            var reservation = builder.Build(); 

            //Assert

            Assert.Equal(0, reservation.Price);
        }

        [Fact]
        public void CheckIfFinalPriceIsCorrectAfterInstantiatingABungalowReservation()
        {
            //Arrange
            decimal basePrice = 800;
            decimal discount = 200;
            decimal cleaning = 40;
            var expectedTotal = basePrice - discount + cleaning;

            var builder = new BungalowReservationBuilder()
                .WithMockedPrice(basePrice)
                .WithMockedDiscount(discount)
                .WithCleaningCostCalculator(new CleaningCostMock(cleaning));

            //Act
            var reservation = builder.Build();

            //Assert

            Assert.Equal(expectedTotal, reservation.Price);

            Assert.Equal(basePrice + cleaning, reservation.UndiscountedPrice);

            Assert.Equal(discount, reservation.Discount);
        }

        [Fact]
        public void CheckIfInterfacesAreCoupledWhenInstantiatingCampingspotReservation()
        {
            //Arrange

            var builder = new CampingspotReservationBuilder()
                .WithPriceCalculator(new PriceMock(0))
                .WithPersonNightCalculator(new PersonNightMock(0))
                .WithDiscountCalculator(new DiscountMock(0));

            //Act
            var reservation = builder.Build();

            //Assert

            Assert.Equal(0, reservation.Price);
        }

        [Fact]
        public void CheckIfFinalPriceIsCorrectAfterInstantiatingACampingspotReservation()
        {
            //Arrange
            decimal basePrice = 160;
            decimal discount = 40;
            int personAmount = 3;
            var expectedTotal = (basePrice * personAmount) - discount;

            var builder = new CampingspotReservationBuilder()
                .WithMockedPrice(basePrice)
                .WithMockedDiscount(discount)
                .WithPersonNightCalculator(new CampingspotNightCostPerPerson());

            //Act
            var reservation = builder.Build();

            //Assert

            Assert.Equal(expectedTotal, reservation.Price);

            Assert.Equal(basePrice * personAmount, reservation.UndiscountedPrice);

            Assert.Equal(discount, reservation.Discount);
        }

        [Fact]
        public void CheckIfInterfacesAreCoupledWhenInstantiatingChaletReservation()
        {
            //Arrange

            var builder = new ChaletReservationBuilder()
                .WithMockedPrice(0)
                .WithMockedEnergyCost(0)
                .WithMockedDiscount(0);

            //Act
            var reservation = builder.Build();

            //Assert

            Assert.Equal(0, reservation.Price);
        }

        [Fact]
        public void CheckIfFinalPriceIsCorrectAfterInstantiatingAChaletReservation()
        {
            //Arrange
            decimal basePrice = 800;
            decimal discount = 100;
            decimal energyCost = 50;
            var expectedTotal = basePrice + energyCost - discount;

            var builder = new ChaletReservationBuilder()
                .WithMockedPrice(basePrice)
                .WithMockedDiscount(discount)
                .WithMockedEnergyCost(energyCost);

            //Act
            var reservation = builder.Build();

            //Assert

            Assert.Equal(expectedTotal, reservation.Price);

            Assert.Equal(basePrice + energyCost, reservation.UndiscountedPrice);

            Assert.Equal(discount, reservation.Discount);
        }
    }
}
