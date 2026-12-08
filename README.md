# AgroLunar

Solução AgTech com foco em **ESG** para monitorar talhões agrícolas, sensores IoT de solo e clima e
o **uso sustentável de água** na irrigação. Desenvolvida em **ASP.NET Core 8** para o desafio
*WebService com ASP.NET Core 8* (FIAP).

## Funcionalidades

- 🌦️ **Previsão do tempo por talhão:** integração com a Open-Meteo, com cache, resiliência e fallback para os sensores, mais o calendário lunar
- 💧 **Recomendação de irrigação:** quanto irrigar hoje, ou se é melhor esperar a chuva, por balanço hídrico
- 🚨 **Alertas automáticos:** estresse hídrico, estresse térmico, consumo excessivo e irrigação em dia de chuva
- 📊 **Relatório ESG:** água, energia, CO₂ e custo evitados em relação à irrigação convencional, com selo de eficiência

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

.NET 8 · ASP.NET Core Web API · Entity Framework Core (SQL Server + Migrations) · Open-Meteo · Polly · JWT · xUnit · Docker
