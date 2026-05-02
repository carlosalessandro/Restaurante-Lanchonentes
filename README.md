# Sistema Restaurante Planalto

Sistema completo de pedidos para restaurante desenvolvido em .NET MAUI seguindo o padrão MVVM.

## 📋 Índice

- [Visão Geral](#visão-geral)
- [Funcionalidades](#funcionalidades)
- [Arquitetura](#arquitetura)
- [Instalação](#instalação)
- [Uso](#uso)
- [Banco de Dados](#banco-de-dados)
- [Estrutura do Projeto](#estrutura-do-projeto)
- [Tecnologias](#tecnologias)
- [Troubleshooting](#troubleshooting)

## 🎯 Visão Geral

Aplicação multiplataforma para gerenciamento de pedidos de restaurante com interface moderna, autenticação de usuários e suporte a SQLite (desenvolvimento) e MySQL (produção).

### Plataformas Suportadas

- ✅ Android
- ✅ iOS
- ✅ Windows
- ✅ macOS (Catalyst)

## ✨ Funcionalidades

### Implementadas

- ✅ **Autenticação de usuários**
  - Login com validação
  - Armazenamento seguro de sessão (SecureStorage)
  - Mensagens de erro amigáveis
  - Logout com confirmação

- ✅ **Listagem de produtos**
  - Cardápio completo
  - Categorização de produtos
  - Preços e descrições
  - Pull-to-refresh

- ✅ **Interface moderna**
  - Design responsivo
  - Cores personalizadas
  - Loading indicators
  - Menu lateral (Flyout)

### Próximas Funcionalidades

- [ ] Carrinho de compras
- [ ] Finalização de pedidos
- [ ] Histórico de pedidos
- [ ] Gerenciamento de perfil
- [ ] Cadastro de novos usuários
- [ ] Filtros por categoria
- [ ] Busca de produtos
- [ ] Imagens dos produtos
- [ ] Notificações push
- [ ] Integração com pagamento

## 🏗️ Arquitetura

### Padrão MVVM

```
┌─────────────────────────────────────────┐
│         Views (XAML + Code-behind)      │
│  - LoginPage                            │
│  - ProductListPage                      │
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
│  - AuthService                          │
│  - ProductService                       │
│  - SqliteDatabase / MySqlDatabase       │
└──────────────┬──────────────────────────┘
               │
┌──────────────▼──────────────────────────┐
│             Models                      │
│  - User, Product, Order                 │
└─────────────────────────────────────────┘
```

### Componentes Principais

#### Models
Representam as entidades do domínio:
- `User` - Usuários do sistema
- `Product` - Produtos do cardápio
- `Order` / `OrderItem` - Pedidos e itens
- `LoginRequest` / `LoginResponse` - DTOs de autenticação

#### Services
Camada de lógica de negócio:
- `IDatabase` - Interface abstrata para banco de dados
- `SqliteDatabase` - Implementação SQLite (desenvolvimento)
- `MySqlDatabase` - Implementação MySQL (produção)
- `IAuthService` / `AuthService` - Gerenciamento de autenticação
- `IProductService` / `ProductService` - Gerenciamento de produtos

#### ViewModels
Intermediam Views e Services:
- `BaseViewModel` - Classe base com INotifyPropertyChanged
- `LoginViewModel` - Lógica da tela de login
- `ProductListViewModel` - Lógica da listagem de produtos

#### Views
Interface do usuário:
- `LoginPage.xaml` - Tela de autenticação
- `ProductListPage.xaml` - Lista de produtos

### Injeção de Dependências

Configurada em `MauiProgram.cs`:

```csharp
#if DEBUG
    builder.Services.AddSingleton<IDatabase>(new SqliteDatabase(dbPath));
#else
    builder.Services.AddSingleton<IDatabase>(new MySqlDatabase(connectionString));
#endif

builder.Services.AddSingleton<IAuthService, AuthService>();
builder.Services.AddSingleton<IProductService, ProductService>();

builder.Services.AddTransient<LoginViewModel>();
builder.Services.AddTransient<ProductListViewModel>();

builder.Services.AddTransient<LoginPage>();
builder.Services.AddTransient<ProductListPage>();
```

## 📦 Instalação

### Pré-requisitos

- Visual Studio 2022 (versão 17.8+)
- .NET 10.0 SDK
- Workload .NET MAUI instalado

### Passos

1. **Clone o repositório**
   ```bash
   git clone <url-do-repositorio>
   cd Planalto
   ```

2. **Restaure os pacotes NuGet**
   ```bash
   dotnet restore
   ```

3. **Compile o projeto**
   ```bash
   dotnet build
   ```

4. **Execute a aplicação**
   
   Windows:
   ```bash
   dotnet build -t:Run -f net10.0-windows10.0.19041.0
   ```
   
   Android:
   ```bash
   dotnet build -t:Run -f net10.0-android
   ```
   
   Ou pressione **F5** no Visual Studio

### Pacotes NuGet Incluídos

```xml
<PackageReference Include="sqlite-net-pcl" Version="1.9.172" />
<PackageReference Include="SQLitePCLRaw.bundle_green" Version="2.1.8" />
<PackageReference Include="MySqlConnector" Version="2.3.7" />
<PackageReference Include="Dapper" Version="2.1.35" />
```

## 🚀 Uso

### Credenciais Padrão

- **Usuário**: `admin`
- **Senha**: `admin123`

### Fluxo da Aplicação

1. **Login** → Tela inicial com autenticação
2. **Produtos** → Lista do cardápio após login bem-sucedido
3. **Menu Lateral** → Acesso a outras funcionalidades
4. **Logout** → Botão no menu lateral

### Navegação

```
/login          → Tela de login
//MainPage      → Lista de produtos (após login)
/products       → Rota alternativa para produtos
```

## 🗄️ Banco de Dados

### SQLite (Desenvolvimento)

Criado automaticamente em:
- **Windows**: `%LOCALAPPDATA%\Packages\[PackageId]\LocalState\restaurante.db3`
- **Android**: `/data/data/com.companyname.planalto/files/restaurante.db3`

Não requer configuração adicional.

### MySQL (Produção)

Configure a connection string em `MauiProgram.cs`:

```csharp
var connectionString = "Server=SEU_SERVIDOR;Database=restaurante;User=SEU_USUARIO;Password=SUA_SENHA;";
```

### Schema do Banco

```sql
Users (
    Id INTEGER PRIMARY KEY,
    Username TEXT NOT NULL,
    Password TEXT NOT NULL,
    Email TEXT,
    Role TEXT,
    CreatedAt DATETIME
)

Products (
    Id INTEGER PRIMARY KEY,
    Name TEXT NOT NULL,
    Description TEXT,
    Price DECIMAL,
    Category TEXT,
    ImageUrl TEXT,
    IsAvailable BOOLEAN
)

Orders (
    Id INTEGER PRIMARY KEY,
    UserId INTEGER,
    OrderDate DATETIME,
    TotalAmount DECIMAL,
    Status TEXT
)

OrderItems (
    Id INTEGER PRIMARY KEY,
    OrderId INTEGER,
    ProductId INTEGER,
    ProductName TEXT,
    Quantity INTEGER,
    UnitPrice DECIMAL,
    Subtotal DECIMAL
)
```

### Dados Iniciais (Seed)

O banco é populado automaticamente com:
- **1 usuário admin** (admin / admin123)
- **4 produtos de exemplo**:
  - Hambúrguer Clássico - R$ 25,90
  - Pizza Margherita - R$ 45,00
  - Refrigerante - R$ 5,00
  - Batata Frita - R$ 15,00

## 📁 Estrutura do Projeto

```
Planalto/
├── Configuration/
│   └── DatabaseConfig.cs          # Configuração de banco
├── Converters/
│   └── StringNotEmptyConverter.cs # Converter XAML
├── Models/
│   ├── User.cs                    # Modelo de usuário
│   ├── Product.cs                 # Modelo de produto
│   ├── Order.cs                   # Modelo de pedido
│   └── LoginRequest.cs            # DTOs de autenticação
├── Services/
│   ├── IDatabase.cs               # Interface do banco
│   ├── SqliteDatabase.cs          # Implementação SQLite
│   ├── MySqlDatabase.cs           # Implementação MySQL
│   ├── IAuthService.cs            # Interface de autenticação
│   ├── AuthService.cs             # Serviço de autenticação
│   ├── IProductService.cs         # Interface de produtos
│   └── ProductService.cs          # Serviço de produtos
├── ViewModels/
│   ├── BaseViewModel.cs           # ViewModel base
│   ├── LoginViewModel.cs          # ViewModel de login
│   └── ProductListViewModel.cs    # ViewModel de produtos
├── Views/
│   ├── LoginPage.xaml             # Tela de login
│   ├── LoginPage.xaml.cs
│   ├── ProductListPage.xaml       # Tela de produtos
│   └── ProductListPage.xaml.cs
├── App.xaml                       # Recursos globais
├── App.xaml.cs
├── AppShell.xaml                  # Navegação e menu
├── AppShell.xaml.cs
├── MauiProgram.cs                 # Configuração DI
└── Planalto.csproj                # Arquivo do projeto
```

## 🛠️ Tecnologias

- **.NET 10.0** - Framework principal
- **.NET MAUI** - UI multiplataforma
- **SQLite** - Banco de dados local
- **MySQL** - Banco de dados produção
- **Dapper** - Micro-ORM para MySQL
- **MVVM** - Padrão arquitetural

## 🔧 Troubleshooting

### Erro: "SQLite.SQLiteException: no such table"

**Solução:**
```bash
dotnet clean
dotnet build
```
Desinstale o app do dispositivo/emulador antes de reinstalar.

### Erro: "MySqlConnector.MySqlException: Unable to connect"

**Causas possíveis:**
- MySQL não está rodando
- Credenciais incorretas no `MauiProgram.cs`
- Firewall bloqueando conexão

**Solução:**
1. Verifique se o MySQL está ativo
2. Confirme as credenciais
3. Teste a conexão com MySQL Workbench

### Erro de compilação XAML

**Solução:**
```bash
dotnet clean
dotnet build
```
Feche e reabra o Visual Studio se necessário.

### Interface não aparece após compilação

**Causas corrigidas:**
1. ✅ Deadlock na inicialização do banco (corrigido com Task.Run)
2. ✅ Rota de navegação incorreta (corrigido de `///MainPage` para `//MainPage`)

**Se o problema persistir:**
1. Verifique os logs no Output do Visual Studio
2. Teste em um dispositivo físico
3. Limpe e recompile o projeto

## 🎨 Personalização

### Alterar Cores

Edite as cores em `App.xaml` ou diretamente nos arquivos XAML:
```xml
<Color x:Key="Primary">#FF6B35</Color>
```

### Adicionar Produtos

Edite o método `SeedDataAsync()` em `Services/SqliteDatabase.cs`:
```csharp
new Product { 
    Name = "Novo Produto", 
    Description = "Descrição", 
    Price = 29.90m, 
    Category = "Categoria", 
    IsAvailable = true 
}
```

### Configurar MySQL para Produção

1. Abra `MauiProgram.cs`
2. Localize a seção `#else`
3. Atualize a connection string:
```csharp
var connectionString = "Server=seu-servidor;Database=restaurante;User=usuario;Password=senha;";
```

## 📝 Boas Práticas Implementadas

- ✅ Separação de responsabilidades (MVVM)
- ✅ Injeção de dependências
- ✅ Interfaces para abstração
- ✅ Async/await para operações assíncronas
- ✅ ObservableCollection para binding reativo
- ✅ ICommand para ações de UI
- ✅ Try-catch para tratamento de erros
- ✅ Configuração condicional (Debug/Release)
- ✅ Código limpo sem comentários desnecessários

## 🔐 Segurança

**Desenvolvimento:**
- Senhas armazenadas em texto plano (apenas para testes)

**Produção (recomendado):**
- Implementar hash de senhas (bcrypt, Argon2)
- Usar HTTPS para comunicação
- Implementar tokens JWT
- Validação de entrada rigorosa
- Prepared statements (já implementado)

## 📚 Recursos

- [Documentação .NET MAUI](https://learn.microsoft.com/dotnet/maui/)
- [SQLite-net](https://github.com/praeclarum/sqlite-net)
- [MySqlConnector](https://mysqlconnector.net/)
- [Dapper](https://github.com/DapperLib/Dapper)

## 📄 Licença

Este projeto é de uso educacional.

## 👥 Contribuindo

Para adicionar novas funcionalidades:

1. Criar Model em `Models/`
2. Adicionar métodos na interface `IDatabase`
3. Implementar em `SqliteDatabase` e `MySqlDatabase`
4. Criar Service (interface + implementação)
5. Criar ViewModel herdando de `BaseViewModel`
6. Criar View (XAML) com data binding
7. Registrar no `MauiProgram.cs`
8. Adicionar rota no `AppShell.xaml`

---

**Desenvolvido com .NET MAUI** 🚀
