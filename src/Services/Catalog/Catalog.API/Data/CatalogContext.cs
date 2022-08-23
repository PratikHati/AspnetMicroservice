using Catalog.API.Entites;
using Microsoft.Extensions.Configuration;
using MongoDB.Driver;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Catalog.API.Data
{
    public class CatalogContext : ICatalogContext
    {
        public CatalogContext(IConfiguration _config)
        {
            var client = new MongoClient(_config.GetValue<string>("DatabaseSettings:ConnectionString"));        //Client
            var database = client.GetDatabase(_config.GetValue<string>("DatabaseSettings:DatabaseName"));       //Database

            Products = database.GetCollection<Product>(_config.GetValue<string>("DatabaseSettings:CollectionName"));//Collection
            CatalogContextSeed.SeedData(Products);                  //populate/seed with demo data
        }
        public IMongoCollection<Product> Products { get; }
    }
}
