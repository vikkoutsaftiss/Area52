using Core.Domain.Accommodations.Models;
using Core.Domain.Exceptions;
using Core.Domain.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace Area52.Pages.Accommodations
{
    public class AllExtraCostsModel : PageModel
    {
        private readonly ICostService _costService;
        public List<Cost> Costs {  get; set; }

        public AllExtraCostsModel(ICostService costService)
        {
            _costService = costService;
        }

        public void OnGet()
        {
            try
            {
                Costs = _costService.GetCost();
            }
            catch (DatabaseException ex)
            {
                ModelState.AddModelError(string.Empty, ex.Message);

                Costs = new List<Cost>();
            }
            
        }
    }
}
