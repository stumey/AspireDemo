var builder = DistributedApplication.CreateBuilder(args);

var cache = builder.AddRedis("cache");

var apiService = builder.AddProject<Projects.AspireDemo_ApiService>("apiservice")
    .WithHttpHealthCheck("/health");

var dbPassword = builder.AddParameter("DatabasePassword", false);
var user = builder.AddParameter("DatabaseUser", false);

var postgres = builder.AddPostgres("postgres", userName: user, password: dbPassword)
    .WithPgWeb().WithDataVolume("data", false);
var appdb = postgres.AddDatabase("appdb");

builder.AddProject<Projects.AspireDemo_Web>("webfrontend")
    .WithReference(postgres)
    .WaitFor(postgres)
    .WithReference(appdb)
    .WaitFor(appdb)
    .WithExternalHttpEndpoints()
    .WithHttpHealthCheck("/health")
    .WithReference(cache)
    .WaitFor(cache)
    .WithReference(apiService)
    .WaitFor(apiService);

builder.Build().Run();
