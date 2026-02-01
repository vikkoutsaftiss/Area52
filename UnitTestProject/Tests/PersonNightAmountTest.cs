using Core.Domain.Accommodations.Calculators.PersonNightCalculator;
using Core.Domain.Accommodations.Calculators.PriceCalculator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestProject.Builders;
using UnitTestProject.Builders.Reservations;

namespace UnitTestProject.Tests
{
    public class PersonNightAmountTest
    {
        [Fact]
        public void FinalPriceIsEqualToBasePriceTimesPersonAmountTest()
        {
            //Arrange
            var builder = new CampingspotReservationBuilder()
                .WithPersons(4)
                .WithMockedPrice(30)
                .WithPersonNightCalculator(new CampingspotNightCostPerPerson());

            //Act
            var reservation = builder.Build();

            //Assert
            Assert.Equal(120, reservation.UndiscountedPrice);
        }
    }
}
