using Core.Domain.Accommodations.Factory.ReservationFactory.ReservationFactory;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Accommodations.Models.Reservation;
using Core.Domain.Exceptions;
using Core.Domain.Shared;
using Core.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Services
{
    public class ReservationService : IReservationService
    {
        private readonly IRepository<AccommodationReservation> _repository;
        private readonly IAccommodationReservationFactory _factory;

        public ReservationService(IRepository<AccommodationReservation> repository, IAccommodationReservationFactory accommodationReservationFactory)
        {
            _repository = repository;
            _factory = accommodationReservationFactory;
        }

        public IEnumerable<AccommodationReservation> GetAllReservations()
        {
            var reservations = _repository.GetAll();

            return reservations;
        }

        public ReservationValidator<int> AddReservation(DateOnly startDate, DateOnly endDate, int personAmount, Accommodation accommodation, AccommodationCustomer customer)
        {
            var reservation = _factory.CreateReservation(startDate, endDate, personAmount, accommodation, customer);

            var errors = new List<string>();
            

            if (reservation.StartDate < DateOnly.FromDateTime(DateTime.Today))
            {
                errors.Add("De startdatum kan niet voor vandaag zijn.");
            }
            
            if (reservation.EndDate < reservation.StartDate)
            {
                errors.Add("De einddatum kan niet voor de startdatum zijn.");
            }

            if (reservation.PersonAmount > reservation.Accommodation.Capacity)
            {
                errors.Add("Het aantal personen mag de capaciteit van de accommodatie niet overschrijden");
            }

            var excistingReservations = GetAllReservations();

            bool isOverlapping = excistingReservations.Any(existing => reservation.StartDate < existing.EndDate && existing.StartDate < reservation.EndDate && existing.Accommodation.Id == reservation.Accommodation.Id);

            if (isOverlapping == true)
            {
                errors.Add("Deze datum is helaas bezet. Kies een andere datum.");
            }            

            if (errors.Any())
            {
                return ReservationValidator<int>.Failed(errors);
            }

            var res = _repository.Add(reservation);

            return ReservationValidator<int>.Successful(res.Id);
        }

        public AccommodationReservation GetReservationByID(int id)
        {
            var accommodation = _repository.GetById(id);

            return accommodation;
        }



        
    }
}
