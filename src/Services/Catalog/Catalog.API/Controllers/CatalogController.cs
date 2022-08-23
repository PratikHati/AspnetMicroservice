using Catalog.API.Entites;
using Catalog.API.Repository;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Threading.Tasks;

namespace Catalog.API.Controllers
{
    [ApiController]
    [Route("api/v1/[controller]")]
    public class CatalogController : ControllerBase
    {
        private readonly IProductRepository _iprp;
        public readonly ILogger<CatalogController> _ilog;

        public CatalogController(IProductRepository iprp, ILogger<CatalogController> ilog)
        {
            _iprp = iprp ?? throw new ArgumentException(nameof(iprp));
            _ilog = ilog ?? throw new ArgumentException(nameof(ilog));
        }

        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Product>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<Product>>> GetProducts()
        {
            var result = await _iprp.GetProducts();
            return Ok(result);
        }


        [HttpGet("{id:length(24)}", Name = "GetProducts")]
        [ProducesResponseType((int)HttpStatusCode.NotFound)]
        [ProducesResponseType(typeof(IEnumerable<Product>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<Product>> GetProductsById(string id)
        {
            var result = await _iprp.GetProducts(id);
            if(result == null)
            {
                _ilog.LogError($"There is some problem with product id : {id}");
                return NotFound();
            }
            return Ok(result);
        }

        [Route("[action]/{category}", Name = "GetProductByCategory")]
        [HttpGet]
        [ProducesResponseType(typeof(IEnumerable<Product>), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<IEnumerable<Product>>> GetProductsByCategory(string category)
        {
            var result = await _iprp.GetProductsByCategory(category);
            if (result == null)
            {
                _ilog.LogError($"There is some problem with product category name : {category}");
                return NotFound();
            }
            return Ok(result);
        }

        [HttpPut]
        [ProducesResponseType(typeof(Product), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> UpdateProduct([FromBody] Product product)
        {
            return Ok(await _iprp.UpdateProduct(product));
        }

        [HttpPost]
        [ProducesResponseType(typeof(Product), (int)HttpStatusCode.OK)]
        public async Task<ActionResult<Product>> CreateProduct([FromBody] Product product)
        {
            await _iprp.CreateProduct(product);
            return CreatedAtRoute("GetProduct", new { id = product.Id }, product);
        }

        [HttpDelete("{id:length(24)}", Name = "DeleteProduct")]
        [ProducesResponseType(typeof(Product), (int)HttpStatusCode.OK)]
        public async Task<IActionResult> DeleteProductById(string id)
        {
            return Ok(await _iprp.DeleteProduct(id));
        }
    }
}
