using System.ComponentModel.DataAnnotations;

namespace Area52.Models.AccommodationModels
{
    public class AccommodationCustomerModel
    {
        [Required(ErrorMessage = "Vul een naam in om door te gaan")]
        [StringLength(100, MinimumLength = 3, ErrorMessage = "Naam mag maximaal 100 karakters bevatten.")]
        public string Name { get; set; }

        [Required, EmailAddress(ErrorMessage = "Vul een geldig email adres in om door te gaan.")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Vul een telefoonnummer in om door te gaan")]
        [StringLength(12, MinimumLength = 8, ErrorMessage = "telefoonnummer mag maximaal 12 karakters bevatten.")] 
        public string PhoneNumber { get; set; }

    }
}
