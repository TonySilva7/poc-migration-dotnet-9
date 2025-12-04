# Arquitetura: DbContexts + Unit of Work + Repositórios

## 🎯 Visão Geral

Este projeto demonstra uma **arquitetura em camadas** com **padrão Unit of Work** para coordenar múltiplos bancos de dados (3 DbContexts independentes) em uma única requisição HTTP.

```mermaid
graph TB
    subgraph Client["🌐 Cliente HTTP"]
        REQ["GET/POST /api/multi-db/*"]
    end

    subgraph Controller["🎮 Camada de Apresentação"]
        MC["MultiDbDemoController"]
    end

    subgraph Service["📦 Camada de Negócio"]
        ORCH["MultiDbOrchestrator"]
    end

    subgraph UoW["🔄 Unit of Work Pattern"]
        IUW["IUnitOfWork<br/>Interface"]
        UW["UnitOfWork<br/>Implementação"]
    end

    subgraph Repository["📋 Repositórios"]
        REPO["Repository&lt;T&gt;<br/>Genérico"]
    end

    subgraph Contexts["🗄️ DbContexts"]
        PRIMARY["PrimaryDbContext<br/>CatalogDb"]
        AUDIT["AuditDbContext<br/>AuditDb"]
        IDENTITY["IdentityDbContext<br/>IdentityDb"]
    end

    subgraph DB["💾 SQL Server"]
        SQLPRI["CatalogDb<br/>BookCatalog"]
        SQLAUD["AuditDb<br/>AuditLog"]
        SQLID["IdentityDb<br/>UserProfile"]
    end

    REQ -->|requisição| MC
    MC -->|chama método| ORCH
    ORCH -->|injeta| IUW
    IUW -->|implementado por| UW
    UW -->|cria instâncias de| REPO
    REPO -->|usa| PRIMARY
    REPO -->|usa| AUDIT
    REPO -->|usa| IDENTITY
    PRIMARY -->|conecta| SQLPRI
    AUDIT -->|conecta| SQLAUD
    IDENTITY -->|conecta| SQLID

    style Client fill:#e1f5ff
    style Controller fill:#fff3e0
    style Service fill:#f3e5f5
    style UoW fill:#e8f5e9
    style Repository fill:#fce4ec
    style Contexts fill:#ffe0b2
    style DB fill:#c8e6c9
```

---

## 🔗 Fluxo de uma Requisição HTTP

### Exemplo: POST `/api/multi-db/purchase`

```mermaid
sequenceDiagram
    participant Client as 🌐 Cliente
    participant Controller as 🎮 Controller
    participant Orch as 📦 Orchestrator
    participant UoW as 🔄 Unit of Work
    participant Repo as 📋 Repositório
    participant DB as 💾 SQL Server

    Client->>Controller: POST /api/multi-db/purchase<br/>{bookId, email, quantity}
    Controller->>Orch: RecordPurchaseAsync(...)
    
    Orch->>UoW: BeginTransactionAsync()
    activate UoW
    UoW->>DB: BEGIN TRANSACTION
    
    Orch->>Repo: BooksRepository.GetByIdAsync(bookId)
    activate Repo
    Repo->>DB: SELECT * FROM BookCatalog WHERE Id=...
    Repo-->>Orch: BookCatalog object
    deactivate Repo
    
    Orch->>Repo: UsersRepository.GetFirstOrDefaultAsync(...)
    Repo->>DB: SELECT * FROM UserProfile WHERE Email=...
    Repo-->>Orch: UserProfile object
    
    Orch->>Repo: AuditRepository.AddAsync(new AuditLog {...})
    Repo->>DB: INSERT INTO AuditLog (...) VALUES (...)
    
    Orch->>UoW: SaveChangesAsync()
    UoW->>DB: INSERT/UPDATE/DELETE all pending
    
    Orch->>UoW: CommitAsync()
    UoW->>DB: COMMIT TRANSACTION
    deactivate UoW
    
    Orch-->>Controller: Success
    Controller-->>Client: 200 OK
```

---

## 📐 Estrutura de Classes

