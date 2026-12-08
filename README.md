# AgroLunar

Solução AgTech com foco em **ESG** para monitorar talhões agrícolas, sensores IoT de solo e clima e
o **uso sustentável de água** na irrigação. Desenvolvida em **ASP.NET Core 8** para o desafio
*WebService com ASP.NET Core 8* (FIAP).

## Estrutura do repositório

| Pasta | Conteúdo |
|---|---|
| [`agrolunar-codigo-fonte/`](agrolunar-codigo-fonte/) | Código-fonte da API: solution .NET 8, migrations, testes xUnit, Dockerfile. **Veja o [README da API](agrolunar-codigo-fonte/README.md).** |
| [`agrolunar-postman/`](agrolunar-postman/) | Coleção do Postman para testar os endpoints |

## Início rápido

```bash
cd agrolunar-codigo-fonte
docker compose up --build
# Swagger: http://localhost:8080/swagger
```

## Stack

.NET 8 · ASP.NET Core Web API · Entity Framework Core (SQLite + Migrations) · JWT · xUnit · Docker
