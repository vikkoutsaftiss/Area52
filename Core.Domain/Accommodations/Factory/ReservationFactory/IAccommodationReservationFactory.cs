using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Accommodations.Models.Reservation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Factory.ReservationFactory.ReservationFactory
{
    public interface IAccommodationReservationFactory
    {
        AccommodationReservation CreateReservation(DateOnly startDate, DateOnly endDate, int personAmount, Accommodation accommodation, AccommodationCustomer customer);
        AccommodationReservation CreateReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Accommodation accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount);

        AccommodationReservation CreateBungalowReservation(DateOnly startDate, DateOnly endDate, int personAmount, Bungalow bungalow, AccommodationCustomer customer);
        AccommodationReservation CreateBungalowReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Bungalow accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount);

        AccommodationReservation CreateChaletReservation(DateOnly startDate, DateOnly endDate, int personAmount, Chalet chalet, AccommodationCustomer customer);
        AccommodationReservation CreateChaletReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, Chalet accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount);

        AccommodationReservation CreateCampingSpotReservation(DateOnly startDate, DateOnly endDate, int personAmount, CampingSpot campingSpot, AccommodationCustomer customer);
        AccommodationReservation CreateCampingSpotReservation(int id, DateOnly startDate, DateOnly endDate, int personAmount, CampingSpot accommodation, AccommodationCustomer customer, decimal finalPrice, decimal grossPrice, decimal discount);

    }
}
