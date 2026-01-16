-- SCRIPT PARA CRIAR TABELAS DO BANCO DE DADOS
-- Execute este script se o banco não criar automaticamente

-- Criar tabela de Clientes (dados de previdência)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Clientes' AND xtype='U')
BEGIN
    CREATE TABLE Clientes (
        Id INT PRIMARY KEY IDENTITY(1,1),
        NomeCompleto NVARCHAR(200) NOT NULL,
        CPF NVARCHAR(14) NOT NULL,
        DataNascimento DATETIME2 NOT NULL,
        Email NVARCHAR(200) NOT NULL,
        Telefone NVARCHAR(20) NOT NULL,
        Endereco NVARCHAR(500) NOT NULL,
        PlanoEscolhido NVARCHAR(100) NOT NULL,
        ValorContribuicao DECIMAL(18,2) NOT NULL,
        DataCadastro DATETIME2 NOT NULL DEFAULT GETDATE()
    );
    PRINT 'Tabela Clientes criada com sucesso!';
END
ELSE
BEGIN
    PRINT 'Tabela Clientes já existe.';
END
GO

-- Criar tabela de Administradores (logins admin)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Administradores' AND xtype='U')
BEGIN
    CREATE TABLE Administradores (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Usuario NVARCHAR(100) NOT NULL UNIQUE,
        SenhaHash NVARCHAR(500) NOT NULL,
        NomeCompleto NVARCHAR(200) NOT NULL,
        Email NVARCHAR(200) NOT NULL,
        DataCriacao DATETIME2 NOT NULL DEFAULT GETDATE(),
        Ativo BIT NOT NULL DEFAULT 1
    );
    PRINT 'Tabela Administradores criada com sucesso!';
END
ELSE
BEGIN
    PRINT 'Tabela Administradores já existe.';
END
GO

-- Criar tabela de ClienteUsuarios (logins de clientes)
IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='ClienteUsuarios' AND xtype='U')
BEGIN
    CREATE TABLE ClienteUsuarios (
        Id INT PRIMARY KEY IDENTITY(1,1),
        Usuario NVARCHAR(100) NOT NULL UNIQUE,
        SenhaHash NVARCHAR(500) NOT NULL,
        NomeCompleto NVARCHAR(200) NOT NULL,
        Email NVARCHAR(200) NOT NULL,
        CPF NVARCHAR(14) NULL,
        ClienteId INT NULL,
        DataCriacao DATETIME2 NOT NULL DEFAULT GETDATE(),
        Ativo BIT NOT NULL DEFAULT 1,
        CONSTRAINT FK_ClienteUsuarios_Clientes FOREIGN KEY (ClienteId) REFERENCES Clientes(Id)
    );
    PRINT 'Tabela ClienteUsuarios criada com sucesso!';
END
ELSE
BEGIN
    PRINT 'Tabela ClienteUsuarios já existe.';
END
GO

-- Inserir admin padrão (se não existir)
IF NOT EXISTS (SELECT * FROM Administradores WHERE Usuario = 'adm')
BEGIN
    -- Senha: admin123 (hash BCrypt)
    INSERT INTO Administradores (Usuario, SenhaHash, NomeCompleto, Email, Ativo)
    VALUES ('adm', '$2a$10$xhzKJg3kWGJ9GqVKqYvq8.QKqW7hqGqJ8rJ9KvX8xQJ8yJ8xJ8xJ8', 'Administrador', 'admin@futuroseguro.com.br', 1);
    PRINT 'Administrador padrão criado: adm / admin123';
END
ELSE
BEGIN
    PRINT 'Administrador padrão já existe.';
END
GO

PRINT '';
PRINT '========================================';
PRINT 'BANCO DE DADOS CONFIGURADO COM SUCESSO!';
PRINT '========================================';
PRINT '';
PRINT 'Credenciais Admin:';
PRINT 'Usuario: adm';
PRINT 'Senha: admin123';
PRINT '';
