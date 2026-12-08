# AgroLunar API (.NET 8)

API RESTful do **AgroLunar**, solução AgTech com foco em **ESG** para o **uso sustentável de água na agricultura**.
Ela cruza sensores IoT de solo, previsão do tempo e parâmetros agronômicos para dizer **quando e quanto irrigar**,
**alerta** riscos e desperdícios automaticamente e **mede o impacto ambiental** do manejo (água, energia e CO₂ evitados).

Temas ESG atendidos: **7, "Acesso à água e preservação de recursos naturais"** (monitoramento de consumo,
alertas de desperdício, relatórios de impacto hídrico) e **1, "Eficiência energética"** (energia de bombeamento evitada).

| Item | Tecnologia |
|---|---|
| Framework | ASP.NET Core 8 Web API (`net8.0`) |
| ORM / Banco | Entity Framework Core 8 + **SQL Server**, com Migrations versionadas (seed incluso) |
| Integração externa | **Open-Meteo** (previsão do tempo) via `HttpClient` tipado + **Polly** (retry, timeout, circuit breaker) + cache |
| Segurança | JWT Bearer, papéis (Admin / Agrônomo / Produtor), isolamento por proprietário, PBKDF2, rate limiting |
| Erros | Middleware global → `ProblemDetails` (RFC 7807) |
| Documentação | Swagger / OpenAPI com botão *Authorize* |
| Testes | **98 testes** xUnit: integração (`WebApplicationFactory`) + unidade das regras de domínio |
| Deploy | Dockerfile multi-stage + docker-compose |

---

## 1. Funcionalidades avançadas

### 🌦️ 1.1 Previsão do tempo por talhão + calendário lunar
`GET /api/talhoes/{id}/previsao?dias=7`

- Usa a **latitude e longitude do talhão** para consultar a API pública **Open-Meteo**: chuva, temperatura máxima e mínima,
  probabilidade de chuva e **evapotranspiração de referência (ET0)**.
- Calcula o **balanço hídrico** do período (chuva − ET0): um valor negativo indica tendência de déficit.
- **Robustez em camadas:**
  1. *Resiliência HTTP* (`Microsoft.Extensions.Http.Resilience`/Polly): retry com backoff exponencial, timeout por tentativa e total, e circuit breaker;
  2. *Cache em memória* por coordenada e dia (60 min). O campo `fonte` vira `OpenMeteoCache`;
  3. *Fallback automático:* se a API externa falhar, a previsão é **estimada pelas leituras recentes dos sensores**
     (`fonte: LeiturasLocais`), com ET0 calculada pela equação de **Hargreaves-Samani**. Sem leituras nem API, retorna `503`.
- **Calendário lunar** (o "Lunar" do AgroLunar): fase lunar calculada de forma **determinística** (mês sinódico médio),
  com iluminação, próximas lua nova e cheia e a orientação de **manejo tradicional**. É um dado de contexto e **não altera** o cálculo técnico.
  - `fase` traz a posição astronômica em 8 fases (ex.: *Lua Nova*, *Quarto Crescente*);
  - `faseTradicional` traz as 4 fases do calendário agrícola popular, cada uma começando no evento principal
    (ex.: no fim do ciclo, `fase = LuaNova` e `faseTradicional = Minguante`, pois a nova ainda não começou).

### 💧 1.2 Recomendação inteligente de irrigação
`GET /api/talhoes/{id}/recomendacao-irrigacao`

Cruza a **última leitura do solo**, os **parâmetros da cultura** e a **chuva prevista para 48h** num balanço hídrico simplificado (FAO-56):

```
déficit do solo (mm) = (umidade ideal − umidade atual) / 100 × profundidade das raízes
ETc (mm)             = ET0 × Kc (coeficiente da cultura)
chuva efetiva (mm)   = 80% da chuva prevista nas próximas 48h
lâmina (mm)          = déficit + ETc − chuva efetiva       (limitada a 12 mm/dia)
volume (L)           = lâmina × 10.000 × área (ha)         (1 mm em 1 ha = 10 m³)
```

| Decisão | Quando |
|---|---|
| `IrrigarAgora` (prioridade Alta) | Umidade abaixo do mínimo da cultura (estresse hídrico), mesmo com chuva prevista |
| `IrrigarHoje` | Umidade abaixo do ideal e a chuva prevista não cobre o déficit |
| `AdiarIrrigacao` | Há déficit, mas a chuva prevista deve cobri-lo: **economia total de água** |
| `NaoIrrigar` | Umidade adequada ou acima do máximo (irrigar causaria encharcamento) |

