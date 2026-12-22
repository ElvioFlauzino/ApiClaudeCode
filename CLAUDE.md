
## Project: API de Produtos

## Objetivo

Criar e manter uma web API em ASP.Net Core para gerenciar produtos.

Produto possui :

    Id (Int)
    Name (string)
    Descricao (string) 
    Preco (decimal)
    Estoque (int)

## Tecnologia
    .Net
    ASP.NET Core Web API
    Entity Framework Core
    SQLite
    Minimal APIs

## Diretrizes 

Código deve ser simples e Organizado 
Usar Async/await
Evitar complexibilidade desnecessaria


## Organização

O projeto de ser organizado em pastas:
Entities
Data
Endpoints

## Dominio

As entidades devem:
Ter validações básicas
Representar regras de negocio

## Persistencia

Usar EF Core com SQLite
Configurar DBContext corretamente
Usar EF Core com Fluent API para mapear entidades
Não usar Data Annotations
Definir propriedade obrigatórias e tamanhos de campos via Fluenrt API

## Program Configuration

Instalar o pacote Swashbucle.AspNetCore.SwaggerUI no projeto
**Configurar em 'Program.cs (Development only):**
csharp
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        Options.SwaggerEndpoint("/openapi/v1.json", "<ApiName> API V1");
    })/

   <ApiName> deve ser substituida com o nome atual  da API do projeto

## LaunchSettings
** Regra obrigatoria:** o perfil ativo em 'Properties/launchSettings.json' deve conter as seguintes configurações

'''json
"launchBrowser": true,
"launchUrl": "swagger"

## Mapeamento e Seed das Entidades
O mapeamento das entidades deve ser feito usando Fluent API
Não definir o mapemaento no método OnModelCreating
Criar uma classe de configuração com sufixo 'Configuration' na pasta Configurations'
A classe deve implementar 'IEntityTypeConfiguration<Entidade>'

O seed de dados deve ser definidos usando 'HasData(...)' dentro da classe de configuração
Cada entidade deve possuir exatamente 3 registros no seed

Os dados do seed devem:
Utilizar valores fixos e explicitos
definir o campo Id manualmente 
Não utilizar valores dinamicos  ou aleatorios


## Endpoints

Criar Endpoints:

GET    /api/produtos 
GET    /api/produtos/{id}
POST   /api/produtos
PUT    /api/produtos/{id}
DELETE /api/produtos/{id}


## Evitar
Código desorganizados
Logica de negócio nos endpoints 

