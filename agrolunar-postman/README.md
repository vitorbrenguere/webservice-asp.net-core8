# AgroLunar API: coleção do Postman

| Arquivo | Conteúdo |
|---|---|
| `AgroLunar.postman_collection.json` | Coleção com **57 requisições** em 10 pastas, todas com testes automatizados |
| `AgroLunar-Docker.postman_environment.json` | Ambiente para a API no Docker (`http://localhost:8080`) |
| `AgroLunar-Local.postman_environment.json` | Ambiente para a API via `dotnet run` (`http://localhost:5080`) |

## Como usar

1. Suba a API (veja o README em `agrolunar-codigo-fonte`), por exemplo com `docker compose up --build`.
2. No Postman: **Import** → selecione a coleção e os dois ambientes.
3. Selecione o ambiente (**AgroLunar - Docker** ou **AgroLunar - Local**) no canto superior direito.
4. Rode a coleção inteira, **na ordem**, pelo **Collection Runner** (botão *Run*). Também é possível executar requisições avulsas.

> **Login automático:** o *pre-request script* da coleção faz login com o Admin e guarda o JWT na variável `token`,
> renovando-o 1 minuto antes de expirar. Todas as requisições herdam `Bearer {{token}}`.
> As requisições públicas usam *No Auth*, e as da pasta 09 usam o token do Produtor (`{{tokenProdutor}}`).

> **Rate limit:** o login aceita 10 tentativas por minuto por IP. Se rodar a coleção duas vezes seguidas,
> aguarde 1 minuto entre as execuções para não receber `429`.

## Estrutura

| Pasta | Controller | O que demonstra |
|---|---|---|
| 01 - Infra | – | Health check da API e do banco |
| 02 - Auth | `AuthController` | Login JWT, registro (sempre Produtor), senha fraca 400, e-mail duplicado 409, 401 sem token |
| 03 - Talhões | `TalhoesController` | Paginação, filtro, limite de página 400, criação 201 + `Location`, nome duplicado 409, validação, 404 |
| 04 - Leituras e alertas | `LeiturasController` | Ingestão IoT, **alerta automático**, **escalonamento** de severidade, alertas **ESG**, período, leitura no futuro 400 |
| 05 - Previsão + lua | `PrevisaoController` | **Open-Meteo**, cache na segunda chamada, balanço hídrico, fase lunar, horizonte inválido 400 |
| 06 - Recomendação | `RecomendacoesController` | Decisão de irrigação com justificativas e economia, leitura desatualizada, 422 sem leituras |
| 07 - Alertas | `AlertasController` | Listagem paginada e filtrada, resumo, resolução auditável, 409 ao resolver de novo |
| 08 - Relatório ESG | `RelatoriosController` | Água/energia/CO₂/custo evitados, selo A–D, detalhe paginado, filtro por talhão, período inválido 400 |
| 09 - Segurança | – | Isolamento por proprietário (404), exclusão só para Admin (403), token inválido (401) |
| 10 - Limpeza | `TalhoesController` | Remove os dados criados pela execução |

## Testes em cada requisição

- **Status HTTP** esperado (200, 201, 204, 400, 401, 403, 404, 409, 422).
- **Contrato e regras de negócio**, por exemplo: envelope de paginação, ordenação, isolamento por dono, totais do relatório e severidade escalonada.
- **Testes globais da coleção:** tempo de resposta abaixo de 5 s e, para qualquer erro, corpo no padrão **ProblemDetails (RFC 7807)**.

Também é possível rodar pela linha de comando com o [Newman](https://github.com/postmanlabs/newman):

```bash
npx newman run AgroLunar.postman_collection.json -e AgroLunar-Docker.postman_environment.json
```
