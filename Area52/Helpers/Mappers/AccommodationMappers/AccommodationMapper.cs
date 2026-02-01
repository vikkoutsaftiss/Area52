using Area52.Models.AccommodationModels;
using Core.Domain.Accommodations.Models.Accommodation;

namespace Area52.Helpers.Mappers.AccommodationMappers
{
    public static class AccommodationMapper
    {
        public static Accommodation MapToDomain(this AccommodationModel accommodationModel)
        {
            return accommodationModel.Type switch
            {
                Core.Domain.Accommodations.Models.AccommodationType.Bungalow => accommodationModel.MapBungalowToDomain(),
                Core.Domain.Accommodations.Models.AccommodationType.Chalet => accommodationModel.MapChaletToDomain(),
                Core.Domain.Accommodations.Models.AccommodationType.Campingspot => accommodationModel.MapCampingSpotToDomain()
            };
        }

        public static AccommodationModel MapToViewModel(this Accommodation accommodation)
        {
            return accommodation switch
            {
                Bungalow bungalow => bungalow.MapBungalowToView(),
                Chalet chalet => chalet.MapChaletToView(),
                CampingSpot campingSpot => campingSpot.MapCampingSpotToView()
            };                
        }

        public static Bungalow MapBungalowToDomain(this AccommodationModel accommodationModel)
        {
            return new Bungalow(
                accommodationModel.Name,
                accommodationModel.Capacity,
                accommodationModel.Type,
                accommodationModel.BasePrice
                );
        }

        public static Chalet MapChaletToDomain(this AccommodationModel accommodationModel)
        {
            return new Chalet(
                accommodationModel.Name,
                accommodationModel.Capacity,
                accommodationModel.Type,
                accommodationModel.BasePrice
                );
        }

        public static CampingSpot MapCampingSpotToDomain(this AccommodationModel accommodationModel)
        {
            return new CampingSpot(
                accommodationModel.Name,
                accommodationModel.Capacity,
                accommodationModel.Type,
                accommodationModel.BasePrice
                );
        }

        public static AccommodationModel MapBungalowToView(this Bungalow accommodation)
        {
            return new AccommodationModel
            {
                Id = accommodation.Id,
                Name = accommodation.Name,
                Capacity = accommodation.Capacity,
                Type = accommodation.Type,
                BasePrice = accommodation.BasePrice,
                Cost = accommodation.CleaningCost.MapToViewModel()
                
            };
        }

        public static AccommodationModel MapChaletToView(this Chalet accommodation)
        {
            return new AccommodationModel
            {
                Id = accommodation.Id,
                Name = accommodation.Name,
                Capacity = accommodation.Capacity,
                Type = accommodation.Type,
                BasePrice = accommodation.BasePrice,
                Cost = accommodation.EnergyCost.MapToViewModel()

            };
        }

        public static AccommodationModel MapCampingSpotToView(this CampingSpot accommodation)
        {
            return new AccommodationModel
            {
                Id = accommodation.Id,
                Name = accommodation.Name,
                Capacity = accommodation.Capacity,
                Type = accommodation.Type,
                BasePrice = accommodation.BasePrice,
                Cost = accommodation.Cost.MapToViewModel()
            };
        }

    }
}
