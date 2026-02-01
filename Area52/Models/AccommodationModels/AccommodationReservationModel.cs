using Core.Domain;
using Core.Domain.Accommodations.Models;
using Core.Domain.Accommodations.Models.Accommodation;
using System.ComponentModel.DataAnnotations;

namespace Area52.Models.AccommodationModels
{
    public class AccommodationReservationModel
    {
        [Required(ErrorMessage = "De startdatum is verplicht.")]
        [DataType(DataType.Date)]
        public DateOnly StartDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

        [Required(ErrorMessage = "De einddatum is verplicht.")]
        [DataType(DataType.Date)]
        
        public DateOnly EndDate { get; set; } = DateOnly.FromDateTime(DateTime.Today.AddDays(1));

        [Required(ErrorMessage = "Aantal personen is verplicht.")]
        [Range(1, int.MaxValue, ErrorMessage = "Het aantal personen moet groter zijn dan 0.")]
        public int Persons { get; set; }

        public AccommodationCustomerModel Customer { get; set; }

    }
}
