using Core.Domain.Accommodations.Models;
using Core.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Services
{
    public class CustomerService : ICustomerService
    {
        private readonly IRepository<AccommodationCustomer> _repository;

        public CustomerService(IRepository<AccommodationCustomer> repository)
        {
            _repository = repository;
        }

        public List<AccommodationCustomer> GetAccommodationCustomers()
        {
            var customers = _repository.GetAll().ToList();

            return customers;
        }

        public AccommodationCustomer GetCustomerByID(int id)
        {
            var customer = _repository.GetById(id);

            return customer;
        }

        public int AddAccommodationCustomer(AccommodationCustomer customer)
        {
            var cus = _repository.Add(customer);

            return cus.Id;
        }
    }

    
}