### 1️⃣ DbContexts (Dados)

```mermaid
graph LR
    subgraph DbContexts
        PRI["<b>PrimaryDbContext</b><br/>------<br/>DbSet&lt;BookCatalog&gt;"]
        AUD["<b>AuditDbContext</b><br/>------<br/>DbSet&lt;AuditLog&gt;"]
        ID["<b>IdentityDbContext</b><br/>------<br/>DbSet&lt;UserProfile&gt;"]
    end

    PRI -->|herda de| BASE["DbContext<br/>EF Core"]
    AUD -->|herda de| BASE
    ID -->|herda de| BASE

    style BASE fill:#e3f2fd
    style PRI fill:#fff9c4
    style AUD fill:#fff9c4
    style ID fill:#fff9c4
```

**Arquivo:** `Data/MultiDb/{PrimaryDbContext.cs, AuditDbContext.cs, IdentityDbContext.cs}`

```csharp
public class PrimaryDbContext : DbContext
{
    public PrimaryDbContext(DbContextOptions<PrimaryDbContext> options) : base(options) { }
    
    public DbSet<BookCatalog> BookCatalogs { get; set; }
    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<BookCatalog>().HasKey(b => b.Id);
    }
}
```

---

### 2️⃣ Repositório Genérico

```mermaid
graph TB
    subgraph Repo["Padrão Repositório"]
        IFACE["&lt;&lt;interface&gt;&gt;<br/><b>IRepository&lt;T&gt;</b><br/>------<br/>+ GetByIdAsync<br/>+ GetFirstOrDefaultAsync<br/>+ GetAllAsync<br/>+ AddAsync<br/>+ UpdateAsync<br/>+ DeleteAsync"]
        
        IMPL["&lt;&lt;class&gt;&gt;<br/><b>Repository&lt;T&gt;</b><br/>------<br/>- _context: DbContext<br/>------<br/>+ GetByIdAsync(id)<br/>+ GetFirstOrDefaultAsync(predicate)<br/>+ ..."]
    end

    IFACE -->|implementado por| IMPL
    IMPL -->|usa| EF["DbContext.Set&lt;T&gt;<br/>EF Core"]

    style IFACE fill:#c8e6c9
    style IMPL fill:#a5d6a7
    style EF fill:#e3f2fd
```

**Arquivo:** `Services/Repositories/IRepository.cs` e `Repository.cs`

```csharp
// ========== IRepository (Contrato) ==========
public interface IRepository<T> where T : class
{
    Task<T?> GetByIdAsync(object id);
    Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
    Task<List<T>> GetAllAsync();
    Task AddAsync(T entity);
    Task UpdateAsync(T entity);
    Task DeleteAsync(T entity);
}

// ========== Repository (Implementação) ==========
public class Repository<T> : IRepository<T> where T : class
{
    private readonly DbContext _context;

    public Repository(DbContext context)
    {
        _context = context;
    }

    public async Task<T?> GetByIdAsync(object id) 
        => await _context.Set<T>().FindAsync(id);

    public async Task<T?> GetFirstOrDefaultAsync(Expression<Func<T, bool>> predicate) 
        => await _context.Set<T>().FirstOrDefaultAsync(predicate);

    public async Task AddAsync(T entity) 
        => await _context.Set<T>().AddAsync(entity);

    // ... outros métodos
}
```

---

### 3️⃣ Unit of Work (Orquestrador de Contextos)

