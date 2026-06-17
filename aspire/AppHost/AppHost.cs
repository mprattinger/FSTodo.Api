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
    .WaitForCompletion(migrations);

builder.Build().Run();
