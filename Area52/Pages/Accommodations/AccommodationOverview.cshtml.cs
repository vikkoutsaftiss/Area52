using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Exceptions;
using Core.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Data;

namespace Area52.Pages.Accommodations
{
    public class AccommodationsModel : PageModel
    {
        private readonly IAccommodationService _accommodationService;
        public List<Accommodation> Accommodations { get; set; }


        public AccommodationsModel(IAccommodationService accommodationService)
        {
            _accommodationService = accommodationService;
        }


        public void OnGet()
        {
            try
            {
                Accommodations = _accommodationService.GetAccommodations();
            }
            catch (DatabaseException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                Accommodations = new List<Accommodation> { };
            }   

        }
    }
}