A resposta traz **justificativas em linguagem natural**, a **economia em relação à irrigação convencional**,
um aviso de **leitura desatualizada** (mais de 48h) e a fase lunar como contexto.
Para culturas sem cadastro, usa parâmetros genéricos e avisa.

### 🚨 1.3 Alertas automáticos
`GET /api/alertas` · `GET /api/alertas/resumo` · `GET /api/alertas/{id}` · `PATCH /api/alertas/{id}/resolver`

Cada `POST /api/talhoes/{id}/leituras` avalia a leitura contra as regras da cultura e **gera alertas na mesma transação**:

| Tipo | Regra | Dimensão |
|---|---|---|
| `UmidadeCritica` | Umidade < mínimo (Alta se mais de 5 pontos abaixo) | Agronômica |
| `ExcessoUmidade` | Umidade > máximo | Agronômica / ESG |
| `EstresseTermico` | Temperatura > tolerado (Alta se mais de 3 °C acima) | Agronômica |
| `ConsumoExcessivo` | Consumo > 120% da irrigação convencional | **ESG** |
| `IrrigacaoDesnecessaria` | Irrigou num dia com ≥ 10 mm de chuva | **ESG** |

- **Deduplicação:** enquanto houver alerta aberto do mesmo tipo no talhão, não se cria outro.
- **Escalonamento:** se a nova leitura for mais grave, o alerta aberto tem a severidade elevada e volta em `alertasEscalonados`.
- **Resolução auditável:** registra quem resolveu, quando e o que foi feito. Resolver de novo retorna `409`.
- **Resumo** para painel: alertas abertos por severidade e tipo, agregados no banco (`GROUP BY`).

### 📊 1.4 Relatório ESG de eficiência hídrica
`GET /api/relatorios/esg-hidrico?de=2026-11-01&ate=2026-11-30`

Compara o **consumo real** (sensores) com a **irrigação convencional por calendário fixo** e converte a economia em impacto:

```
convencional (L) = lâmina convencional da cultura (mm/dia) × 10.000 × área × dias monitorados
economia (L)     = convencional − consumo real
energia (kWh)    = economia (m³) × 0,5 kWh/m³        (bombeamento)
CO₂ (kg)         = energia × 0,0385 kg/kWh           (fator médio da rede elétrica)
custo (R$)       = energia × R$ 0,75/kWh
```

- **Selo de eficiência:** A (≥ 40%), B (≥ 25%), C (≥ 10%), D (< 10% ou consumo acima do convencional).
- **Totais consolidados** e **detalhe paginado por talhão**: umidade média, chuva, dias de chuva aproveitados, L/ha/dia e alertas ESG.
- Agregação feita **no banco** (`GROUP BY` + `OFFSET/FETCH`): milhares de leituras viram uma linha por talhão.
- As premissas ficam na seção `Esg` do `appsettings.json` e voltam na resposta, por transparência.

---

## 2. Como rodar

