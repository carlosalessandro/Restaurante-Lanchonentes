namespace Planalto.Configuration
{
    public static class DatabaseConfig
    {
        public static string GetConnectionString()
        {
#if DEBUG
            return Path.Combine(FileSystem.AppDataDirectory, "restaurante.db3");
#else
            // Configurar para produção - MySQL
            return "Server=localhost;Database=restaurante;User=root;Password=sua_senha;";
#endif
        }

        public static bool IsProduction()
        {
#if DEBUG
            return false;
#else
            return true;
#endif
        }
    }
}
