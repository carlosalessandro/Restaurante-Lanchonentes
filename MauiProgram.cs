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
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "restaurante.db3");
            builder.Services.AddSingleton<IDatabase>(new SqliteDatabase(dbPath));
#else
            var connectionString = "Server=localhost;Database=restaurante;User=root;Password=senha;";
            builder.Services.AddSingleton<IDatabase>(new MySqlDatabase(connectionString));
#endif

            builder.Services.AddSingleton<IAuthService, AuthService>();
            builder.Services.AddSingleton<IProductService, ProductService>();

            builder.Services.AddTransient<LoginViewModel>();
            builder.Services.AddTransient<ProductListViewModel>();

            builder.Services.AddTransient<LoginPage>();
            builder.Services.AddTransient<ProductListPage>();

            var app = builder.Build();
            
            Task.Run(async () =>
            {
                var database = app.Services.GetRequiredService<IDatabase>();
                await database.InitializeAsync();
            });

            return app;
        }
    }
}
