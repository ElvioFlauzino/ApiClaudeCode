# API de Produtos

[![Testes](https://github.com/ElvioFlauzino/ApiClaudeCode/actions/workflows/testes.yml/badge.svg?branch=main)](https://github.com/ElvioFlauzino/ApiClaudeCode/actions/workflows/testes.yml)

Web API em ASP.NET Core para gerenciar produtos, feita com Minimal APIs, Entity Framework Core e SQLite, e organizada em camadas segundo a Clean Architecture.

## Como executar

Pré-requisito: [.NET SDK 11](https://dotnet.microsoft.com/download).

```bash
git clone https://github.com/ElvioFlauzino/ApiClaudeCode.git
cd ApiClaudeCode
dotnet run
```

A API sobe em `http://localhost:5267`, e o Swagger UI fica em `http://localhost:5267/swagger` (somente em desenvolvimento).

Na primeira execução, o banco `produtos.db` é criado com 3 produtos de exemplo. Para usar outro arquivo, altere `ConnectionStrings:DefaultConnection` em `appsettings.json`.

> O projeto não usa migrations. Se você alterar o modelo ou o seed, apague o `produtos.db` para que ele seja recriado. Os dados cadastrados serão perdidos.

## Testes

```bash
dotnet test
```

Os testes usam xUnit e se dividem em:

- **Unitários:** a entidade `Produto` e o `ProdutoService`, com um repositório em memória no lugar do banco.
- **De integração:** os endpoints, com a API completa e um banco SQLite em memória exclusivo por teste. O `produtos.db` não é usado.

No Visual Studio, abra o `ApiClaudeCode.slnx` e use **Teste → Gerenciador de Testes**. O F5 inicia a API, não os testes.

## Endpoints

| Método | Rota | Descrição | Sucesso | Erros |
|---|---|---|---|---|
| GET | `/api/produtos` | Lista os produtos | 200 | |
| GET | `/api/produtos/{id}` | Busca um produto | 200 | 404 |
| POST | `/api/produtos` | Cria um produto | 201 | 400 |
| PUT | `/api/produtos/{id}` | Atualiza um produto | 200 | 400, 404 |
| DELETE | `/api/produtos/{id}` | Remove um produto | 204 | 404 |

Corpo do `POST` e do `PUT`:

```json
{
  "name": "Mouse sem fio",
  "descricao": "Mouse óptico 1600 DPI",
  "preco": 89.90,
  "estoque": 25
}
```

O arquivo `ApiClaudeCode.http` traz requisições prontas para o Visual Studio e o VS Code (com a extensão REST Client).

## Regras de negócio

| Campo | Regra |
|---|---|
| `name` | Obrigatório, até 100 caracteres |
| `descricao` | Opcional, até 500 caracteres |
| `preco` | Maior que zero |
| `estoque` | Não pode ser negativo |

Quando uma regra é violada, a API responde 400 no formato Problem Details, com o motivo em `detail`:

```json
{
  "title": "Dados inválidos",
  "status": 400,
  "detail": "O preço deve ser maior que zero."
}
```

## Arquitetura

| Pasta | Responsabilidade | Depende de |
|---|---|---|
| `Entities` | Entidades e regras de negócio | Nenhuma camada |
| `Application` | Casos de uso, interfaces e contratos | `Entities` |
| `Data` | EF Core, mapeamento, seed e repositório | `Application`, `Entities` |
| `Endpoints` | Rotas HTTP e tratamento de erros | `Application`, `Entities` |

O `Program.cs` registra os serviços e conecta as camadas.
