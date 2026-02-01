using Area52.Models.AccommodationModels;
using Core.Domain.Accommodations.Models;

namespace Area52.Helpers.Mappers.AccommodationMappers
{
    public static class AccommodationCustomerMapper
    {
        public static AccommodationCustomer MapToDomain(this AccommodationCustomerModel accommodationCustomer)
        {
            return new AccommodationCustomer(
                accommodationCustomer.Name,
                accommodationCustomer.Email,
                accommodationCustomer.PhoneNumber
                );
        }

        public static AccommodationCustomerModel MapToViewModel(this AccommodationCustomer accommodationCustomer)
        {
            return new AccommodationCustomerModel
            {
                Name = accommodationCustomer.Name,
                Email = accommodationCustomer.Email,
                PhoneNumber = accommodationCustomer.PhoneNumber
            };
        }
    }
}