```mermaid
graph TB
    subgraph UoW["Unit of Work Pattern"]
        IFACE["&lt;&lt;interface&gt;&gt;<br/><b>IUnitOfWork</b><br/>------<br/>+ BooksRepository<br/>+ AuditRepository<br/>+ UsersRepository<br/>+ BeginTransactionAsync<br/>+ SaveChangesAsync<br/>+ CommitAsync<br/>+ RollbackAsync<br/>+ DisposeAsync"]
        
        IMPL["&lt;&lt;class&gt;&gt;<br/><b>UnitOfWork</b><br/>------<br/>- _primaryDb<br/>- _auditDb<br/>- _identityDb<br/>- _transaction<br/>- _booksRepository<br/>- _auditRepository<br/>- _usersRepository<br/>------<br/>+ Lazy-load repositories<br/>+ Coordena transações"]
    end

    IFACE -->|implementado por| IMPL
    
    IMPL -->|gerencia| REPO1["Repository&lt;BookCatalog&gt;"]
    IMPL -->|gerencia| REPO2["Repository&lt;AuditLog&gt;"]
    IMPL -->|gerencia| REPO3["Repository&lt;UserProfile&gt;"]
    
    REPO1 -->|usa| CTX1["PrimaryDbContext"]
    REPO2 -->|usa| CTX2["AuditDbContext"]
    REPO3 -->|usa| CTX3["IdentityDbContext"]

    style IFACE fill:#c8e6c9
    style IMPL fill:#a5d6a7
    style REPO1 fill:#ffccbc
    style REPO2 fill:#ffccbc
    style REPO3 fill:#ffccbc
    style CTX1 fill:#ffe0b2
    style CTX2 fill:#ffe0b2
    style CTX3 fill:#ffe0b2
```

**Arquivo:** `Services/UnitOfWork/IUnitOfWork.cs` e `UnitOfWork.cs`

```csharp
// ========== IUnitOfWork (Contrato) ==========
public interface IUnitOfWork : IAsyncDisposable
{
    IRepository<BookCatalog> BooksRepository { get; }
    IRepository<AuditLog> AuditRepository { get; }
    IRepository<UserProfile> UsersRepository { get; }

    Task BeginTransactionAsync();
    Task SaveChangesAsync();
    Task CommitAsync();
    Task RollbackAsync();
}

// ========== UnitOfWork (Implementação) ==========
public class UnitOfWork : IUnitOfWork
{
    private readonly PrimaryDbContext _primaryDb;
    private readonly AuditDbContext _auditDb;
    private readonly IdentityDbContext _identityDb;

    private IDbContextTransaction? _transaction;

    // Lazy-loaded repositories
    private IRepository<BookCatalog>? _booksRepository;
    private IRepository<AuditLog>? _auditRepository;
    private IRepository<UserProfile>? _usersRepository;

    public IRepository<BookCatalog> BooksRepository =>
        _booksRepository ??= new Repository<BookCatalog>(_primaryDb);

    public IRepository<AuditLog> AuditRepository =>
        _auditRepository ??= new Repository<AuditLog>(_auditDb);

    public IRepository<UserProfile> UsersRepository =>
        _usersRepository ??= new Repository<UserProfile>(_identityDb);

    public async Task BeginTransactionAsync()
        => _transaction = await _primaryDb.Database.BeginTransactionAsync();

    public async Task SaveChangesAsync()
    {
        await _primaryDb.SaveChangesAsync();
        await _auditDb.SaveChangesAsync();
        await _identityDb.SaveChangesAsync();
    }

    public async Task CommitAsync()
    {
        try
        {
            await SaveChangesAsync();
            if (_transaction != null)
            {
                await _transaction.CommitAsync();
            }
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
            }
            _transaction = null;
        }
    }

    public async Task RollbackAsync()
    {
        try
        {
            if (_transaction != null)
            {
                await _transaction.RollbackAsync();
            }
        }
        finally
        {
            if (_transaction != null)
            {
                await _transaction.DisposeAsync();
            }
            _transaction = null;
        }
    }

    public async ValueTask DisposeAsync()
    {
        if (_transaction != null)
        {
            await _transaction.DisposeAsync();
        }
        await _primaryDb.DisposeAsync();
        await _auditDb.DisposeAsync();
        await _identityDb.DisposeAsync();
        GC.SuppressFinalize(this);
    }
}
```

---

### 4️⃣ Orchestrator (Serviço de Negócio)

