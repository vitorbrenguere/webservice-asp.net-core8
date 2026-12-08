# AgroLunar API (.NET 8)

API RESTful do **AgroLunar**, solução AgTech com foco em **ESG** para monitorar talhões agrícolas,
sensores IoT de solo e clima e o **uso sustentável de água** na irrigação
(temas ESG 7, "Acesso à água e preservação de recursos naturais", e 1, "Eficiência e sustentabilidade").

| Item | Tecnologia |
|---|---|
| Framework | ASP.NET Core 8 Web API (`net8.0`) |
| ORM / Banco | Entity Framework Core 8 + **SQLite**, com **Migrations** |
| Segurança | JWT Bearer, papéis (Admin / Agrônomo / Produtor), PBKDF2, rate limiting |
| Erros | Middleware global → `ProblemDetails` (RFC 7807) |
| Documentação | Swagger / OpenAPI com botão *Authorize* |
| Testes | xUnit + `WebApplicationFactory` (testes de integração da API real) |
| Deploy | Dockerfile multi-stage + docker-compose |

---

## 1. Como rodar

### Pré-requisitos
- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0) (ou SDK mais novo **com o runtime ASP.NET Core 8** instalado)
- Docker (opcional)

### Localmente
```bash
dotnet tool restore                     # instala o dotnet-ef 8 local (dotnet-tools.json)
dotnet run --project src/AgroLunar.Api  # aplica as migrations e sobe a API
```
Abra **http://localhost:5080/swagger**.

### Com Docker
```bash
# a partir da raiz da solution
docker build -f src/AgroLunar.Api/Dockerfile -t agrolunar-api .
docker run -p 8080:8080 -e Jwt__Key="uma-chave-secreta-com-pelo-menos-32-caracteres" -v agrolunar-data:/app/data agrolunar-api
```
ou simplesmente:
```bash
docker compose up --build
```
Abra **http://localhost:8080/swagger**. O banco SQLite fica no volume `agrolunar-data`, então os dados persistem entre execuções.

### Usuários de demonstração (seed)

| Papel | E-mail | Senha | Pode |
|---|---|---|---|
| Admin | `admin@agrolunar.com` | `Admin@123` | tudo, inclusive excluir |
| Agrônomo | `agronomo@agrolunar.com` | `Agro@123` | ver e gerenciar todos os talhões |
| Produtor | `produtor@agrolunar.com` | `Produtor@123` | apenas os próprios talhões |

No Swagger: `POST /api/auth/login` → copie o `accessToken` → botão **Authorize** → cole o token.

### Testes
```bash
dotnet test
```

---

## 2. Banco de dados e Migrations

### Por que SQLite?
O enunciado sugere Oracle (FIAP) ou SQL Server. Nesta etapa escolhemos **SQLite** de forma consciente:

- **Zero infraestrutura**: o banco é um arquivo. Quem corrige clona e roda, sem servidor, VPN ou credenciais.
- **Funciona igual no Docker**: o container é autossuficiente, e o arquivo fica num volume persistente.
- **Mesmo recurso de Migrations**: o EF Core trata o SQLite como qualquer outro provedor. O versionamento do schema é idêntico.
- **Testes isolados**: cada classe de teste cria um banco temporário próprio, aplica as migrations e o apaga ao final.

A troca para outro banco fica concentrada em **um ponto**, `Configuration/ServiceCollectionExtensions.cs` (`UseSqlite` → `UseSqlServer`/`UseOracle`).
Nenhum Controller, Service ou Repository muda. Como migrations são específicas de provedor, nesse caso apaga-se a pasta
`Data/Migrations` e roda-se `dotnet ef migrations add InitialCreate` de novo.

### Como as Migrations estão configuradas
- O modelo é definido por **Fluent API** em `Data/Configurations/*Configuration.cs` (tamanhos, índices, FKs, delete behavior, enum como texto).
- A migration inicial fica em `src/AgroLunar.Api/Data/Migrations/` e **é versionada junto com o código** (faz parte da entrega).
- O **seed** (`Data/Seed/DadosIniciais.cs`) entra via `HasData`, ou seja, **dentro da migration**. Os valores são determinísticos
  (datas fixas, hashes de senha pré-calculados), por isso o EF não detecta "mudanças fantasmas" a cada build.
