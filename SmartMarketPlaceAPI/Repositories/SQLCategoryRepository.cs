using Microsoft.EntityFrameworkCore;
using SmartMarketPlaceAPI.Data;
using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;

namespace SmartMarketPlaceAPI.Repositories
{
    public class SQLCategoryRepository : ICategoryRepository
    {
        private readonly MarketDbContext dbContext;

        public SQLCategoryRepository(MarketDbContext dbContext)
        {
            this.dbContext = dbContext;
        }
        public async Task<(Category? category, string? error)> CreateCategoryAsync(Category _category)
        {
            var categoryExists = await dbContext.Categories.AnyAsync(x => x.CategoryName.ToLower() == _category.CategoryName.ToLower());
            if(categoryExists)
            {
                return (null, "Category with the same name already exists.");
            }
            await dbContext.Categories.AddAsync(_category);
            await dbContext.SaveChangesAsync();
            return (_category, null);
        }

        public async Task<bool?> DeleteCategoryById(int id)
        {
            var category = await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (category != null)
            {
                var hasProducts = await dbContext.Products.AnyAsync(x => x.CategoryId == id);
                if (hasProducts)
                {
                    return false;
                }
                dbContext.Categories.Remove(category);
                await dbContext.SaveChangesAsync();
                return true;
            }
            return null;
        }

        public async Task<List<Category>> GetAllCategoriesAsync()
        {
            return await dbContext.Categories.ToListAsync();
        }

        public async Task<Category?> GetCategoryByIdAsync(int id)
        {
            return await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task<Category?> UpdateCategoryByIdAsync(int id, Category category)
        {
            var existingCategory = await dbContext.Categories.FirstOrDefaultAsync(x => x.Id == id);
            if (existingCategory != null)
            {
                existingCategory.CategoryName = category.CategoryName;
                await dbContext.SaveChangesAsync();
                return existingCategory;
            }
            return null;
        }
    }

}