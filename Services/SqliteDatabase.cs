using Planalto.Models;
using SQLite;

namespace Planalto.Services
{
    public class SqliteDatabase : IDatabase
    {
        private SQLiteAsyncConnection _database;
        private readonly string _dbPath;

        public SqliteDatabase(string dbPath)
        {
            _dbPath = dbPath;
        }

        public async Task InitializeAsync()
        {
            if (_database != null)
                return;

            _database = new SQLiteAsyncConnection(_dbPath);
            await _database.CreateTableAsync<User>();
            await _database.CreateTableAsync<Product>();
            await _database.CreateTableAsync<Order>();
            await _database.CreateTableAsync<OrderItem>();

            // Seed data para desenvolvimento
            await SeedDataAsync();
        }

        private async Task SeedDataAsync()
        {
            var userCount = await _database.Table<User>().CountAsync();
            if (userCount == 0)
            {
                await _database.InsertAsync(new User
                {
                    Username = "admin",
                    Password = "admin123",
                    Email = "admin@restaurante.com",
                    Role = "Admin",
                    CreatedAt = DateTime.Now
                });
            }

            var productCount = await _database.Table<Product>().CountAsync();
            if (productCount == 0)
            {
                var products = new List<Product>
                {
                    new Product { Name = "Hambúrguer Clássico", Description = "Pão, carne, queijo, alface e tomate", Price = 25.90m, Category = "Lanches", IsAvailable = true },
                    new Product { Name = "Pizza Margherita", Description = "Molho, mussarela e manjericão", Price = 45.00m, Category = "Pizzas", IsAvailable = true },
                    new Product { Name = "Refrigerante", Description = "Lata 350ml", Price = 5.00m, Category = "Bebidas", IsAvailable = true },
                    new Product { Name = "Batata Frita", Description = "Porção 300g", Price = 15.00m, Category = "Acompanhamentos", IsAvailable = true }
                };
                await _database.InsertAllAsync(products);
            }
        }

        public async Task<User> GetUserAsync(string username, string password)
        {
            return await _database.Table<User>()
                .Where(u => u.Username == username && u.Password == password)
                .FirstOrDefaultAsync();
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            return await _database.Table<Product>().Where(p => p.IsAvailable).ToListAsync();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            return await _database.Table<Product>().Where(p => p.Id == id).FirstOrDefaultAsync();
        }

        public async Task<int> SaveOrderAsync(Order order)
        {
            return await _database.InsertAsync(order);
        }

        public async Task<List<Order>> GetOrdersByUserAsync(int userId)
        {
            return await _database.Table<Order>().Where(o => o.UserId == userId).ToListAsync();
        }
    }
}
