using Hackerrank_Product_Manager.ResponseResult;
using Hackerrank_Product_Manager.Service;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
namespace Hackerrank_Product_Manager.Controllers
{
    [Route("api/product")]
    public class ProductController : ControllerBase
    {
        private readonly IProductCollectionService _service;

        public ProductController(IProductCollectionService service)
        {
            _service = service;
        }
        [HttpGet]
        [Route("")]
        public async Task<IActionResult> Get(int? id=null,
       string name = null,
       float? priceFrom = null,
       float? priceTo = null,
       string brand = null,
       string sort = null,
       string sortDir = "ASC")
        {
            var products = await _service.GetProductsAsync(id,
                name, priceFrom, priceTo, brand, sort, sortDir);

            return new ProductResponseResult(products);
        }
        [HttpGet]
        [Route("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _service.GetByIdAsync(id);

            if (product == null)
                return NotFound();

            return Ok(product);
        }
    }
}
