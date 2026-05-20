using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;
using SmartMarketPlaceAPI.Repositories;

namespace SmartMarketPlaceAPI.Repositories
{
    public interface ICategoryRepository
    {
        Task<(Category? category , string? error)> CreateCategoryAsync(Category category);
        Task<Category?> GetCategoryByIdAsync(int id);
        Task<List<Category>> GetAllCategoriesAsync();
        Task<bool?> DeleteCategoryById(int id);
        Task<Category?> UpdateCategoryByIdAsync(int id, Category category); 
    }
}