- Na inicialização a API executa `Database.Migrate()`, que cria o banco e aplica o que estiver pendente.
  Para desligar: `Database:AplicarMigrationsNaInicializacao=false`.

### Comandos úteis (rodar na raiz)
```bash
dotnet tool restore                                                                   # dotnet-ef 8.0.x local
dotnet ef migrations add NomeDaMudanca --project src/AgroLunar.Api --output-dir Data/Migrations
dotnet ef database update --project src/AgroLunar.Api                                 # aplica manualmente
dotnet ef migrations list --project src/AgroLunar.Api
dotnet ef migrations script --project src/AgroLunar.Api -o schema.sql                 # gera o SQL para revisão
```
> Se a máquina tiver apenas o runtime .NET 9/10, defina `DOTNET_ROLL_FORWARD=Major` antes dos comandos `dotnet ef`.

### Modelo de dados
```
Usuarios (1) ──< (N) Talhoes (1) ──< (N) LeiturasSensores
  Id, Nome, Email (único),       Id, Nome, Cultura, AreaHectares,       Id, TalhaoId, DataHora,
  SenhaHash, Papel, CriadoEm     Latitude, Longitude, TipoSolo,         UmidadeSolo, TemperaturaAr,
                                 ProprietarioId, CriadoEm               PrecipitacaoMm, ConsumoAguaLitros
```
Índices: `Usuarios.Email` (único), `Talhoes.ProprietarioId`, `Talhoes.Cultura`, `LeiturasSensores(TalhaoId, DataHora)` (composto).

---

## 3. Arquitetura: separação de camadas e MVVM

### Como o MVVM se aplica a uma Web API
Uma API não tem tela. A **View** é a representação JSON que o cliente (app, front-end, Postman) recebe.
O padrão foi mapeado assim:

| MVVM | No projeto | Responsabilidade |
|---|---|---|
| **Model** | `Domain/` + `Services/` + `Repositories/` + `Data/` | Entidades, regras de negócio e persistência. Não conhece HTTP. |
| **ViewModel** | `ViewModels/` | Contratos de entrada (`*Request`, `*Query`) e saída (`*Response`, `PagedResponse<T>`), com as **validações de apresentação**. Expõe só o que a View pode ver: a entidade `Usuario` tem `SenhaHash`, mas o `UsuarioResponse` não. |
| **View** | JSON / Swagger | Serialização da ViewModel. |
| *Binder* | `Controllers/` | Liga a View à ViewModel: recebe a requisição, aciona o Service e devolve o status HTTP. **Sem regra de negócio.** |

Regra de dependência: `Controllers → Services → Repositories → Data`. **Entidades nunca saem pela API.**

### Estrutura de pastas
```
AgroLunar.sln
├── Directory.Build.props            # net8.0, nullable, implicit usings para todos os projetos
├── dotnet-tools.json                # dotnet-ef 8 fixado
├── docker-compose.yml
├── src/AgroLunar.Api/
│   ├── Controllers/                 # View binders: AuthController, TalhoesController, LeiturasController
│   ├── ViewModels/                  # Request/Response/Query + validação + mapeamentos entidade→ViewModel
│   ├── DTOs/                        # objetos internos Service↔Repository (PagedResult<T>, filtros)
│   ├── Services/                    # regras de negócio (interface + implementação)
│   ├── Repositories/                # acesso a dados com EF Core, paginação no banco
│   ├── Data/                        # DbContext, Configurations (Fluent API), Seed, Migrations
│   ├── Domain/                      # Entidades, Enums, Exceções de domínio
│   ├── Security/                    # JWT, hash de senha, usuário atual, papéis/policies
│   ├── Middleware/                  # GlobalExceptionHandler → ProblemDetails
│   ├── Configuration/               # registro de DI por camada (Program.cs enxuto)
│   ├── Program.cs
│   └── Dockerfile
└── tests/AgroLunar.Api.Tests/       # xUnit: um teste 200 OK por controller, mais cenários de erro
```

---

## 4. Requisitos técnicos atendidos

