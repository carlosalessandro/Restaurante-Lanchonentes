using Planalto.Views;

namespace Planalto
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            
            Routing.RegisterRoute("login", typeof(LoginPage));
            Routing.RegisterRoute("products", typeof(ProductListPage));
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