```mermaid
graph TB
    subgraph App["Camada de Aplicação"]
        ORCH["<b>MultiDbOrchestrator</b><br/>------<br/>- _unitOfWork: IUnitOfWork<br/>------<br/>+ FetchAggregatedInfoAsync<br/>+ RecordPurchaseAsync"]
    end

    ORCH -->|injeta| UOW["IUnitOfWork"]
    
    ORCH -->|usa| REPO1["IRepository&lt;BookCatalog&gt;"]
    ORCH -->|usa| REPO2["IRepository&lt;AuditLog&gt;"]
    ORCH -->|usa| REPO3["IRepository&lt;UserProfile&gt;"]

    style ORCH fill:#f3e5f5
    style UOW fill:#e8f5e9
    style REPO1 fill:#fce4ec
    style REPO2 fill:#fce4ec
    style REPO3 fill:#fce4ec
```

**Arquivo:** `Services/MultiDbOrchestrator.cs`

```csharp
public class MultiDbOrchestrator
{
    private readonly IUnitOfWork _unitOfWork;

    public MultiDbOrchestrator(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<AggregatedInfo> FetchAggregatedInfoAsync(string userEmail)
    {
        // Consulta 3 bancos de dados de forma coordenada
        var user = await _unitOfWork.UsersRepository.GetFirstOrDefaultAsync(u => u.Email == userEmail);
        var books = await _unitOfWork.BooksRepository.GetAllAsync();
        var audits = await _unitOfWork.AuditRepository.GetAllAsync();

        return new AggregatedInfo { /* ... */ };
    }

    public async Task RecordPurchaseAsync(int bookId, string userEmail, int quantity)
    {
        await _unitOfWork.BeginTransactionAsync();

        try
        {
            var book = await _unitOfWork.BooksRepository.GetByIdAsync(bookId);
            var user = await _unitOfWork.UsersRepository.GetFirstOrDefaultAsync(u => u.Email == userEmail);

            if (book != null && user != null)
            {
                var audit = new AuditLog
                {
                    UserId = user.Id,
                    Action = $"Comprou {quantity} unidade(s) de {book.Title}",
                    Timestamp = DateTime.UtcNow
                };

                await _unitOfWork.AuditRepository.AddAsync(audit);
                await _unitOfWork.CommitAsync();
            }
        }
        catch
        {
            await _unitOfWork.RollbackAsync();
            throw;
        }
    }
}
```

---

### 5️⃣ Controller (API)

**Arquivo:** `Controllers/MultiDbDemoController.cs`

```csharp
[ApiController]
[Route("api/[controller]")]
public class MultiDbDemoController : ControllerBase
{
    private readonly MultiDbOrchestrator _orchestrator;

    public MultiDbDemoController(MultiDbOrchestrator orchestrator)
    {
        _orchestrator = orchestrator;
    }

    [HttpGet("aggregate")]
    public async Task<IActionResult> GetAggregated([FromQuery] string email)
    {
        var info = await _orchestrator.FetchAggregatedInfoAsync(email);
        return Ok(info);
    }

    [HttpPost("purchase")]
    public async Task<IActionResult> RecordPurchase([FromBody] PurchaseRequest request)
    {
        await _orchestrator.RecordPurchaseAsync(request.BookId, request.Email, request.Quantity);
        return Ok("Compra registrada com sucesso em múltiplos bancos!");
    }
}
```

---

### 6️⃣ Registro de Serviços (Dependency Injection)

**Arquivo:** `Program.cs`

```csharp
// DbContexts
builder.Services.AddDbContext<PrimaryDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("PrimaryConnection"))
);

builder.Services.AddDbContext<AuditDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("AuditConnection"))
);

builder.Services.AddDbContext<IdentityDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"))
);

// Serviço de negócio
builder.Services.AddScoped<MultiDbOrchestrator>();

// Unit of Work (coordena os contextos)
builder.Services.AddScoped<IUnitOfWork, Services.UnitOfWork.UnitOfWork>();
```

---

## 🔄 Ciclo de Vida de uma Transação

```mermaid
stateDiagram-v2
    [*] --> Idle: Criação do UoW
    Idle --> Active: BeginTransactionAsync()
    Active --> Saving: Todas operações feitas
    Saving --> Committing: SaveChangesAsync() + CommitAsync()
    Saving --> RollingBack: Erro capturado!
    Committing --> Disposed: Transação confirmada✅
    RollingBack --> Disposed: Transação desfeita❌
    Disposed --> [*]
```

