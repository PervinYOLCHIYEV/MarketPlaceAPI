using Microsoft.EntityFrameworkCore;
using SmartMarketPlaceAPI.Data;
using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;

namespace SmartMarketPlaceAPI.Repositories
{
    public class SQLProductRepository : IProductsRepository
    {
        private readonly MarketDbContext dbContext;

        public SQLProductRepository(MarketDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<(Product? product, string? error)> CreateProductAsync(Product product)
        {
            var exists = await dbContext.Products.AnyAsync(c => c.ProductName.ToLower() == product.ProductName.ToLower());
            if (exists)
            {
                return (null, "The product name must be unique");
            }
            var categoryExists = await dbContext.Categories.AnyAsync(c=>c.Id==product.CategoryId);
            if (categoryExists)
            {
                await dbContext.Products.AddAsync(product);
                await dbContext.SaveChangesAsync();
                return (product, null);
            }
            return (null , "The category does not exist");
        }

        public async Task<Product?> DeleteProductAsync(Guid id)
        {
            var product = await dbContext.Products.Include(p => p.Category).FirstOrDefaultAsync(x=>x.ProductId==id);
            if(product == null)
            {
                return null;
            }
            dbContext.Products.Remove(product);
            await dbContext.SaveChangesAsync();
            return product;
        }

        public async Task<List<Product>> GetAllProductsAsync(string? filterOn, string? filterQuery, string? sortBy, bool isAscending, int pageNumber = 1, int pageSize = 100)
        {
            var products = dbContext.Products.Include(p => p.Category).AsQueryable();
            if (string.IsNullOrWhiteSpace(filterOn)==false && string.IsNullOrWhiteSpace(filterQuery)==false)
            {
                if (string.Equals(filterOn, "Name", StringComparison.OrdinalIgnoreCase))
                {
                    products = products.Where(p => p.ProductName.Contains(filterQuery));
                }
                else if (string.Equals(filterOn, "Category", StringComparison.OrdinalIgnoreCase))
                {
                    products = products.Where(p => p.Category.CategoryName.Contains(filterQuery));
                }
            }

            if (!string.IsNullOrWhiteSpace(sortBy))
            {
                if (string.Equals(sortBy, "Name", StringComparison.OrdinalIgnoreCase))
                {
                    products = isAscending ? products.OrderBy(p => p.ProductName) : products.OrderByDescending(p => p.ProductName);
                }
                else if (string.Equals(sortBy, "Price", StringComparison.OrdinalIgnoreCase))
                {
                    products = isAscending ? products.OrderBy(p => p.Price) : products.OrderByDescending(p => p.Price);
                }
            }

            var skipresult = (pageNumber-1) * pageSize;
            return await products.Skip(skipresult).Take(pageSize).ToListAsync();
        }

        public async Task<Product?> GetProductByIdAsync(Guid id)
        {
            return await dbContext.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.ProductId == id);
        }

        public async Task<Product?> UpdateProductAsync(Product product, Guid id)
        {
            var updateproduct = await dbContext.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.ProductId == id);
            if (updateproduct != null)
            {
                updateproduct.ProductName = product.ProductName;
                updateproduct.Price = product.Price;
                updateproduct.CategoryId = product.CategoryId;
                updateproduct.Quantity = product.Quantity;
                await dbContext.SaveChangesAsync();
                return updateproduct;
            }
            return null;

        }
    }
}
