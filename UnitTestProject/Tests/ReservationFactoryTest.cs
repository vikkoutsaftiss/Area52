using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestProject.Builders;
using Core.Domain.Accommodations.Models;
using MySqlX.XDevAPI.Common;
using Core.Domain.Accommodations.Models.Reservation;
using Core.Domain.Accommodations.Factory.ReservationFactory;
using Core.Domain.Accommodations.Factory.ReservationFactory.ReservationFactory;
using UnitTestProject.Builders.Reservations;
using Core.Domain.Accommodations.Models.Accommodation;

namespace UnitTestProject.Tests
{
    public class ReservationFactoryTest
    {
        [Fact]
        public void BungalowReservationIsCreatedWithCreateBungalowReservationMethod()
        {
            //Arrange
            ReservationFactory factory = new ReservationFactory();

            var builder = new BungalowReservationBuilder();
            var reservation = builder.Build();

            //Act
            var result = factory.CreateReservation(reservation.StartDate, reservation.EndDate, reservation.PersonAmount, reservation.Accommodation, reservation.Customer);

            //Assert
            Assert.IsType<BungalowReservation>(result);
        }

        [Fact]
        public void ChaletReservationIsCreatedWithCreateChaletReservationMethod()
        {
            //Arrange
            ReservationFactory factory = new ReservationFactory();

            var builder = new ChaletReservationBuilder();
            var reservation = builder.Build();

            //Act
            var result = factory.CreateReservation(reservation.StartDate, reservation.EndDate, reservation.PersonAmount, reservation.Accommodation, reservation.Customer);

            //Assert
            Assert.IsType<ChaletReservation>(result);
        }

        [Fact]
        public void CampingSpotReservationIsCreatedWithCreateCampingSpotReservationMethod()
        {
            //Arrange
            ReservationFactory factory = new ReservationFactory();

            var builder = new CampingspotReservationBuilder();
            var reservation = builder.Build();

            //Act
            
            var result = factory.CreateReservation(reservation.StartDate, reservation.EndDate, reservation.PersonAmount, reservation.Accommodation, reservation.Customer);

            //Assert
            Assert.IsType<CampingspotReservation>(result);
        }
    }
}
