using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestProject.Builders.Reservations;
using UnitTestProject.Mock;

namespace UnitTestProject.Tests
{
    public class CleaningCostTest
    {
        [Theory]
        [InlineData(5)]
        [InlineData(6)]
        public void MultiplierIs1point4_WhenPersonAmountIs5OrMore(int data)
        {
            // Arrange
            var builder = new BungalowReservationBuilder()
                .WithPersons(data)
                .WithCleaningCostCalculator(new BungalowCleaningCost());

            //Act
            var reservation = builder.Build();

            //Assert
            Assert.Equal(56, reservation.UndiscountedPrice);
        }

        [Fact]
        public void MultiplierIs1_WhenPersonAmountIs1()
        {
            //Arrange
            var builder = new BungalowReservationBuilder()
                .WithPersons(1)
                .WithCleaningCostCalculator(new BungalowCleaningCost());

            //Act
            var reservation = builder.Build();

            //Assert
            Assert.Equal(40, reservation.UndiscountedPrice);            
        }
    }
}
