using Catalog.API.Data;
using Catalog.API.Entites;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Catalog.API.Repository
{
    public class ProductRepository : IProductRepository
    {
        private readonly ICatalogContext _ictc;
        public ProductRepository(ICatalogContext ictc)
        {
            _ictc = ictc ?? throw new ArgumentException(nameof(ictc));      //Latest feature of .NET framework
        }
        public async Task CreateProduct(Product pdo)
        {
            await _ictc.Products.InsertOneAsync(pdo);
            return;
        }

        public async Task<bool> DeleteProduct(string id)
        {
            var filter = Builders<Product>.Filter.Eq(x => x.Id, id);
            var result = await _ictc.Products.DeleteOneAsync(filter);

            if (result.IsAcknowledged)
            {
                return true;
            }
            return false;
        }

        public async Task<IEnumerable<Product>> GetProducts()
        {
            return await _ictc.Products.Find(x => true).ToListAsync();
        }

        public async Task<Product> GetProducts(string id)
        {
            return await _ictc.Products.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByCategory(string category)
        {
            var filter = Builders<Product>.Filter.Eq(x => x.Category, category);
            return await _ictc.Products.Find(filter).ToListAsync();
        }

        public async Task<IEnumerable<Product>> GetProductsByName(string name)
        {
            var filter = Builders<Product>.Filter.Eq(x=>x.Name, name);
            return await _ictc.Products.Find(filter).ToListAsync();
        }

        public async Task<bool> UpdateProduct(Product pdo)
        {
            var filter = Builders<Product>.Filter.Eq(x=>x.Id , pdo.Id);
            var result =await _ictc.Products.ReplaceOneAsync(filter, pdo);

            if(result.IsAcknowledged && result.ModifiedCount > 0)
            {
                return true;
            }
            return false;
        }
    }
}
