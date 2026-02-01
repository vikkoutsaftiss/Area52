using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestProject.Builders.Reservations;

namespace UnitTestProject.Tests.Discount
{
    public class ChaletDiscountTest
    {
        [Fact]
        public void CheckIfDiscountIsAppliedWhenChaletReservationIs7Nights()
        {
            var builder = new ChaletReservationBuilder()
                .AddDaysToEndDate(6)
                .WithMockedPrice(100)
                .WithDiscountCalculator(new BungalowChaletDiscount());

            //Act.
            var reservation = builder.Build();

            //Assert
            Assert.Equal(8, reservation.Discount);
        }

        [Fact]
        public void CheckIfDiscountIsAppliedWhenChaletReservationIs6Nights()
        {
            var builder = new ChaletReservationBuilder()
                .AddDaysToEndDate(5)
                .WithMockedPrice(100)
                .WithDiscountCalculator(new BungalowChaletDiscount());

            //Act.
            var reservation = builder.Build();

            //Assert
            Assert.Equal(0, reservation.Discount);
        }
    }


}
