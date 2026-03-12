using Hackerrank_Product_Manager.Data;
using Hackerrank_Product_Manager.Model;
using System.Data.Entity;
namespace Hackerrank_Product_Manager.Service
{
    public class ProductCollectionService : IProductCollectionService
    {
        private readonly ProductContext _context;

        public ProductCollectionService(ProductContext context)
        {
            _context = context;
        }

        public async Task<List<ProductItem>> GetProductsAsync(
            int? id,
            string name,
            float? priceFrom,
            float? priceTo,
            string brand,
            string sort,
            string sortDir)
        {
            var query = _context.Products
                .Where(p => p.Active)
                .AsQueryable();
            if(id!=null)
            {
                return query.Where(x => x.Id == id).ToList();
            }
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(p =>
                    p.Name.ToLower().Contains(name.ToLower()));
            }

            if (!string.IsNullOrEmpty(brand))
            {
                query = query.Where(p =>
                    p.Brand.ToLower().Contains(brand.ToLower()));
            }

            if (priceFrom.HasValue)
            {
                query = query.Where(p => p.Price >= priceFrom.Value);
            }

            if (priceTo.HasValue)
            {
                query = query.Where(p => p.Price <= priceTo.Value);
            }

            if (!string.IsNullOrEmpty(sort))
            {
                bool asc = string.IsNullOrEmpty(sortDir) || sortDir.ToUpper() == "ASC";

                if (sort.ToLower() == "name")
                {
                    query = asc
                        ? query.OrderBy(p => p.Name)
                        : query.OrderByDescending(p => p.Name);
                }

                if (sort.ToLower() == "price")
                {
                    query = asc
                        ? query.OrderBy(p => p.Price)
                        : query.OrderByDescending(p => p.Price);
                }
            }

            return  query.ToList();
        }

        public async Task<ProductItem> GetByIdAsync(int id)
        {
            return await _context.Products
                .Where(p => p.Id == id && p.Active)
                .FirstOrDefaultAsync();
        }
    }
    
public interface IProductCollectionService
    {
        Task<List<ProductItem>> GetProductsAsync(
            int? id,
            string name,
            float? priceFrom,
            float? priceTo,
            string brand,
            string sort,
            string sortDir);

        Task<ProductItem> GetByIdAsync(int id);
    }
}
