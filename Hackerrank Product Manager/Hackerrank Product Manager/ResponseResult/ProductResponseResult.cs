using Hackerrank_Product_Manager.Model;
using Microsoft.AspNetCore.Mvc;
using Newtonsoft.Json;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Xml;

namespace Hackerrank_Product_Manager.ResponseResult
{
    public class ProductResponseResult : IActionResult
    {
        private readonly List<ProductItem> _data;

        public ProductResponseResult(List<ProductItem> data)
        {
            _data = data;
        }

        public async Task ExecuteResultAsync(ActionContext context)
        {
            var jsonObject = new ProductResponseJson(_data);

            var json = JsonConvert.SerializeObject(jsonObject, Newtonsoft.Json.Formatting.None);

            context.HttpContext.Response.ContentType = "application/json";

            await context.HttpContext.Response.WriteAsync(json);
        }
    }

    public class ProductResponseJson
    {
        public int TotalProducts { get; set; }

        public IEnumerable<ProductItem> Products { get; set; }

        public ProductResponseJson(List<ProductItem> products)
        {
            TotalProducts = products.Count;
            Products = products;
        }
    }
}