### Segurança
- **JWT Bearer** (HMAC-SHA256) com validação de issuer, audience, assinatura e expiração. A chave é validada na subida (mínimo de 32 caracteres) e deve ser sobrescrita em produção com a variável `Jwt__Key`.
- **Autorização em camadas**:
  1. `[Authorize]` em todos os endpoints de negócio;
  2. policy `SomenteAdmin` para exclusões;
  3. **regra de propriedade** no Service: o Produtor só acessa os próprios talhões. Recurso de outro usuário retorna **404** (e não 403), para não revelar que o id existe.
- Senhas com **PBKDF2-SHA256** (100 mil iterações, salt aleatório, comparação em tempo constante).
- O registro público sempre cria **Produtor**: não há escalonamento de privilégio pela API.
- **Rate limiting** em `/api/auth/*` (10 tentativas/min por IP) contra força bruta.
- Container roda como **usuário não-root**.

### Validação e tratamento de exceções
- **DataAnnotations** nos ViewModels (faixas físicas plausíveis, e-mail, força de senha, confirmação) e **`IValidatableObject`**
  para regras que cruzam campos (período `de ≤ ate`, leitura não pode estar no futuro). `[ApiController]` devolve **400 `ValidationProblemDetails`** automaticamente.
- **Middleware global** (`Middleware/GlobalExceptionHandler.cs`, plugado via `app.UseExceptionHandler()`): exceções de domínio viram
  `ProblemDetails` com o status correto (404, 409, 422, 401, 403). Erros inesperados viram 500 com `traceId`, **sem vazar stack trace** fora de Development.
- `UseStatusCodePages()` também padroniza 401/403 em `ProblemDetails`.

### Paginação e otimização de consultas
- Toda listagem aceita `?pagina=1&tamanhoPagina=20` (máximo **100**, validado) e devolve metadados:
  `totalItens`, `totalPaginas`, `temProximaPagina`, `temPaginaAnterior`.
- A paginação acontece **no banco** (`COUNT` + `LIMIT/OFFSET`), nunca em memória.
- `AsNoTracking()` em todas as leituras, ordenação estável (`ThenBy(Id)`) e **índices** alinhados aos filtros usados.
- Checagens de acesso usam `EXISTS` (`AnyAsync`) em vez de carregar a entidade inteira.

---

## 5. Endpoints (Fase 1)

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| POST | `/api/auth/registrar` | – | Cria conta de Produtor e devolve o token |
| POST | `/api/auth/login` | – | Login e emissão de JWT |
| GET | `/api/auth/me` | JWT | Perfil do usuário logado |
| GET | `/api/talhoes` | JWT | Lista paginada (`cultura`, `busca`) |
| GET | `/api/talhoes/{id}` | JWT | Detalhe |
| POST | `/api/talhoes` | JWT | Cadastro |
| PUT | `/api/talhoes/{id}` | JWT | Atualização |
| DELETE | `/api/talhoes/{id}` | Admin | Exclusão (cascata nas leituras) |
| GET | `/api/talhoes/{id}/leituras` | JWT | Leituras paginadas (`de`, `ate`) |
| GET | `/api/talhoes/{id}/leituras/{leituraId}` | JWT | Detalhe da leitura |
| POST | `/api/talhoes/{id}/leituras` | JWT | Ingestão de leitura IoT |
| GET | `/health` | – | Health check (inclui o banco) |

> **Fase 2 (planejada):** previsões, recomendações de irrigação, alertas automáticos e relatórios de economia
> hídrica/ESG por talhão. São os endpoints avançados que trazem o valor de negócio do AgroLunar.

---

## 6. Testes

`tests/AgroLunar.Api.Tests` sobe a **API real em memória** (`WebApplicationFactory<Program>`), com um banco SQLite temporário
criado pelas próprias migrations. Cada controller tem o teste pedido no enunciado (`EnsureSuccessStatusCode()` → 200),
além de cenários de segurança, validação e paginação:

- `AuthControllerTests`: login 200, `/me` 200, senha errada 401, senha fraca 400, e-mail duplicado 409
- `TalhoesControllerTests`: listagem 200, sem token 401, isolamento por proprietário, limites de paginação 400, exclusão como Produtor 403
- `LeiturasControllerTests`: listagem 200, metadados e ordem da paginação, filtro por período, leitura no futuro 400
- `Pbkdf2SenhaHasherTests`: hash/verificação e conferência dos hashes do seed
