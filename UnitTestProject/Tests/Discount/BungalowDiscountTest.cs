using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using UnitTestProject.Builders.Reservations;
using UnitTestProject.Mock;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core.Domain.Accommodations.Calculators.DiscountCalculator;

namespace UnitTestProject.Tests.Discount
{
    public class BungalowDiscountTest
    {
        [Fact]
        public void CheckIfDiscountIsAppliedWhenBungalowReservationIs7Nights()
        {
            //Arrange
            var builder = new BungalowReservationBuilder()
                .AddDaysToEndDate(6)
                .WithMockedPrice(100)
                .WithDiscountCalculator(new BungalowChaletDiscount());

            //Act.
            var reservation = builder.Build();

            //Assert
            Assert.Equal(8, reservation.Discount);

        }

        [Fact]
        public void CheckIfDiscountIsNotAppliedWhenBungalowReservationIs6Nights()
        {
            //Arrange
            var builder = new BungalowReservationBuilder()
                .AddDaysToEndDate(5)
                .WithMockedPrice(100)
                .WithDiscountCalculator(new BungalowChaletDiscount());

            //Act
            var reservation = builder.Build();

            //Assert
            Assert.Equal(0, reservation.Discount);

        }
    }
}
