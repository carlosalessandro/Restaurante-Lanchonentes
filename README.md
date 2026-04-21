# Sistema de Restaurante - .NET MAUI

Aplicativo de pedidos para restaurante/lanchonete desenvolvido em .NET MAUI seguindo o padrão MVVM.

## Estrutura do Projeto

```
Planalto/
├── Models/              # Modelos de dados
│   ├── User.cs
│   ├── Product.cs
│   ├── Order.cs
│   └── LoginRequest.cs
├── Services/            # Camada de serviços
│   ├── IDatabase.cs
│   ├── SqliteDatabase.cs
│   ├── MySqlDatabase.cs
│   ├── IAuthService.cs
│   ├── AuthService.cs
│   ├── IProductService.cs
│   └── ProductService.cs
├── ViewModels/          # ViewModels MVVM
│   ├── BaseViewModel.cs
│   ├── LoginViewModel.cs
│   └── ProductListViewModel.cs
├── Views/               # Páginas XAML
│   ├── LoginPage.xaml
│   └── ProductListPage.xaml
├── Converters/          # Conversores XAML
│   └── StringNotEmptyConverter.cs
└── Configuration/       # Configurações
    └── DatabaseConfig.cs
```

## Funcionalidades

- ✅ Tela de Login com autenticação
- ✅ Listagem de produtos do cardápio
- ✅ Padrão MVVM completo
- ✅ Injeção de dependências
- ✅ SQLite para desenvolvimento
- ✅ MySQL para produção
- ✅ Navegação com Shell

## Banco de Dados

### Desenvolvimento (SQLite)
- Banco local criado automaticamente
- Dados de exemplo incluídos
- Usuário padrão: `admin` / Senha: `admin123`

### Produção (MySQL)
Configure a string de conexão em `MauiProgram.cs`:
```csharp
var connectionString = "Server=localhost;Database=restaurante;User=root;Password=senha;";
```

## Pacotes NuGet Necessários

```xml
<PackageReference Include="sqlite-net-pcl" Version="1.9.172" />
<PackageReference Include="SQLitePCLRaw.bundle_green" Version="2.1.8" />
<PackageReference Include="MySqlConnector" Version="2.3.7" />
<PackageReference Include="Dapper" Version="2.1.35" />
```

## Como Executar

1. Instale os pacotes NuGet necessários
2. Execute o projeto em modo Debug (usa SQLite)
3. Faça login com: `admin` / `admin123`

## Próximas Funcionalidades

- [ ] Carrinho de compras
- [ ] Finalização de pedidos
- [ ] Histórico de pedidos
- [ ] Gerenciamento de perfil
- [ ] Notificações push
- [ ] Pagamento integrado
