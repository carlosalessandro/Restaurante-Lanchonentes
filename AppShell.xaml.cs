using Planalto.Views;

namespace Planalto
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            // Registrar rotas
            Routing.RegisterRoute("login", typeof(LoginPage));
            Routing.RegisterRoute("products", typeof(ProductListPage));
            
            // Iniciar na tela de login
            Shell.Current.GoToAsync("//login");
        }

        private async void OnLogoutClicked(object sender, EventArgs e)
        {
            bool answer = await DisplayAlert("Sair", "Deseja realmente sair?", "Sim", "Não");
            if (answer)
            {
                await Shell.Current.GoToAsync("//login");
            }
        }
    }
}
