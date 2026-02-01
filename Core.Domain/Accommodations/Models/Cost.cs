using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Accommodations.Models
{
    public class Cost
    {
        public int Id { get; private set; }
        public AccommodationType AccommodationType { get; private set; }
        public string CostType { get; private set; }
        public decimal Amount { get; private set; }

        public Cost(AccommodationType accommodationType, string costType, decimal amount)
        {
            AccommodationType = accommodationType;
            CostType = costType;
            Amount = amount;
        }

        public Cost(int id, AccommodationType accommodationType, string costType, decimal amount)
        {
            Id = Id;
            AccommodationType = accommodationType;
            CostType = costType;
            Amount = amount;
        }
    }
}
