# Guia de Instalação - Sistema Restaurante Planalto

## Pré-requisitos

- Visual Studio 2022 (versão 17.8 ou superior)
- .NET 10.0 SDK
- Workload .NET MAUI instalado

## Passo a Passo

### 1. Restaurar Pacotes NuGet

Abra o terminal na pasta do projeto e execute:

```bash
dotnet restore
```

Ou no Visual Studio: Clique com botão direito na solução → "Restore NuGet Packages"

### 2. Pacotes Instalados

O projeto já inclui as seguintes dependências no arquivo `.csproj`:

```xml
<PackageReference Include="sqlite-net-pcl" Version="1.9.172" />
<PackageReference Include="SQLitePCLRaw.bundle_green" Version="2.1.8" />
<PackageReference Include="MySqlConnector" Version="2.3.7" />
<PackageReference Include="Dapper" Version="2.1.35" />
```

### 3. Configuração do Banco de Dados

#### Desenvolvimento (SQLite) - Padrão
Não requer configuração adicional. O banco será criado automaticamente em:
- Windows: `C:\Users\[Usuario]\AppData\Local\Packages\[AppId]\LocalState\restaurante.db3`
- Android: `/data/data/com.companyname.planalto/files/restaurante.db3`

#### Produção (MySQL)
Edite o arquivo `MauiProgram.cs` na linha 18:

```csharp
var connectionString = "Server=SEU_SERVIDOR;Database=restaurante;User=SEU_USUARIO;Password=SUA_SENHA;";
```

### 4. Compilar o Projeto

```bash
dotnet build
```

### 5. Executar

#### Windows
```bash
dotnet build -t:Run -f net10.0-windows10.0.19041.0
```

#### Android
```bash
dotnet build -t:Run -f net10.0-android
```

#### iOS/Mac
```bash
dotnet build -t:Run -f net10.0-ios
```

Ou simplesmente pressione F5 no Visual Studio.

## Credenciais Padrão

- Usuário: `admin`
- Senha: `admin123`

## Estrutura de Pastas Criadas

```
Planalto/
├── Configuration/       # Configurações do app
├── Converters/         # Conversores XAML
├── Models/             # Modelos de dados
├── Services/           # Serviços e lógica de negócio
├── ViewModels/         # ViewModels MVVM
└── Views/              # Páginas XAML
```

## Troubleshooting

### Erro: "SQLite.SQLiteException: no such table"
- Desinstale o app do dispositivo/emulador
- Limpe a solução: `dotnet clean`
- Recompile: `dotnet build`

### Erro: "MySqlConnector.MySqlException: Unable to connect"
- Verifique se o MySQL está rodando
- Confirme as credenciais no `MauiProgram.cs`
- Teste a conexão com MySQL Workbench

### Erro de compilação XAML
- Limpe e reconstrua: `dotnet clean && dotnet build`
- Feche e reabra o Visual Studio

## Próximos Passos

Após a instalação bem-sucedida:

1. Faça login com as credenciais padrão
2. Explore o cardápio de produtos
3. Personalize os produtos no banco de dados
4. Configure o MySQL para produção

## Suporte

Para problemas ou dúvidas, consulte:
- [Documentação .NET MAUI](https://learn.microsoft.com/dotnet/maui/)
- [SQLite-net](https://github.com/praeclarum/sqlite-net)
- [MySqlConnector](https://mysqlconnector.net/)
