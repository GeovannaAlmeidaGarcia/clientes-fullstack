-- ============================================================
-- Migration inicial: Criação das tabelas Clientes e Enderecos
-- Execute no SQL Server Management Studio ou sqlcmd
-- ============================================================

USE master;
GO

IF NOT EXISTS (SELECT name FROM sys.databases WHERE name = 'ClientesDB')
BEGIN
    CREATE DATABASE ClientesDB;
END
GO

USE ClientesDB;
GO

-- Tabela Clientes
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Clientes')
BEGIN
    CREATE TABLE Clientes (
        Id              INT             IDENTITY(1,1) PRIMARY KEY,
        Nome            NVARCHAR(150)   NOT NULL,
        Email           NVARCHAR(200)   NOT NULL,
        CPF             NVARCHAR(14)    NOT NULL,
        Telefone        NVARCHAR(20)    NOT NULL,
        DataNascimento  DATETIME2       NOT NULL,
        Ativo           BIT             NOT NULL DEFAULT 1,
        CriadoEm        DATETIME2       NOT NULL DEFAULT GETUTCDATE(),
        AtualizadoEm    DATETIME2       NULL,

        CONSTRAINT UQ_Clientes_Email UNIQUE (Email),
        CONSTRAINT UQ_Clientes_CPF   UNIQUE (CPF)
    );

    PRINT 'Tabela Clientes criada com sucesso.';
END
GO

-- Tabela Enderecos
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'Enderecos')
BEGIN
    CREATE TABLE Enderecos (
        Id          INT             IDENTITY(1,1) PRIMARY KEY,
        Logradouro  NVARCHAR(200)   NOT NULL,
        Numero      NVARCHAR(10)    NOT NULL,
        Complemento NVARCHAR(100)   NULL,
        Bairro      NVARCHAR(100)   NOT NULL,
        Cidade      NVARCHAR(100)   NOT NULL,
        Estado      NCHAR(2)        NOT NULL,
        CEP         NVARCHAR(9)     NOT NULL,
        ClienteId   INT             NOT NULL,

        CONSTRAINT FK_Enderecos_Clientes FOREIGN KEY (ClienteId)
            REFERENCES Clientes(Id) ON DELETE CASCADE,

        CONSTRAINT UQ_Enderecos_ClienteId UNIQUE (ClienteId)
    );

    PRINT 'Tabela Enderecos criada com sucesso.';
END
GO

-- Índices de performance
IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Clientes_Nome')
    CREATE INDEX IX_Clientes_Nome ON Clientes(Nome);

IF NOT EXISTS (SELECT * FROM sys.indexes WHERE name = 'IX_Clientes_Ativo')
    CREATE INDEX IX_Clientes_Ativo ON Clientes(Ativo);
GO

-- ============================================================
-- Dados de exemplo
-- ============================================================
INSERT INTO Clientes (Nome, Email, CPF, Telefone, DataNascimento, Ativo)
VALUES
    ('Maria Silva',    'maria@email.com',   '123.456.789-00', '(11) 99999-1111', '1990-05-15', 1),
    ('João Santos',   'joao@email.com',    '987.654.321-00', '(21) 98888-2222', '1985-08-20', 1),
    ('Ana Oliveira',  'ana@email.com',     '456.789.123-00', '(31) 97777-3333', '1995-03-10', 1);

INSERT INTO Enderecos (Logradouro, Numero, Complemento, Bairro, Cidade, Estado, CEP, ClienteId)
VALUES
    ('Rua das Flores', '100', 'Apto 12', 'Centro',       'São Paulo',      'SP', '01310-100', 1),
    ('Av. Atlântica',  '500', NULL,      'Copacabana',   'Rio de Janeiro', 'RJ', '22010-000', 2),
    ('Rua da Bahia',   '200', 'Sala 5',  'Funcionários', 'Belo Horizonte', 'MG', '30160-010', 3);
GO

PRINT 'Script executado com sucesso!';
GO
