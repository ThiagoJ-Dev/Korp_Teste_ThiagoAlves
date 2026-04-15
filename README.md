# 💼 Sistema de Emissão de Notas Fiscais

Projeto desenvolvido como parte de teste técnico, utilizando Angular no frontend e C# com ASP.NET Core no backend, seguindo arquitetura baseada em microsserviços.

---

# 📌 Objetivo

Desenvolver uma aplicação completa para emissão de notas fiscais, contemplando:

- Cadastro de produtos
- Criação de notas fiscais
- Impressão de notas
- Atualização automática de estoque
- Comunicação entre microsserviços
- Persistência em banco de dados

Além disso, apresentar detalhamento técnico conforme solicitado no desafio.

---

# 🧱 Arquitetura do Sistema

O sistema foi estruturado em dois microsserviços independentes:

## 🟦 Serviço de Estoque
Responsável por:
- Cadastro de produtos
- Controle de saldo

## 🟩 Serviço de Faturamento
Responsável por:
- Criação de notas fiscais
- Gerenciamento de itens
- Impressão de notas
- Comunicação com o serviço de estoque

Cada serviço possui seu próprio banco de dados, garantindo separação de responsabilidades e simulação de ambiente distribuído.

---

# 🗄 Banco de Dados

Foram utilizados dois bancos SQL Server:

- **EstoqueDB**
  - Produtos

- **FaturamentoDB**
  - Notas
  - Itens
  - Idempotencias

---

# ⚙️ Tecnologias Utilizadas

## Frontend
- Angular
- Angular Material
- RxJS

## Backend
- C#
- ASP.NET Core
- Entity Framework Core
- LINQ

## Banco de Dados
- SQL Server

---

# 🔧 COMO EXECUTAR O PROJETO

## 🗄 1. Criar os bancos de dados

Execute no SQL Server:

```sql
CREATE DATABASE EstoqueDB;
CREATE DATABASE FaturamentoDB;
```


## 2. Configurar Connection String
Estoque Service (appsettings.json)
"ConnectionStrings": {
  "DefaultConnection": "Server=SEU_SERVIDOR;Database=EstoqueDB;Trusted_Connection=True;TrustServerCertificate=True;"
}

Faturamento Service (appsettings.json)
"ConnectionStrings": {
  "DefaultConnection": "Server=SEU_SERVIDOR;Database=FaturamentoDB;Trusted_Connection=True;TrustServerCertificate=True;"
}

## 🧱 3. Criar as tabelas

Execute:

update-database

## ▶️ 4. Executar Backend

Em dois terminais:

Estoque
dotnet run


Faturamento
dotnet run

## 🌐 5. Executar Frontend
cd frontend
npm install
ng serve

# Acesse:

http://localhost:4200
