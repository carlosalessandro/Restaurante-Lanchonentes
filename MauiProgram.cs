using Microsoft.Extensions.Logging;
using Planalto.Services;
using Planalto.ViewModels;
using Planalto.Views;

namespace Planalto
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                });

#if DEBUG
            builder.Logging.AddDebug();
            // SQLite para desenvolvimento
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "restaurante.db3");
            builder.Services.AddSingleton<IDatabase>(new SqliteDatabase(dbPath));
#else
            // MySQL para produção
            var connectionString = "Server=localhost;Database=restaurante;User=root;Password=senha;";
            builder.Services.AddSingleton<IDatabase>(new MySqlDatabase(connectionString));
#endif

            // Serviços
            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IProductService, ProductService>();

            // ViewModels
            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<ProductListViewModel>();

            // Views
            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<ProductListPage>();

            // Inicializar banco de dados
            var app = builder.Build();
            var database = app.Services.GetRequiredService<IDatabase>();
            database.InitializeAsync().Wait();

            return app;
        }
    }
}
