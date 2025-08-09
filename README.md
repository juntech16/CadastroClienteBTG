# Cadastro de Clientes - MAUI App

Sistema de Cadastro de Clientes desenvolvido em .NET MAUI, implementando operações CRUD (Criar, Ler, Atualizar, Deletar) com persistência de dados utilizando SQLite.

## Tecnologias Utilizadas

- .NET MAUI (versão 9)
- SQLite para persistência de dados
- Padrão MVVM (Model-View-ViewModel)
- Injeção de Dependência

## Funcionalidades

- Lista de clientes com nome completo
- Adição de novos clientes
- Edição de clientes existentes
- Exclusão de clientes
- Persistência de dados com SQLite
- Validação de dados de entrada

## Estrutura do Projeto

- **Models**: Contém a classe `Cliente` com propriedades como Nome, Sobrenome, Idade e Endereço
- **ViewModels**: Implementa a lógica de apresentação seguindo o padrão MVVM
- **Views**: Interfaces de usuário para listagem e detalhes de clientes
- **Services**: Implementação de serviços para acesso a dados com SQLite

## Screenshots

![Tela Principal](./screenshot.png)
(Adicione um screenshot da aplicação aqui)

## Como Executar

1. Clone o repositório
2. Abra a solução no Visual Studio 2022
3. Compile e execute o projeto para Windows (o foco deste projeto é a plataforma Windows)

## Requisitos Implementados

- [x] Padrão MVVM
- [x] CRUD completo (Create, Read, Update, Delete)
- [x] Interface de usuário responsiva
- [x] Injeção de dependência
- [x] Persistência de dados com SQLite
- [x] Validação de dados
- [x] Janela principal dimensionada

## Autor

[Seu Nome]

## Licença

Este projeto está sob a licença [MIT](LICENSE).
