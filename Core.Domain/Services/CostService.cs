using Core.Domain.Accommodations.Models;
using Core.Domain.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Services
{
    public class CostService : ICostService
    {
        private readonly IRepository<Cost> _repository;

        public CostService(IRepository<Cost> repository)
        {
            _repository = repository;
        }

        public List<Cost> GetCost()
        {
            var cost = _repository.GetAll().ToList();
            return cost;
        }
    }
}
