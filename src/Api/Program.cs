using FlintSoft.Endpoints;
using FSTodo.Api.Common.Exceptions;
using FSTodo.Api.Features;
using FSTodo.Api.Infrastructure;
using System.Reflection;

var builder = WebApplication.CreateBuilder(args);

builder.AddServiceDefaults();

builder.Services.AddEndpoints(Assembly.GetExecutingAssembly());
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

builder.Services.AddProblemDetails();
builder.Services.AddHttpContextAccessor();

builder.AddFeatures();
builder.AddInfrastructure();

var app = builder.Build();

app.UseHttpsRedirection();

app.MapDefaultEndpoints();

app.MapEndpoints();

app.Run();
