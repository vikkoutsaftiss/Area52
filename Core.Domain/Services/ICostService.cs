using Core.Domain.Accommodations.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Core.Domain.Services
{
    public interface ICostService
    {
        List<Cost> GetCost();
    }
}
