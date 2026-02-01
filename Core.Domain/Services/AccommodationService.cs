using Core.Domain.Accommodations.Models.Accommodation;
using Core.Domain.Exceptions;
using Core.Domain.Shared;
using Core.Domain.Validators;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Services
{
    public class AccommodationService : IAccommodationService
    {
        private readonly IRepository<Accommodation> _repository;

        public AccommodationService(IRepository<Accommodation> repository)
        {
            _repository = repository;
        }

        public List<Accommodation> GetAccommodations()
        {
            var accommodations = _repository.GetAll().ToList();

            return accommodations;
        }

        public Accommodation GetAccommodationByID(int id)
        {
            var accommodation = _repository.GetById(id);

            return accommodation;
        }

        public AccommodationValidator AddAccommodation(Accommodation accommodation)
        {
            var excistingAccommodations = GetAccommodations();

            bool excistingName = excistingAccommodations.Any(excisting => accommodation.Name == excisting.Name && excisting.Capacity == accommodation.Capacity);

            if (excistingName == true)
            {
                return AccommodationValidator.Failed("Deze accommodatie bestaat al.");
            }
            var ac = _repository.Add(accommodation);

            return AccommodationValidator.Successful();
        }
    }
}
