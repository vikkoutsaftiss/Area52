using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Accommodations.Models.Reservation;
using Core.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Services
{
    public interface IReservationService
    {
        IEnumerable<AccommodationReservation> GetAllReservations();
        ReservationValidator<int> AddReservation(DateOnly startDate, DateOnly endDate, int personAmount, Accommodation accommodation, AccommodationCustomer customer);
        AccommodationReservation GetReservationByID(int id);
    }
}
