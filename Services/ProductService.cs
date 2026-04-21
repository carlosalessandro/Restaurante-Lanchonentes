using Planalto.Models;

namespace Planalto.Services
{
    public class ProductService : IProductService
    {
        private readonly IDatabase _database;

        public ProductService(IDatabase database)
        {
            _database = database;
        }

        public async Task<List<Product>> GetAllProductsAsync()
        {
            return await _database.GetProductsAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _database.GetProductByIdAsync(id);
        }

        public async Task<List<Product>> GetProductsByCategoryAsync(string category)
        {
            var allProducts = await _database.GetProductsAsync();
            return allProducts.Where(p => p.Category == category).ToList();
        }
    }
}
