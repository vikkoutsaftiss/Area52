using Core.Domain.Accommodations.Models.Reservation;
using Core.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UnitTestProject.Mock
{
    internal class ReservationRepositoryMock : IRepository<AccommodationReservation>
    {
        public List<AccommodationReservation> MockData { get; set; } = new List<AccommodationReservation>();
        public AccommodationReservation InsertedReservation { get; set; }

        public ReservationRepositoryMock(List<AccommodationReservation> reservations)
        {
            MockData = reservations;
        }

        public AccommodationReservation Add(AccommodationReservation entity)
        {
            InsertedReservation = entity;
            return InsertedReservation;
        }

        public void Delete(int id)
        {
            throw new NotImplementedException();
        }

        public IEnumerable<AccommodationReservation> GetAll()
        {
            return MockData.ToList();
        }

        public AccommodationReservation GetById(int id)
        {
            throw new NotImplementedException();
        }

        public void Update(AccommodationReservation entity)
        {
            throw new NotImplementedException();
        }
    }
}
