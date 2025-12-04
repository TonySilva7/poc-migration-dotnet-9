# Multi-Db Demo

- PrimaryDb: catálogo de livros (`CatalogDb`)
- AuditDb: registros de auditoria (`AuditDb`)
- IdentityDb: usuários (`IdentityDb`)

Cada contexto tem connection string própria em `appsettings.Development.json`. O serviço `MultiDbOrchestrator` recebe os três contextos via DI e mostra leitura/gravação com cada um.
