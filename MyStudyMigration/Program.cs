using Microsoft.EntityFrameworkCore;
using MyStudyMigration.Data.MultiDb;
using MyStudyMigration.Services;
using MyStudyMigration.Services.UnitOfWork;

namespace MyStudyMigration;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        // ========== Configuração de múltiplos DbContexts ==========
        builder.Services.AddDbContext<PrimaryDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("PrimaryConnection"));
        });

        builder.Services.AddDbContext<AuditDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("AuditConnection"));
        });

        builder.Services.AddDbContext<IdentityDbContext>(options =>
        {
            options.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
        });

        builder.Services.AddScoped<MultiDbOrchestrator>();

        // ========== Registra Unit of Work ==========
        // O padrão UoW centraliza o controle de múltiplos contextos
        // Registramos como Scoped: uma instância por requisição HTTP
        builder.Services.AddScoped<IUnitOfWork, Services.UnitOfWork.UnitOfWork>();

        builder.Services.AddControllers();
        // Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
        builder.Services.AddOpenApi();

        var app = builder.Build();

        // Configure the HTTP request pipeline.
        if (app.Environment.IsDevelopment())
        {
            app.MapOpenApi();
        }

        app.UseHttpsRedirection();

        app.UseAuthorization();

        app.MapControllers();

        app.Run();
    }
}
