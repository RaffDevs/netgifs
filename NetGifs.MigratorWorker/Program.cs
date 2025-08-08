using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using NetGifs.Infra.Persistence.Context;
using NetGifs.MigratorWorker;

var host = Host.CreateDefaultBuilder(args)
    .ConfigureServices((context, services) =>
    {
        services.AddDbContext<NetGifsDbContext>(options =>
        {
            options.UseNpgsql(context.Configuration.GetConnectionString("netgifs-db"));
        });
        services.AddHostedService<MigrationWorker>();

    }).Build();

await host.RunAsync();
