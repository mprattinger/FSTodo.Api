using Projects;

var builder = DistributedApplication.CreateBuilder(args);

var env = builder.AddDockerComposeEnvironment("homeenv");

var postgres = builder.AddPostgres("postgres", port: 5432)
                    .WithHostPort(5432)
                      .WithDataVolume() // volume to persist data
                      .WithLifetime(ContainerLifetime.Persistent) // keep the container running between application runs
                    .WithPgAdmin(c =>
                    {
                        c.WithLifetime(ContainerLifetime.Persistent);
                        c.WithHostPort(5433);
                    })
                    .WithLifetime(ContainerLifetime.Persistent); // optional: add pgAdmin with persistent lifetime

var db = postgres.AddDatabase("tododb");

var migrations = builder.AddProject<MigrationService>("migrationservice")
    .WaitFor(db)
    .WithReference(db);

var api = builder.AddProject<FSTodo_Api>("api")
    .WaitFor(db)
    .WithReference(db)
    .WithReference(migrations)
    .WaitForCompletion(migrations)
    .WithEnvironment("AzureAd__Instance", "https://login.microsoftonline.com/")
    .WithEnvironment("AzureAd__TenantId", "56c99bed-752b-4161-bbdc-d048e816036d")
    .WithEnvironment("AzureAd__ClientId", "edfbf873-864b-426d-9b72-65ffc1e05bab")
    .WithEnvironment("AzureAd__Scopes", "api://edfbf873-864b-426d-9b72-65ffc1e05bab/Todo.Access")
    .WithEnvironment("AzureAd__ValidateIssuer", "false");
//.WithEnvironment("AzureAd__ValidIssuers__0", "https://login.microsoftonline.com/9188040d-6c67-4c5b-b112-36a304b66dad/v2.0");

builder.Build().Run();
