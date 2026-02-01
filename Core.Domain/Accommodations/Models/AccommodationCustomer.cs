namespace Core.Domain.Accommodations.Models
{
    public class AccommodationCustomer
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public string Email { get; private set; }
        public string PhoneNumber { get; private set; }

        public AccommodationCustomer(string name, string email, string phoneNumber)
        {
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
        }

        public AccommodationCustomer(int id, string name, string email, string phoneNumber) 
        {
            Id = id;
            Name = name;
            Email = email;
            PhoneNumber = phoneNumber;
        }

        public void SetID(int id)
        {
            Id = id;
        }
    }
}
