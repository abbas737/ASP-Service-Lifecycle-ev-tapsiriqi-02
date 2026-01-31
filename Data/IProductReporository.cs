using ASP.NET_02_Transient.Models;

namespace ASP.NET_02_Transient.Data;

public interface IProductReporository
{
    public Product AddProduct(Product product);
    public IEnumerable<Product> GetProducts();
}
