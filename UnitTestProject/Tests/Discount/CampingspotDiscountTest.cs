using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Calculators.PersonNightCalculator;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using UnitTestProject.Builders.Reservations;
using UnitTestProject.Mock;

namespace UnitTestProject.Tests.Discount
{
    public class CampingspotDiscountTest
    {
        [Theory]
        [InlineData(3)]
        [InlineData(4)] //keuze 3 en 4 omdat de builder automatisch 1 nacht aanmaakt.
        public void CheckIfDiscountIsAppliedWhenCampingspotReservationIs4NightsOrMore(int data)
        {
            //Arrange
            var builder = new CampingspotReservationBuilder()
                .AddDaysToEndDate(data)
                .WithPersonNightCalculator(new PersonNightMock(120))
                .WithDiscountCalculator(new CampingSpotDiscount());

            //Act
            var reservation = builder.Build();

            //Assert
            Assert.Equal(90, reservation.Price);
        }

        [Theory]
        [InlineData(1)]
        [InlineData(2)]
        public void CheckIfDiscountIsNotAppliedWhenCampingspotReservationIs3NightsOrLess(int data)
        {
            //Arrange
            var builder = new CampingspotReservationBuilder()
                .AddDaysToEndDate(data)
                .WithPersonNightCalculator(new PersonNightMock(90))
                .WithDiscountCalculator(new CampingSpotDiscount());

            //Act
            var reservation = builder.Build();

            //Assert
            Assert.Equal(90, reservation.Price);
        }
    }
}
