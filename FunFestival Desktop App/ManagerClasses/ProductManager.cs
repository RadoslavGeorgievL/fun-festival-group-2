using Classes;
using Enums;
using Interfaces;
using System;
using System.Collections.Generic;
using System.ComponentModel;

namespace Managers
{
    public class ProductManager : IProductManager
    {
        private readonly IProductManager _productManager;

        public ProductManager(IProductManager productManager)
        {
            _productManager = productManager;
        }

        public Product CreateProduct(Product product)
        {
            return _productManager.CreateProduct(product);
        }

        public bool UpdateProduct(Product product)
        {
            return _productManager.UpdateProduct(product);
        }

        public bool DeleteProduct(Guid productId)
        {
            return _productManager.DeleteProduct(productId);
        }

        public Product GetProductById(Guid productId)
        {
            return _productManager.GetProductById(productId);
        }

        public List<Product> GetAllProducts()
        {
            return _productManager.GetAllProducts();
        }

        public List<Product> SearchProduct(ProductType? category, string? query)
        {
            if(query == null && category == null)
            {
                throw new ArgumentException("No search parameters were given!");
            }
            else
            {
                return _productManager.SearchProduct(category, query);
            }
        }
    }
}