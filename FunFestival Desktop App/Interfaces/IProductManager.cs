using Classes;
using Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Interfaces
{
    public interface IProductManager
    {
        Product CreateProduct(Product product);

        bool UpdateProduct(Product product);

        bool DeleteProduct(Guid productId);

        Product GetProductById(Guid productId);

        List<Product> GetAllProducts();

        List<Product> SearchProduct(ProductType? catrgory, string? query);
    }
}