using Area52.Helpers.Mappers.AccommodationMappers;
using Area52.Models.AccommodationModels;
using Core.Domain.Accommodations.Models;
using Core.Domain.Exceptions;
using Core.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Area52.Pages.Accommodations
{
    public class AddAccommodationModel : PageModel
    {
        private readonly IAccommodationService _service;


        public AddAccommodationModel(IAccommodationService accommodationService)
        {
            _service = accommodationService;
        }

        [BindProperty]
        public AccommodationModel Accommodation { get; set; }
        public List<AccommodationType> Types { get; set; }
        public string Message { get; set; }


        public void OnGet()
        {
            Types = Enum.GetValues(typeof(AccommodationType)).Cast<AccommodationType>().ToList();
        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                Types = Enum.GetValues(typeof(AccommodationType)).Cast<AccommodationType>().ToList();
                return Page();
            }

            var result = _service.AddAccommodation(Accommodation.MapToDomain());

            if (!result.Success)
            {
                ModelState.AddModelError(string.Empty, result.Message);
                return Page();
            }

            Message = "De accommodatie is succesvol toegevoegd!";

            return Page();


        }
    }
}