### Pré-requisitos
- [.NET SDK 8](https://dotnet.microsoft.com/download/dotnet/8.0) (ou SDK mais novo **com o runtime ASP.NET Core 8** instalado)
- **Docker Desktop** (recomendado: sobe API + SQL Server com um comando) **ou** um SQL Server local (LocalDB / Express / Developer)

### Opção 1: Docker (recomendado)
```bash
# a partir da pasta agrolunar-codigo-fonte
docker compose up --build
```
Sobe dois containers: **SQL Server 2022** (`sqlserver`, porta 1433, dados no volume `agrolunar-sqldata`) e a **API** (`api`, porta 8080).
A API só inicia depois que o healthcheck do banco passa, e aplica as migrations sozinha.
Abra **http://localhost:8080/swagger**.

> A senha do `sa` tem um valor padrão de desenvolvimento. Para trocar: `SA_PASSWORD="OutraSenha@123" docker compose up --build`.

### Opção 2: `dotnet run` com SQL Server local
A connection string padrão (`appsettings.json`) aponta para o **LocalDB**, que vem com o Visual Studio:
```
Server=(localdb)MSSQLLocalDB;Database=AgroLunar;Trusted_Connection=True;TrustServerCertificate=True
```
```bash
dotnet tool restore                     # instala o dotnet-ef 8 local (dotnet-tools.json)
dotnet run --project src/AgroLunar.Api  # cria o banco, aplica as migrations e sobe a API
```
Abra **http://localhost:5080/swagger**.

Sem LocalDB? Suba só o banco do compose e aponte a API para ele:
```bash
docker compose up -d sqlserver
ConnectionStrings__DefaultConnection="Server=localhost,1433;Database=AgroLunar;User Id=sa;Password=AgroLunar@2026!;TrustServerCertificate=True"   dotnet run --project src/AgroLunar.Api
```

### Usuários de demonstração (seed)

| Papel | E-mail | Senha | Pode |
|---|---|---|---|
| Admin | `admin@agrolunar.com` | `Admin@123` | tudo, inclusive excluir |
| Agrônomo | `agronomo@agrolunar.com` | `Agro@123` | ver e gerenciar todos os talhões |
| Produtor | `produtor@agrolunar.com` | `Produtor@123` | apenas os próprios talhões (1 e 2) |

No Swagger: `POST /api/auth/login` → copie o `accessToken` → botão **Authorize** → cole o token.

> As leituras de demonstração cobrem **01 a 30/11/2026**. Use esse período no relatório ESG.

### Testes
```bash
dotnet test
```
Os testes **não precisam de SQL Server nem de internet**:
- cada classe de teste sobe a API real com um banco **SQLite temporário** próprio, criado a partir do **mesmo modelo EF** (`EnsureCreated`) e apagado no final;
- a Open-Meteo é simulada por um `HttpMessageHandler` falso, inclusive no cenário "fora do ar".

---

## 3. Banco de dados e Migrations

### SQL Server
O enunciado pede Oracle (FIAP) ou SQL Server local. A API usa **SQL Server** pelo provider `Microsoft.EntityFrameworkCore.SqlServer`:

- **Docker-first**: o `docker-compose.yml` sobe um SQL Server 2022 com healthcheck. Quem corrige não precisa instalar banco nem ter VPN/credenciais da FIAP.
- **Resiliência de conexão**: `EnableRetryOnFailure` refaz operações em falhas transitórias, como o banco ainda subindo no container.
- **Integridade no banco**: FKs com `ON DELETE` explícito, índices únicos (e-mail, nome de cultura) e índices compostos para as consultas mais usadas.
  Violações de unicidade/FK (`SqlException` 2601, 2627 e 547) viram **409 ProblemDetails** no handler global.
- **Sem múltiplos caminhos de cascata**: o SQL Server não aceita dois caminhos de `CASCADE` até a mesma tabela.
  Por isso `Alertas → LeiturasSensores` é `NO ACTION`, e ao excluir um talhão o serviço remove os alertas dele explicitamente, na **mesma transação** (`SaveChanges`).

O provider fica em **um ponto**, `Configuration/ServiceCollectionExtensions.cs` (`UseSqlServer`). Nenhum Controller, Service ou Repository depende dele.

### Evolução do schema (Migrations)

| Migration | O que faz |
|---|---|
| `InitialCreate` | Tabelas `Usuarios`, `Talhoes`, `LeiturasSensores`, `CulturasParametros` e `Alertas`, com FKs, índices e o seed completo (3 usuários, 3 talhões, 90 leituras, 6 culturas e alertas de demonstração) |

> Durante o desenvolvimento o schema evoluiu em 3 migrations (base, parâmetros de cultura, alertas). Na troca para SQL Server elas foram
> consolidadas em uma `InitialCreate` específica do provedor. Novas mudanças entram como migrations incrementais (comandos abaixo).

- O modelo é definido por **Fluent API** em `Data/Configurations/` (tamanhos, índices, FKs, delete behavior, enums).
- O **seed** entra via `HasData`, dentro das migrations. É **determinístico** (datas fixas, hashes de senha pré-calculados,
  mensagens formatadas sempre em pt-BR), por isso o EF não detecta "mudanças fantasmas".
- Os alertas de demonstração são gerados pelas **mesmas regras** da API, aplicadas às leituras do seed.
- A API executa `Database.Migrate()` na inicialização. Para desligar: `Database:AplicarMigrationsNaInicializacao=false`.

### Comandos úteis (rodar na pasta agrolunar-codigo-fonte)
```bash
dotnet tool restore
dotnet ef migrations list --project src/AgroLunar.Api
dotnet ef database update --project src/AgroLunar.Api
dotnet ef migrations add NomeDaMudanca --project src/AgroLunar.Api --output-dir Data/Migrations
dotnet ef migrations script --project src/AgroLunar.Api -o schema.sql   # SQL para revisão
```
> Se a máquina tiver apenas o runtime .NET 9/10, defina `DOTNET_ROLL_FORWARD=Major` antes dos comandos `dotnet ef`.

### Modelo de dados
```
Usuarios ──< Talhoes ──< LeiturasSensores
                │              │
                └──────< Alertas >┘ (leitura que disparou)

CulturasParametros (referência por nome de cultura: umidade mín./ideal/máx., temp. máx., Kc, raízes, lâmina convencional)
```

---

## 4. Arquitetura: separação de camadas e MVVM

### Como o MVVM se aplica a uma Web API
Uma API não tem tela. A **View** é a representação JSON consumida pelo cliente (app, front-end, Postman):

| MVVM | No projeto | Responsabilidade |
|---|---|---|
| **Model** | `Domain/` + `Services/` + `Repositories/` + `Data/` + `Integrations/` | Entidades, regras de negócio, persistência e integrações. Não conhece HTTP. |
| **ViewModel** | `ViewModels/` | Contratos de entrada (`*Request`, `*Query`) e saída (`*Response`), com **validações de apresentação**. Expõe só o que a View pode ver. |
| **View** | JSON / Swagger | Serialização da ViewModel. |
| *Binder* | `Controllers/` | Liga a View à ViewModel: recebe a requisição, aciona o Service e devolve o status. **Sem regra de negócio.** |

**Regras de domínio puras** (`Domain/Agronomia/`): `MotorIrrigacao`, `RegrasDeAlerta`, `CalculadoraEsg`, `CalendarioLunar`
e `Evapotranspiracao` são funções sem I/O, testadas isoladamente. Os Services só **orquestram**: buscam dados,
chamam a regra e montam a ViewModel.

### Estrutura de pastas
```
agrolunar-codigo-fonte/
├── AgroLunar.sln
├── Directory.Build.props            # net8.0, nullable, implicit usings para todos os projetos
├── dotnet-tools.json                # dotnet-ef 8 fixado
├── docker-compose.yml
├── src/AgroLunar.Api/
│   ├── Controllers/                 # Auth, Talhoes, Leituras, Previsao, Recomendacoes, Alertas, Relatorios
│   ├── ViewModels/                  # Request/Response/Query + validação
│   ├── DTOs/                        # objetos internos Service↔Repository (PagedResult<T>, filtros, agregados)
│   ├── Services/                    # orquestração e regras de aplicação
│   ├── Repositories/                # EF Core: consultas, paginação e agregações no banco
│   ├── Domain/
│   │   ├── Entities/ Enums/ Exceptions/
│   │   └── Agronomia/               # regras puras: irrigação, alertas, ESG, lua, ET0
│   ├── Integrations/Clima/          # cliente Open-Meteo (HTTP resiliente + cache)
│   ├── Data/                        # DbContext, Configurations (Fluent API), Seed, Migrations
│   ├── Security/                    # JWT, hash de senha, usuário atual, papéis/policies
│   ├── Middleware/                  # GlobalExceptionHandler → ProblemDetails
│   ├── Configuration/               # registro de DI por camada
│   ├── Program.cs
│   └── Dockerfile
└── tests/AgroLunar.Api.Tests/
    ├── Controllers/                 # integração: um teste 200 OK por controller + cenários de erro
    ├── Domain/                      # unidade: motor de irrigação, alertas, ESG, calendário lunar
    └── Infraestrutura/              # WebApplicationFactory + Open-Meteo simulada
```

---

## 5. Requisitos técnicos atendidos

### Segurança
- **JWT Bearer** (HMAC-SHA256) com validação de issuer, audience, assinatura e expiração. A chave é validada na subida
  (mínimo de 32 caracteres) e deve ser sobrescrita em produção com `Jwt__Key`.
- **Autorização em camadas:**
  1. `[Authorize]` em todos os endpoints de negócio;
  2. policy `SomenteAdmin` para exclusões;
  3. **isolamento por proprietário** em todos os recursos (talhões, leituras, previsão, recomendação, alertas, relatório):
     o Produtor só enxerga o que é dele. Recurso alheio retorna **404**, para não revelar que o id existe.
- Senhas com **PBKDF2-SHA256** (100 mil iterações, salt aleatório, comparação em tempo constante).
- O registro público sempre cria **Produtor**: não há escalonamento de privilégio pela API.
- **Rate limiting** em `/api/auth/*` (10 tentativas/min por IP). O container roda como **usuário não-root**.

### Validação e tratamento de exceções
- **DataAnnotations** nos ViewModels e **`IValidatableObject`** para regras entre campos (período invertido, período acima de 366 dias,
  leitura no futuro). Entradas inválidas retornam **400 `ValidationProblemDetails`**.
- Opções de configuração (JWT, Open-Meteo, ESG) são **validadas na inicialização** (`ValidateOnStart`).
- **Middleware global** (`GlobalExceptionHandler`): exceções de domínio viram `ProblemDetails` com o status correto
  (404, 409, 422, 503...). Erros inesperados viram 500 com `traceId`, **sem vazar stack trace** fora de Development.

### Paginação e otimização de consultas
- Toda listagem aceita `?pagina=1&tamanhoPagina=20` (máximo **100**) e devolve `totalItens`, `totalPaginas`,
  `temProximaPagina` e `temPaginaAnterior`.
- Paginação **no banco** (`COUNT` + `OFFSET/FETCH`), inclusive sobre consultas agregadas (`GROUP BY`) no relatório ESG.
- `AsNoTracking()` nas leituras, ordenação estável, **índices compostos** alinhados aos filtros
  (`LeiturasSensores(TalhaoId, DataHora)`, `Alertas(TalhaoId, Resolvido, Tipo)`, `Alertas(Resolvido, Severidade, CriadoEm)`).
- **Cache** da previsão externa (por coordenada) e dos parâmetros de cultura (tabela de referência).
- Checagens de existência com `EXISTS` (`AnyAsync`), e leitura + alertas gravados num **único `SaveChanges`** (uma transação).

---

## 6. Endpoints

| Método | Rota | Auth | Descrição |
|---|---|---|---|
| POST | `/api/auth/registrar` | – | Cria conta de Produtor e devolve o token |
| POST | `/api/auth/login` | – | Login e emissão de JWT |
| GET | `/api/auth/me` | JWT | Perfil do usuário logado |
| GET | `/api/talhoes` | JWT | Lista paginada (`cultura`, `busca`) |
| GET / POST / PUT | `/api/talhoes/{id}` | JWT | Detalhe, cadastro e atualização |
| DELETE | `/api/talhoes/{id}` | Admin | Exclusão (cascata) |
| GET | `/api/talhoes/{id}/leituras` | JWT | Leituras paginadas (`de`, `ate`) |
| POST | `/api/talhoes/{id}/leituras` | JWT | Ingestão IoT **+ alertas automáticos** |
| GET | `/api/talhoes/{id}/previsao` | JWT | 🌦️ Previsão (Open-Meteo / cache / fallback) + fase lunar |
| GET | `/api/talhoes/{id}/recomendacao-irrigacao` | JWT | 💧 Decisão e volume de irrigação |
| GET | `/api/alertas` | JWT | 🚨 Alertas paginados (`talhaoId`, `tipo`, `severidade`, `resolvido`) |
| GET | `/api/alertas/resumo` | JWT | 🚨 Painel de alertas abertos |
| GET | `/api/alertas/{id}` | JWT | 🚨 Detalhe |
| PATCH | `/api/alertas/{id}/resolver` | JWT | 🚨 Resolução auditável |
| GET | `/api/relatorios/esg-hidrico` | JWT | 📊 Relatório ESG (`de`, `ate`, `talhaoId`, paginação) |
| GET | `/health` | – | Health check (inclui o banco) |

---

## 7. Testes (98)

| Arquivo | Tipo | O que cobre |
|---|---|---|
| `AuthControllerTests` | Integração | Login **200**, `/me`, senha errada 401, senha fraca 400, e-mail duplicado 409 |
| `TalhoesControllerTests` | Integração | Listagem **200**, isolamento por dono, limites de paginação, exclusão como Produtor 403 |
| `LeiturasControllerTests` | Integração | Listagem **200**, metadados da paginação, filtro por período, validações |
| `PrevisaoControllerTests` | Integração | **200**, coordenadas na URL, **cache**, **fallback com API fora do ar**, 503 sem dados |
| `RecomendacoesControllerTests` | Integração | **200**, irrigar × adiar pela chuva, cultura genérica, 422 sem leituras |
| `AlertasControllerTests` | Integração | **200**, geração automática, deduplicação, **escalonamento**, resolver 200/409, alertas ESG |
| `RelatoriosControllerTests` | Integração | **200**, totais = soma dos talhões, paginação, período padrão, validações |
| `MotorIrrigacaoTests`, `RegrasDeAlertaTests`, `CalculadoraEsgTests`, `CalendarioLunarTests`, `Pbkdf2SenhaHasherTests` | Unidade | Regras de domínio isoladas, com valores calculados à mão |

Cada controller tem o teste pedido no enunciado (`response.EnsureSuccessStatusCode()` → **200**).
