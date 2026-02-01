using Core.Domain.Accommodations.Factory;
using Core.Domain.Accommodations.Models.Reservation;
using Core.Domain.Services;
using Core.Domain.Shared;
using Infrastructure.DataAccess;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Area52.Pages.Accommodations
{
    public class AccommodationReservationSummaryModel : PageModel
    {
        private readonly IReservationService _reservationService;
        public AccommodationReservation AccommodationReservation { get; set; }
        public AccommodationReservationSummaryModel(IReservationService reservationService)
        {
            _reservationService = reservationService;
        }

        public void OnGet(int id)
        {
            AccommodationReservation = _reservationService.GetReservationByID(id);
        }
    }
}
