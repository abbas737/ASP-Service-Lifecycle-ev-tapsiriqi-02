
using Microsoft.AspNetCore.Mvc.RazorPages;
using ASP.NET_02_Transient.Data;

namespace ASP.NET_02_Transient.Pages
{
    public class IndexModel : PageModel
    {
        private readonly IProductReporository _repository;

        public IndexModel(IProductReporository repository)
        {
            _repository = repository;
        }

        public void OnGet()
        {
            var products = _repository.GetProducts();
            ViewData["Products"] = products;
        }
    }
}
