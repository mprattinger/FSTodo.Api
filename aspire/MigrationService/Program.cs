using FlintSoft.CQRS;
using FSTodo.Api.Common.Interfaces;
using FSTodo.Api.Infrastructure.Clock;
using FSTodo.Api.Infrastructure.Persistance;
using MigrationService;

var builder = Host.CreateApplicationBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddHostedService<Worker>();

builder.AddFlintSoftCQRS(typeof(Worker));
builder.Services.AddTransient<IDateTimeProvider, DateTimeProvider>();

builder.AddNpgsqlDbContext<FSTodoDbContext>("tododb");

var host = builder.Build();
host.Run();
