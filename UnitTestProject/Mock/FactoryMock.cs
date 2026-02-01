using Core.Domain.Accommodations.Factory.ReservationFactory.ReservationFactory;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Accommodations.Models.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject.Mock
{
    internal class FactoryMock : IAccommodationReservationFactory
    {
        private readonly AccommodationReservation _mockedReservation;

        public FactoryMock(AccommodationReservation accommodationReservation)
        {
            _mockedReservation = accommodationReservation;
        }

        public AccommodationReservation CreateBungalowReservation(DateOnly startDate, DateOnly endDate, int personAmount, Bungalow bungalow, AccommodationCustomer customer)
        {
            throw new NotImplementedException();
        }

        public AccommodationReservation CreateBungalowReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Bungalow accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount)
        {
            throw new NotImplementedException();
        }

        public AccommodationReservation CreateCampingSpotReservation(DateOnly startDate, DateOnly endDate, int personAmount, CampingSpot campingSpot, AccommodationCustomer customer)
        {
            throw new NotImplementedException();
        }

        public AccommodationReservation CreateCampingSpotReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, CampingSpot accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount)
        {
            throw new NotImplementedException();
        }

        public AccommodationReservation CreateChaletReservation(DateOnly startDate, DateOnly endDate, int personAmount, Chalet chalet, AccommodationCustomer customer)
        {
            throw new NotImplementedException();
        }

        public AccommodationReservation CreateChaletReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Chalet accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount)
        {
            throw new NotImplementedException();
        }

        public AccommodationReservation CreateReservation(DateOnly startDate, DateOnly endDate, int personAmount, Accommodation accommodation, AccommodationCustomer customer)
        {
            return _mockedReservation;
        }

        public AccommodationReservation CreateReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Accommodation accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount)
        {
            throw new NotImplementedException();
        }
    }
}
