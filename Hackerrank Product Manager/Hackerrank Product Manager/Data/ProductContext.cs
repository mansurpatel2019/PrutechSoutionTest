using Hackerrank_Product_Manager.Model;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;


namespace Hackerrank_Product_Manager.Data
{
        public class ProductContext : Microsoft.EntityFrameworkCore.DbContext
        {
            public ProductContext(DbContextOptions<ProductContext> options)
                : base(options)
            {
            }

            public Microsoft.EntityFrameworkCore.DbSet<ProductItem> Products { get; set; }
        
    }

    
public static class ProductSeed
    {
        public static void SeedProducts(ProductContext context)
        {
            if (context.Products.Any())
                return;

            var products = new List<ProductItem>
        {
            new ProductItem
            {
                Id = 1,
                Name = "iPhone 14",
                Brand = "Apple",
                Active = true,
                Price = 999,
                Description = "Apple iPhone 14 with A15 chip",
                ImageLink = "https://example.com/iphone14.jpg"
            },
            new ProductItem
            {
                Id = 2,
                Name = "Galaxy S23",
                Brand = "Samsung",
                Active = true,
                Price = 899,
                Description = "Samsung flagship phone",
                ImageLink = "https://example.com/galaxys23.jpg"
            },
            new ProductItem
            {
                Id = 3,
                Name = "Pixel 7",
                Brand = "Google",
                Active = true,
                Price = 799,
                Description = "Google Pixel smartphone",
                ImageLink = "https://example.com/pixel7.jpg"
            },
            new ProductItem
            {
                Id = 4,
                Name = "OnePlus 11",
                Brand = "OnePlus",
                Active = true,
                Price = 699,
                Description = "Fast performance phone",
                ImageLink = "https://example.com/oneplus11.jpg"
            },
            new ProductItem
            {
                Id = 5,
                Name = "Redmi Note 12",
                Brand = "Xiaomi",
                Active = true,
                Price = 299,
                Description = "Budget Xiaomi smartphone",
                ImageLink = "https://example.com/redmi12.jpg"
            }
        };

            context.Products.AddRange(products);
            context.SaveChanges();
        }
    }

}
