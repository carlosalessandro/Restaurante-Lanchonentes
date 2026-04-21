# Arquitetura do Sistema - Restaurante Planalto

## Padrão MVVM (Model-View-ViewModel)

Este projeto segue rigorosamente o padrão MVVM para separação de responsabilidades.

### Camadas

```
┌─────────────────────────────────────────┐
│              Views (XAML)               │
│  - LoginPage.xaml                       │
│  - ProductListPage.xaml                 │
└──────────────┬──────────────────────────┘
               │ Data Binding
┌──────────────▼──────────────────────────┐
│           ViewModels                    │
│  - LoginViewModel                       │
│  - ProductListViewModel                 │
│  - BaseViewModel                        │
└──────────────┬──────────────────────────┘
               │ Dependency Injection
┌──────────────▼──────────────────────────┐
│            Services                     │
│  - IAuthService / AuthService           │
│  - IProductService / ProductService     │
│  - IDatabase / SqliteDatabase / MySQL   │
└──────────────┬──────────────────────────┘
               │
┌──────────────▼──────────────────────────┐
│             Models                      │
│  - User, Product, Order                 │
└─────────────────────────────────────────┘
```

## Componentes Principais

### 1. Models (Modelos de Dados)

Representam as entidades do domínio:

- `User`: Usuários do sistema
- `Product`: Produtos do cardápio
- `Order`: Pedidos realizados
- `OrderItem`: Itens de cada pedido
- `LoginRequest/Response`: DTOs de autenticação

### 2. Services (Serviços)

Camada de lógica de negócio e acesso a dados:

#### IDatabase
Interface abstrata para acesso ao banco de dados.

**Implementações:**
- `SqliteDatabase`: Para desenvolvimento local
- `MySqlDatabase`: Para produção

**Métodos:**
```csharp
Task InitializeAsync()
Task<User> GetUserAsync(string username, string password)
Task<List<Product>> GetProductsAsync()
Task<Product> GetProductByIdAsync(int id)
Task<int> SaveOrderAsync(Order order)
Task<List<Order>> GetOrdersByUserAsync(int userId)
```

#### IAuthService
Gerencia autenticação e sessão do usuário.

```csharp
Task<LoginResponse> LoginAsync(LoginRequest request)
Task LogoutAsync()
Task<User> GetCurrentUserAsync()
bool IsAuthenticated { get; }
```

#### IProductService
Gerencia operações relacionadas a produtos.

```csharp
Task<List<Product>> GetAllProductsAsync()
Task<Product> GetProductByIdAsync(int id)
Task<List<Product>> GetProductsByCategoryAsync(string category)
```

### 3. ViewModels

Intermediam a comunicação entre Views e Services:

#### BaseViewModel
Classe base com implementação de `INotifyPropertyChanged`:

```csharp
public class BaseViewModel : INotifyPropertyChanged
{
    public bool IsBusy { get; set; }
    public string Title { get; set; }
    protected bool SetProperty<T>(ref T storage, T value, ...)
}
```

#### LoginViewModel
Gerencia a lógica da tela de login:

```csharp
public string Username { get; set; }
public string Password { get; set; }
public string ErrorMessage { get; set; }
public ICommand LoginCommand { get; }
```

#### ProductListViewModel
Gerencia a listagem de produtos:

```csharp
public ObservableCollection<Product> Products { get; set; }
public Product SelectedProduct { get; set; }
public ICommand LoadProductsCommand { get; }
```

### 4. Views (Páginas XAML)

Interface do usuário com data binding:

- `LoginPage.xaml`: Tela de autenticação
- `ProductListPage.xaml`: Lista de produtos do cardápio

## Injeção de Dependências

Configurada em `MauiProgram.cs`:

```csharp
// Banco de dados (condicional)
#if DEBUG
    builder.Services.AddSingleton<IDatabase>(new SqliteDatabase(dbPath));
#else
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
```

## Fluxo de Dados

### Login
```
User Input → LoginPage → LoginViewModel → AuthService → Database → User Model
```

### Listagem de Produtos
```
Page Load → ProductListViewModel → ProductService → Database → Product Models → ObservableCollection
```

## Navegação

Utiliza Shell Navigation do .NET MAUI:

```csharp
// AppShell.xaml define as rotas
Routing.RegisterRoute("login", typeof(LoginPage));
Routing.RegisterRoute("products", typeof(ProductListPage));

// Navegação programática
await Shell.Current.GoToAsync("//login");
await Shell.Current.GoToAsync("///MainPage");
```

## Banco de Dados

### Desenvolvimento (SQLite)
- Banco local em arquivo `.db3`
- Criação automática de tabelas
- Seed data para testes

### Produção (MySQL)
- Conexão via MySqlConnector
- Queries com Dapper (micro-ORM)
- Suporte a transações

### Schema

```sql
Users (Id, Username, Password, Email, Role, CreatedAt)
Products (Id, Name, Description, Price, Category, ImageUrl, IsAvailable)
Orders (Id, UserId, OrderDate, TotalAmount, Status)
OrderItems (Id, OrderId, ProductId, ProductName, Quantity, UnitPrice, Subtotal)
```

## Segurança

- Senhas armazenadas (em produção, usar hash)
- SecureStorage para tokens
- Validação de entrada
- Prepared statements (proteção SQL Injection)

## Extensibilidade

Para adicionar novas funcionalidades:

1. Criar Model em `Models/`
2. Adicionar métodos na interface `IDatabase`
3. Implementar em `SqliteDatabase` e `MySqlDatabase`
4. Criar Service interface e implementação
5. Criar ViewModel herdando de `BaseViewModel`
6. Criar View (XAML) com data binding
7. Registrar no `MauiProgram.cs`
8. Adicionar rota no `AppShell.xaml`

## Boas Práticas Implementadas

✅ Separação de responsabilidades (MVVM)
✅ Injeção de dependências
✅ Interfaces para abstração
✅ Async/await para operações assíncronas
✅ ObservableCollection para binding reativo
✅ ICommand para ações de UI
✅ Try-catch para tratamento de erros
✅ Configuração condicional (Debug/Release)
