using FSTodo.Api.Infrastructure.Persistance;
using MigrationService;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddHostedService<Worker>();

builder.AddNpgsqlDbContext<FSTodoDbContext>("fstododb");

var host = builder.Build();
host.Run();
