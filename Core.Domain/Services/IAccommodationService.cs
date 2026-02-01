using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Services
{
    public interface IAccommodationService
    {
        List<Accommodation> GetAccommodations();
        Accommodation GetAccommodationByID(int id);
        AccommodationValidator AddAccommodation(Accommodation accommodation);

    }
}
