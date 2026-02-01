using Core.Domain.Accommodations.Calculators.UniqueCostCalculator;

namespace Core.Domain.Accommodations.Models.Accommodation
{
    public abstract class Accommodation
    {
        public int Id { get; internal set; }
        public string Name { get; private set; }
        public int Capacity { get; private set; }
        public AccommodationType Type { get; private set; }
        public decimal BasePrice {  get; private set; }

        public Accommodation(string name, int capacity, AccommodationType type, decimal basePrice)
        {
            Name = name;
            Capacity = capacity;
            Type = type;
            BasePrice = basePrice;
        }

        public Accommodation(int id, string name, int capacity, AccommodationType type, decimal basePrice)
        {
            Id = id;
            Name = name;
            Capacity = capacity;
            Type = type;
            BasePrice = basePrice;
        }

        public void SetID(int id)
        {
            Id = id;
        }
        
    }
}
