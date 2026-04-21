using Planalto.Models;
using Planalto.Services;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace Planalto.ViewModels
{
    public class ProductListViewModel : BaseViewModel
    {
        private readonly IProductService _productService;
        private ObservableCollection<Product> _products;
        private Product _selectedProduct;

        public ProductListViewModel(IProductService productService)
        {
            _productService = productService;
            Title = "Cardápio";
            Products = new ObservableCollection<Product>();
            LoadProductsCommand = new Command(async () => await ExecuteLoadProductsCommand());
        }

        public ObservableCollection<Product> Products
        {
            get => _products;
            set => SetProperty(ref _products, value);
        }

        public Product SelectedProduct
        {
            get => _selectedProduct;
            set => SetProperty(ref _selectedProduct, value);
        }

        public ICommand LoadProductsCommand { get; }

        private async Task ExecuteLoadProductsCommand()
        {
            if (IsBusy)
                return;

            IsBusy = true;

            try
            {
                Products.Clear();
                var products = await _productService.GetAllProductsAsync();
                
                foreach (var product in products)
                {
                    Products.Add(product);
                }
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Erro", $"Não foi possível carregar os produtos: {ex.Message}", "OK");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task InitializeAsync()
        {
            await ExecuteLoadProductsCommand();
        }
    }
}
