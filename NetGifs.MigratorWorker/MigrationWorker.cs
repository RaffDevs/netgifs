using Microsoft.EntityFrameworkCore;
using NetGifs.Infra.Persistence.Context;

namespace NetGifs.MigratorWorker;

public class MigrationWorker : BackgroundService
{
    private readonly ILogger<MigrationWorker> _logger;
    private readonly IServiceProvider _serviceProvider;
    private readonly IHostApplicationLifetime _appLifetime;

    public MigrationWorker(ILogger<MigrationWorker> logger, IServiceProvider serviceProvider, IHostApplicationLifetime applicationLifetime)
    {
        _appLifetime = applicationLifetime;
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("🚀 MigrationWorker iniciado...");
        try
        {
            using var scope = _serviceProvider.CreateScope();
            var dbContext = scope.ServiceProvider.GetRequiredService<NetGifsDbContext>();
            _logger.LogInformation("📦 Aplicando migrations...");
            await dbContext.Database.MigrateAsync(stoppingToken);
            _logger.LogInformation("✅ Migrations aplicadas com sucesso.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "❌ Erro ao tentar executar migration!");
        }
        finally
        {
            _logger.LogInformation("🛑 Encerrando serviço...");
            _appLifetime.StopApplication();
        }
    }
}
