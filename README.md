# Previdência Privada - Sistema de Gestão

Um sistema web de gestão de previdência privada desenvolvido em ASP.NET Core 8.0 com Entity Framework Core e SQL Server.

## 📋 Sobre o Projeto

Sistema completo para gerenciamento de planos de previdência privada, permitindo:
- Cadastro e gestão de clientes
- Administração de planos de contribuição
- Controle de usuários (administrativo e clientes)
- Dashboard personalizado por tipo de usuário
- Autenticação e autorização baseada em cookies

## 🛠️ Requisitos

- **.NET 8.0** ou superior
- **SQL Server LocalDB** (incluído com Visual Studio) ou SQL Server
- **Visual Studio 2022** (recomendado) ou **VS Code**
- **Git** (para controle de versão)

## 🚀 Instalação e Execução

### 1. Clonar o repositório
```bash
git clone https://github.com/seu-usuario/PrevidenciaPrivada.git
cd PrevidenciaPrivada
```

### 2. Restaurar dependências
```bash
dotnet restore
```

### 3. Executar o projeto
```bash
dotnet run
```

A aplicação estará disponível em:
- **HTTPS**: https://localhost:55766
- **HTTP**: http://localhost:55767

### 4. Primeiro acesso

O banco de dados é criado automaticamente na primeira execução com um usuário administrador padrão:

**Credenciais de Administrador:**
- **Usuário**: `adm`
- **Senha**: `admin123` (defina uma nova senha após o primeiro login)
- **Email**: `admin@futuroseguro.com.br`

## 📁 Estrutura do Projeto

```
PrevidenciaPrivada/
├── Controllers/              # Controllers MVC
│   ├── AdminController.cs    # Gestão administrativa
│   ├── AuthController.cs     # Autenticação
│   ├── ClienteController.cs  # Gestão de clientes
│   └── HomeController.cs     # Home/Navegação
├── Models/                   # Modelos de dados
│   ├── Administrador.cs
│   ├── Cliente.cs
│   ├── ClienteUsuario.cs
│   └── ViewModels.cs
├── Data/                     # Contexto Entity Framework
│   └── ApplicationDbContext.cs
├── Views/                    # Views Razor (.cshtml)
│   ├── Admin/
│   ├── Auth/
│   ├── Cliente/
│   ├── Home/
│   └── Shared/
├── wwwroot/                  # Arquivos estáticos (CSS, JS, imagens)
├── Program.cs                # Configuração da aplicação
├── appsettings.json          # Configurações
└── PrevidenciaPrivada.csproj # Arquivo do projeto
```

## 🔧 Tecnologias Utilizadas

- **ASP.NET Core 8.0** - Framework web
- **Entity Framework Core 8.0** - ORM
- **SQL Server** - Banco de dados
- **Authentication Cookies** - Autenticação
- **BCrypt.Net-Next** - Hashing de senhas
- **ASP.NET Core Identity** - Gerenciamento de identidades

## 🔐 Configuração do Banco de Dados

A string de conexão está definida em `appsettings.json`:

```json
"ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\mssqllocaldb;Database=PrevidenciaPrivadaDB;Trusted_Connection=true;MultipleActiveResultSets=true"
}
```

Para usar um SQL Server diferente, modifique a string de conexão conforme necessário.

## 🔒 Segurança - Configuração Antes do Deploy

**IMPORTANTE:** Antes de colocar em produção, você DEVE:

1. **Copiar `appsettings.example.json` para `appsettings.json`:**
   ```bash
   cp appsettings.example.json appsettings.json
   ```

2. **Editar `appsettings.json` com suas configurações:**
   - Alterar a senha padrão do admin
   - Configurar a string de conexão correta para produção
   - Adicionar qualquer outra configuração necessária

3. **Garantir que `appsettings.json` NÃO esteja versionado** (verificar `.gitignore`)

4. **Nunca commitar dados sensíveis** como:
   - Senhas
   - Strings de conexão com credenciais
   - Tokens/Chaves de API
   - Informações pessoais

O arquivo `appsettings.example.json` é fornecido como template para que outros desenvolvedores saibam que estrutura usar.

## 👥 Tipos de Usuários

### Administrador
- Acesso ao dashboard administrativo
- Gestão de clientes
- Gestão de usuários administradores
- Visualização de todos os planos cadastrados

### Cliente
- Acesso ao perfil pessoal
- Visualização de planos disponíveis
- Cadastro de novo plano
- Dashboard com informações pessoais

## 📝 Desenvolvendo

### Adicionar novas dependências
```bash
dotnet add package NomeDoPacote
```

### Atualizar banco de dados (se houver migrations)
```bash
dotnet ef database update
```

### Criar nova migration
```bash
dotnet ef migrations add NomeDaMigration
```

## 🐛 Troubleshooting

**Erro de conexão com banco de dados:**
- Verifique se o SQL Server LocalDB está instalado
- Verifique se a string de conexão está correta em `appsettings.json`

**Porta já em uso:**
- Verifique a seção `launchSettings.json` em `Properties/` para mudar as portas padrão

**Dependências não encontradas:**
```bash
dotnet restore
dotnet clean
dotnet build
```

## 📄 Licença

Este projeto é propriedade da empresa. Todos os direitos reservados.

## 👨‍💼 Contribuição

Para contribuir com melhorias, abra uma pull request com uma descrição clara das alterações.

---

**Desenvolvido com ❤️ usando ASP.NET Core**
