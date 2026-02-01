using Area52.Models.AccommodationModels;
using Core.Domain.Accommodations.Models;

namespace Area52.Helpers.Mappers.AccommodationMappers
{
    public static class CostMapper
    {
        public static Cost MapToDomain(this CostModel costModel)
        {
            return new Cost(
                costModel.Id,
                Enum.Parse<AccommodationType>(costModel.AccommodationType),
                costModel.CostType,
                costModel.Amount
                );
        }

        public static CostModel MapToViewModel(this Cost cost)
        {
            return new CostModel
            {
                Id = cost.Id,
                AccommodationType = cost.AccommodationType.ToString(),
                CostType = cost.CostType.ToString(),
                Amount = cost.Amount
            };
        }
    }
}
