create database db;

use db;

Create table Produtos(
sku INT AUTO_INCREMENT PRIMARY KEY,
nome varchar(100) , 
categoria varchar(100),
preco int,
qtd int,
dataCriacao date
);

Create table MovimentacaoEstoque(
nome varchar(100) , 
categoria varchar(100),
preco int,
qtd int,
dataCriacao date
);