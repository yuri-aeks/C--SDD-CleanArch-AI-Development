-- DDL: Criação das Tabelas
CREATE TABLE Usuario (
    Id UUID PRIMARY KEY,
    Nome VARCHAR(100) NOT NULL,
    Email VARCHAR(150) UNIQUE NOT NULL,
    DataCadastro TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP
);

CREATE TABLE Categoria (
    Id UUID PRIMARY KEY,
    Nome VARCHAR(50) NOT NULL,
    Ativo BOOLEAN NOT NULL DEFAULT TRUE
);

CREATE TABLE Produto (
    Id UUID PRIMARY KEY,
    CategoriaId UUID NOT NULL REFERENCES Categoria(Id),
    Nome VARCHAR(100) NOT NULL,
    Preco DECIMAL(10, 2) NOT NULL,
    Estoque INT NOT NULL DEFAULT 0
);

CREATE TABLE Pedido (
    Id UUID PRIMARY KEY,
    UsuarioId UUID NOT NULL REFERENCES Usuario(Id),
    DataPedido TIMESTAMP NOT NULL DEFAULT CURRENT_TIMESTAMP,
    Status VARCHAR(20) NOT NULL -- PENDENTE, PAGO, CANCELADO
);

CREATE TABLE ItemPedido (
    Id UUID PRIMARY KEY,
    PedidoId UUID NOT NULL REFERENCES Pedido(Id) ON DELETE CASCADE,
    ProdutoId UUID NOT NULL REFERENCES Produto(Id),
    Quantidade INT NOT NULL,
    PrecoUnitario DECIMAL(10, 2) NOT NULL
);

-- DML: Carga Inicial (Seed)
INSERT INTO Usuario (Id, Nome, Email) VALUES ('d8b9a1f2-e5b1-4c6e-8d5f-1a2b3c4d5e6f', 'Admin Silva', 'admin@loja.com');
INSERT INTO Categoria (Id, Nome) VALUES ('a1b2c3d4-e5f6-4a1b-8c2d-3e4f5a6b7c8d', 'Eletrônicos');
INSERT INTO Produto (Id, CategoriaId, Nome, Preco, Estoque) VALUES ('f1e2d3c4-b5a6-4f1e-8d2c-3b4a5e6f7d8c', 'a1b2c3d4-e5f6-4a1b-8c2d-3e4f5a6b7c8d', 'Notebook Pro', 5500.00, 10);