using SmartMarketPlaceAPI.Model.Domain;
using SmartMarketPlaceAPI.Model.DTO;

namespace SmartMarketPlaceAPI.Repositories
{
    public interface IProductsRepository
    {
        Task<(Product? product, string? error)> CreateProductAsync(Product product);
        Task<Product?> GetProductByIdAsync(Guid id);
        Task<Product?> UpdateProductAsync(Product product, Guid id);
        Task<Product?> DeleteProductAsync(Guid id);
        Task<List<Product>> GetAllProductsAsync(string? filterOn, string? filterQuery, string? sortBy, bool isAscending, int pageNumber = 1, int pageSize = 100);
    }
}
