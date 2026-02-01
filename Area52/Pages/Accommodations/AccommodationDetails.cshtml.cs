using Area52.Helpers.Mappers.AccommodationMappers;
using Area52.Models.AccommodationModels;
using Core.Domain;
using Core.Domain.Accommodations;
using Core.Domain.Accommodations.Calculators.DiscountCalculator;
using Core.Domain.Accommodations.Factory.ReservationFactory.ReservationFactory;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Reservation;
using Core.Domain.Exceptions;
using Core.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;


namespace Area52.Pages.Accommodations
{
    public class AccommodationDetailsModel : PageModel
    {
        private readonly IAccommodationService _accommodationService;
        private readonly IReservationService _reservationService;
        private readonly ICustomerService _customerService;

        [BindProperty]
        public AccommodationReservationModel Reservation { get; set; }

        public AccommodationModel Accommodation { get; set; }        

        public AccommodationDetailsModel(IAccommodationService accommodationService, IReservationService reservationService, ICustomerService customerService)
        {
            _accommodationService = accommodationService;
            _reservationService = reservationService;
            _customerService = customerService;
        }

        public IActionResult OnGet(int id)
        {
            
            Reservation = new AccommodationReservationModel()
            {
                Customer = new AccommodationCustomerModel()
            };

            Accommodation = _accommodationService.GetAccommodationByID(id).MapToViewModel();

            return Page();
        }

        public IActionResult OnPost(int id)
        {
            Accommodation = _accommodationService.GetAccommodationByID(id).MapToViewModel();
            if (!ModelState.IsValid)
            {                
                return Page();
            }

            var accommodation = _accommodationService.GetAccommodationByID(id);

            var customer = Reservation.Customer.MapToDomain();
            _customerService.AddAccommodationCustomer(customer);

            var result = _reservationService.AddReservation(Reservation.StartDate, Reservation.EndDate, Reservation.Persons, accommodation, customer);

            if (!result.Success)
            {
                foreach (string error in result.Messages)
                {
                    ModelState.AddModelError(string.Empty, error);                   
                }
                return Page();
            }

            int reservationId = result.Value;
            return RedirectToPage("AccommodationReservationSummary", new { id = reservationId });            
        }
    }
}
