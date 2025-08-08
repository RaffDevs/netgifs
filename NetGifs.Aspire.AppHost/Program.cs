using Aspire.Hosting;
var builder = DistributedApplication.CreateBuilder(args);

var db_user = builder.AddParameter("DbUser", secret: true);
var db_password = builder.AddParameter("DbPassword", secret: true);
var databaseConnectionString = builder.AddParameter("DatabaseConnectionString", secret: true);
var giphyApiKey = builder.AddParameter("GiphyApiKey", secret: true);
var giphyUri = builder.AddParameter("GiphyUri", secret: true);

var pg = builder.AddPostgres("postgres", db_user, db_password)
    .WithVolume("pgdata", "/var/lib/postgresql/data")
    .WithHttpEndpoint(port: 7001, targetPort: 5432) // Assuming 5432 is the default PostgreSQL port
    .WithPgWeb();
 
var database = pg.AddDatabase("netgifs-db");

var migratorWorker = builder
    .AddProject<Projects.NetGifs_MigratorWorker>("migrator-worker")
    .WithReference(database)
    .WaitFor(database);

// var webapp = builder
//     .AddProject<Projects.NetGifs_WebApp>("netgifs-web")
//     .WithEnvironment("ConnectionStrings__DefaultConnection", databaseConnectionString)
//     .WithEnvironment("Giphy__ApiKey", giphyApiKey)
//     .WithEnvironment("Giphy__Uri", giphyUri)
//     .WithReference(database)
//     .WaitFor(database)
//     .WaitFor(migratorWorker);

builder.Build().Run();
