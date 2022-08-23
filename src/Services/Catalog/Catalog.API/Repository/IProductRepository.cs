using Catalog.API.Entites;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Catalog.API.Repository
{
    public interface IProductRepository
    {
        Task<IEnumerable<Product>> GetProducts();
        
        Task<Product> GetProducts(string id);

        Task<IEnumerable<Product>> GetProductsByName(string name);
        
        Task<IEnumerable<Product>> GetProductsByCategory(string category);

        Task CreateProduct(Product pdo);
        
        Task<bool> UpdateProduct(Product pdo);

        Task<bool> DeleteProduct(string id);
    }
}
