using Core.Domain.Accommodations.Models;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Area52.Models.AccommodationModels
{
    public class AccommodationModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int Capacity { get; set; }
        public AccommodationType Type { get; set; }
        public decimal BasePrice { get; set; }
        [BindNever]
        public CostModel? Cost { get; set; }
        


    }
}
