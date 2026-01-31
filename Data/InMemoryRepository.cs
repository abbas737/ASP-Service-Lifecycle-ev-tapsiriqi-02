using ASP.NET_02_Transient.Models;

namespace ASP.NET_02_Transient.Data
{
    public class InMemoryRepository : IProductReporository
    {
        private readonly IDictionary<Guid, Product> _products =
            new Dictionary<Guid, Product>();

        public InMemoryRepository()
        {
            AddProduct(new Product { Name = "Gence qovqasi", Description = "bol noxudlu"});
            AddProduct(new Product { Name = "Gence qovqasi", Description = "bol noxudlu"});
        }

        public Product AddProduct(Product product)
        {
            product.Id = Guid.NewGuid();
            _products.Add(product.Id, product);
            return product;
        }

        public IEnumerable<Product> GetProducts() => _products.Values;
    }

    
}
