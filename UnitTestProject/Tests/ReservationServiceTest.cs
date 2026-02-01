using Core.Domain.Accommodations.Models.Reservation;
using Core.Domain.Services;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using UnitTestProject.Builders;
using UnitTestProject.Builders.Reservations;
using UnitTestProject.Mock;

namespace UnitTestProject.Tests
{
    public class ReservationServiceTest
    {
        [Fact]
        public void ReturnResultString_Overlap_WhenDatesOverlap()
        {
            //Arrange
            List<AccommodationReservation> reservations = new List<AccommodationReservation>();
            var acBuilder = new BungalowBuilder();
            var bungalow = acBuilder.Build();
            var builder1 = new BungalowReservationBuilder().WithBungalow(bungalow);
            var builder2 = new BungalowReservationBuilder().WithBungalow(bungalow);
            

            //Act
            var reservation1 = builder1.Build();
            var reservation2 = builder2.Build();
            
            reservations.Add(reservation1);
            var factoryMock = new FactoryMock(reservation2);
            var repositoryMock = new ReservationRepositoryMock(reservations);
            var service = new ReservationService(repositoryMock, factoryMock);

            var result = service.AddReservation(reservation2.StartDate, reservation2.EndDate, reservation2.PersonAmount, reservation2.Accommodation, reservation2.Customer);

            //Assert
            Assert.True(result.Messages.Any(m => m.Contains("Deze datum is helaas bezet. Kies een andere datum.")));

        }

        [Fact]
        public void ReturnSuccessWhenReservationIsPossible()
        {
            //Arrange
            List<AccommodationReservation> reservations = new List<AccommodationReservation>();
            var acBuilder1 = new BungalowBuilder();
            var bungalow = acBuilder1.Build();
            var builder1 = new BungalowReservationBuilder().WithBungalow(bungalow).AddDaysToStartDate(1).AddDaysToEndDate(1);
            var builder2 = new BungalowReservationBuilder().WithBungalow(bungalow);


            //Act
            var reservation1 = builder1.Build();
            var reservation2 = builder2.Build();
            
            reservations.Add(reservation1);
            var factoryMock = new FactoryMock(reservation2);
            var repositoryMock = new ReservationRepositoryMock(reservations);
            var service = new ReservationService(repositoryMock, factoryMock);

            var result = service.AddReservation(reservation2.StartDate, reservation2.EndDate, reservation2.PersonAmount, reservation2.Accommodation, reservation2.Customer);

            //Assert
            Assert.True(result.Success);

        }

        [Fact]
        public void ReturnResultString_EndBeforeStart_WhenEndDateIsBeforeStartDate()
        {
            //Arrange
            List<AccommodationReservation> reservations = new List<AccommodationReservation>();
            var acBuilder1 = new BungalowBuilder();
            var bungalow = acBuilder1.Build();
            var builder1 = new BungalowReservationBuilder().WithBungalow(bungalow);
            var builder2 = new BungalowReservationBuilder().AddDaysToStartDate(100).AddDaysToEndDate(90);


            //Act
            var reservation1 = builder1.Build();
            var reservation2 = builder2.Build();

            reservations.Add(reservation1);
            var factoryMock = new FactoryMock(reservation2);
            var repositoryMock = new ReservationRepositoryMock(reservations);
            var service = new ReservationService(repositoryMock, factoryMock);

            var result = service.AddReservation(reservation2.StartDate, reservation2.EndDate, reservation2.PersonAmount, reservation2.Accommodation, reservation2.Customer);

            //Assert
            Assert.True(result.Messages.Any(m => m.Contains("De einddatum kan niet voor de startdatum zijn.")));

        }

        [Fact]
        public void ReturnResultString_StartDateBeforeToday_WhenStartDateIsBeforeToday()
        {
            //Arrange
            List<AccommodationReservation> reservations = new List<AccommodationReservation>();
            var acBuilder1 = new BungalowBuilder();
            var bungalow = acBuilder1.Build();
            var builder1 = new BungalowReservationBuilder().WithBungalow(bungalow);
            var builder2 = new BungalowReservationBuilder().AddDaysToStartDate(-1);


            //Act
            var reservation1 = builder1.Build();
            var reservation2 = builder2.Build();

            reservations.Add(reservation1);
            var factoryMock = new FactoryMock(reservation2);
            var repositoryMock = new ReservationRepositoryMock(reservations);
            var service = new ReservationService(repositoryMock, factoryMock);

            var result = service.AddReservation(reservation2.StartDate, reservation2.EndDate, reservation2.PersonAmount, reservation2.Accommodation, reservation2.Customer);

            //Assert
            Assert.True(result.Messages.Any(m => m.Contains("De startdatum kan niet voor vandaag zijn.")));

        }
    }
}
