
using Microsoft.EntityFrameworkCore;
using MyStudyMigration.Data;

namespace MyStudyMigration;

public class Program
{
    public static void Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.

        // ========== Configuração do Entity Framework Core ==========
        // Registra o AppDbContext no container de injeção de dependência
        builder.Services.AddDbContext<AppDbContext>(options =>
        {
            // Configura o uso do SQL Server
            // Lê a connection string "DefaultConnection" do appsettings.json
            options.UseSqlServer(
                builder.Configuration.GetConnectionString("DefaultConnection")
            );
        });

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
