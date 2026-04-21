using Planalto.Models;

namespace Planalto.Services
{
    public interface IDatabase
    {
        Task InitializeAsync();
        Task<User> GetUserAsync(string username, string password);
        Task<List<Product>> GetProductsAsync();
        Task<Product> GetProductByIdAsync(int id);
        Task<int> SaveOrderAsync(Order order);
        Task<List<Order>> GetOrdersByUserAsync(int userId);
    }
}
