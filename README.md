
# 📦 API de Rastreamento Logístico – Encomendas

## 📘 Descrição

A API de Encomendas é um serviço REST desenvolvido em **ASP.NET Core**, responsável pelo gerenciamento completo de encomendas dentro de um sistema logístico.

Ela permite realizar operações de:

* 📄 Consulta de encomendas
* 🔍 Busca por ID
* ➕ Cadastro de novas encomendas
* ✏️ Atualização de dados
* ❌ Remoção de registros

---

## 🧱 Arquitetura

O projeto segue o padrão em camadas:

* **Controller** → Recebe requisições HTTP
* **Service** → Contém regras de negócio
* **Model** → Representação dos dados

---

## 🚀 Endpoints da API

### 🔹 Listar todas as encomendas

```
GET /api/encomenda
```

**Resposta:**

```json
200 OK
[
  {
    "id": 1,
    "descricao": "Produto X",
    "status": "Em transporte"
  }
]
```

---

### 🔹 Buscar encomenda por ID

```
GET /api/encomenda/{id}
```

**Parâmetro:**

* `id` (int) → Identificador da encomenda

**Respostas:**

```json
200 OK
{
  "id": 1,
  "descricao": "Produto X",
  "status": "Entregue"
}
```

```json
404 Not Found
```

---

### 🔹 Criar nova encomenda

```
POST /api/encomenda
```

**Body:**

```json
{
  "descricao": "Novo produto",
  "status": "Pendente"
}
```

**Resposta:**

```json
201 Created
```

---

### 🔹 Atualizar encomenda

```
PUT /api/encomenda/{id}
```

**Regras:**

* O `id` da URL deve ser igual ao `id` do objeto

**Body:**

```json
{
  "id": 1,
  "descricao": "Produto atualizado",
  "status": "Em transporte"
}
```

**Respostas:**

```json
204 No Content
400 Bad Request
404 Not Found
```

---

### 🔹 Deletar encomenda

```
DELETE /api/encomenda/{id}
```

**Respostas:**

```json
204 No Content
404 Not Found
```

---

## ⚙️ Tecnologias Utilizadas

* .NET 6 ou superior
* ASP.NET Core Web API
* C#
* Entity Framework Core (opcional no projeto)

---

## ▶️ Como Executar o Projeto

### ✅ Pré-requisitos

* Ter instalado:

  * [.NET SDK 6+](https://dotnet.microsoft.com/download)
  * Visual Studio ou VS Code

---

### 📥 Passo a passo

1. **Clonar o repositório**

```bash
git clone https://github.com/seu-usuario/seu-repositorio.git
```

2. **Acessar a pasta do projeto**

```bash
cd ApiRestreamentoLogistica
```

3. **Restaurar dependências**

```bash
dotnet restore
```

4. **Executar o projeto**

```bash
dotnet run
```

---

### 🌐 Acessar a API

Após executar, acesse:

```
https://localhost:5001/swagger
```

ou

```
http://localhost:5000/swagger
```

---

## 🧪 Testes

Você pode testar os endpoints utilizando:

* Swagger (já integrado)
* Postman
* Insomnia

---

## 📌 Observações

* A API segue o padrão RESTful
* Retornos HTTP são utilizados corretamente (200, 201, 204, 400, 404)
* Métodos assíncronos para melhor performance

---

## 👨‍💻 Autor

Desenvolvido por **Danilo da Silva Santos**


