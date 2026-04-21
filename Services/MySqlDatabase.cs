using Planalto.Models;
using MySqlConnector;
using Dapper;

namespace Planalto.Services
{
    public class MySqlDatabase : IDatabase
    {
        private readonly string _connectionString;

        public MySqlDatabase(string connectionString)
        {
            _connectionString = connectionString;
        }

        public async Task InitializeAsync()
        {
            using var connection = new MySqlConnection(_connectionString);
            await connection.OpenAsync();

            // Criar tabelas se não existirem
            await connection.ExecuteAsync(@"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    Username VARCHAR(100) NOT NULL UNIQUE,
                    Password VARCHAR(255) NOT NULL,
                    Email VARCHAR(255),
                    Role VARCHAR(50),
                    CreatedAt DATETIME DEFAULT CURRENT_TIMESTAMP
                )");

            await connection.ExecuteAsync(@"
                CREATE TABLE IF NOT EXISTS Products (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    Name VARCHAR(200) NOT NULL,
                    Description TEXT,
                    Price DECIMAL(10,2) NOT NULL,
                    Category VARCHAR(100),
                    ImageUrl VARCHAR(500),
                    IsAvailable BOOLEAN DEFAULT TRUE
                )");

            await connection.ExecuteAsync(@"
                CREATE TABLE IF NOT EXISTS Orders (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    UserId INT NOT NULL,
                    OrderDate DATETIME DEFAULT CURRENT_TIMESTAMP,
                    TotalAmount DECIMAL(10,2) NOT NULL,
                    Status VARCHAR(50),
                    FOREIGN KEY (UserId) REFERENCES Users(Id)
                )");

            await connection.ExecuteAsync(@"
                CREATE TABLE IF NOT EXISTS OrderItems (
                    Id INT AUTO_INCREMENT PRIMARY KEY,
                    OrderId INT NOT NULL,
                    ProductId INT NOT NULL,
                    ProductName VARCHAR(200),
                    Quantity INT NOT NULL,
                    UnitPrice DECIMAL(10,2) NOT NULL,
                    Subtotal DECIMAL(10,2) NOT NULL,
                    FOREIGN KEY (OrderId) REFERENCES Orders(Id),
                    FOREIGN KEY (ProductId) REFERENCES Products(Id)
                )");
        }

        public async Task<User> GetUserAsync(string username, string password)
        {
            using var connection = new MySqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<User>(
                "SELECT * FROM Users WHERE Username = @Username AND Password = @Password",
                new { Username = username, Password = password });
        }

        public async Task<List<Product>> GetProductsAsync()
        {
            using var connection = new MySqlConnection(_connectionString);
            var products = await connection.QueryAsync<Product>(
                "SELECT * FROM Products WHERE IsAvailable = TRUE");
            return products.ToList();
        }

        public async Task<Product> GetProductByIdAsync(int id)
        {
            using var connection = new MySqlConnection(_connectionString);
            return await connection.QueryFirstOrDefaultAsync<Product>(
                "SELECT * FROM Products WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> SaveOrderAsync(Order order)
        {
            using var connection = new MySqlConnection(_connectionString);
            return await connection.ExecuteAsync(
                "INSERT INTO Orders (UserId, TotalAmount, Status) VALUES (@UserId, @TotalAmount, @Status)",
                order);
        }

        public async Task<List<Order>> GetOrdersByUserAsync(int userId)
        {
            using var connection = new MySqlConnection(_connectionString);
            var orders = await connection.QueryAsync<Order>(
                "SELECT * FROM Orders WHERE UserId = @UserId ORDER BY OrderDate DESC",
                new { UserId = userId });
            return orders.ToList();
        }
    }
}