**Estados:**
- 🔵 **Idle** → UoW criado, aguardando ativação
- 🟢 **Active** → Transação iniciada, operações sendo rastreadas em cada DbContext
- 🟡 **Saving** → Todas as mudanças sendo persistidas simultaneamente
- 🟣 **Committing** → Commit confirmado ✅
- 🔴 **RollingBack** → Rollback desfazendo mudanças ❌
- ⚪ **Disposed** → Recursos liberados, transação encerrada

---

## 💡 Benefícios desta Arquitetura

| Aspecto | Benefício |
|--------|-----------|
| **Separação de Responsabilidades** | Cada classe tem uma função clara |
| **Reutilização** | `Repository<T>` genérico funciona com qualquer entidade |
| **Testabilidade** | Fácil mockar `IUnitOfWork` em testes |
| **Transações Coordenadas** | Todas as mudanças em 3 bancos são confirmadas/desfeitas juntas |
| **Escalabilidade** | Adicionar novo DbContext é trivial |
| **Manutenibilidade** | Lógica de negócio isolada em `MultiDbOrchestrator` |

---

## ⚠️ Considerações Importantes

### 1. Transações Distribuídas
Atualmente usamos `IDbContextTransaction` do SqlServer **principal**. Em um cenário com múltiplos servidores SQL Server, seria necessário:
- **Distributed Transactions** (MSDTC)
- Ou **Outbox Pattern** para consistência eventual

### 2. Lazy Loading de Repositórios
```csharp
public IRepository<BookCatalog> BooksRepository =>
    _booksRepository ??= new Repository<BookCatalog>(_primaryDb);
```
Só cria o repositório quando acessado pela primeira vez (otimização).

### 3. Escopo de Injeção de Dependência
```csharp
builder.Services.AddScoped<IUnitOfWork, UnitOfWork>();
```
- **Scoped**: Uma instância por requisição HTTP
- Garante que a mesma instância seja usada durante toda a requisição
- Transação é descartada ao final da requisição

### 4. Tratamento de Erros
```csharp
try
{
    await _unitOfWork.CommitAsync();
}
catch
{
    await _unitOfWork.RollbackAsync();
    throw;
}
```
Se algo der errado, todas as mudanças são desfeitas (atomicidade).

---

## 📚 Fluxo Completo: De HTTP a Banco de Dados

```mermaid
graph LR
    A["1️⃣ HTTP<br/>POST /purchase"]
    B["2️⃣ Controller<br/>MultiDbDemoController"]
    C["3️⃣ Orchestrator<br/>MultiDbOrchestrator"]
    D["4️⃣ Unit of Work<br/>IUnitOfWork"]
    E["5️⃣ Repositórios<br/>Repository&lt;T&gt;"]
    F["6️⃣ DbContexts<br/>Primary+Audit+Identity"]
    G["7️⃣ EF Core<br/>Change Tracking"]
    H["8️⃣ SQL Server<br/>3 bancos"]

    A -->|routa request| B
    B -->|chama método| C
    C -->|injeta| D
    D -->|cria| E
    E -->|usa| F
    F -->|tracks| G
    G -->|gera SQL| H

    style A fill:#e1f5ff
    style B fill:#fff3e0
    style C fill:#f3e5f5
    style D fill:#e8f5e9
    style E fill:#fce4ec
    style F fill:#ffe0b2
    style G fill:#f1f8e9
    style H fill:#c8e6c9
```

---

## 🎓 Resumo

Esta arquitetura implementa:

1. **Repository Pattern** → Abstrai acesso a dados
2. **Unit of Work Pattern** → Coordena múltiplos repositórios e transações
3. **Dependency Injection** → Baixo acoplamento, alta testabilidade
4. **Async/Await** → Operações não-bloqueantes
5. **SOLID Principles** → Código limpo e manutenível

**Próximo passo?** Teste os endpoints via Swagger e veja como as três bases de dados trabalham em sincronismo! 🚀
