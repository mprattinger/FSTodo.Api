using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.Endpoints;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Exceptions;
using FSTodo.Api.Features.Tasks.Commands;
using FSTodo.Api.Features.Tasks.Queries;
using Microsoft.AspNetCore.Mvc;

namespace FSTodo.Api.Features.Tasks;

public class Endpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var grp = app.MapGroup("api/tasks")
            .RequireAuthorization();

        grp.MapGet("", async ([FromServices] IQueryHandler<GetAllTasks.Query, List<TodoTask>> handler, CancellationToken token) =>
        {
            var result = await handler.Handle(new GetAllTasks.Query(), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });

        grp.MapGet("/{id}", async (string id, [FromServices] IQueryHandler<GetTaskById.Query, TodoTask?> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new GetTaskById.Query(guid), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });

        grp.MapGet("/active", async ([FromServices] IQueryHandler<GetActiveTasks.Query, List<TodoTask>> handler, CancellationToken token) =>
        {
            var result = await handler.Handle(new GetActiveTasks.Query(), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });

        grp.MapGet("/completed", async ([FromServices] IQueryHandler<GetCompleteTasks.Query, List<TodoTask>> handler, CancellationToken token) =>
        {
            var result = await handler.Handle(new GetCompleteTasks.Query(), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });

        grp.MapPost("/complete/{id}", async (string id, [FromServices] ICommandHandler<CompleteTask.Command, TodoTask> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new CompleteTask.Command(guid), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });

        grp.MapPost("", async (TaskRequest request, [FromServices] ICommandHandler<CreateTask.Command, TodoTask> handler, CancellationToken token) =>
        {
            var result = await handler.Handle(new CreateTask.Command(request.Title, request.Description), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });

        grp.MapPatch("/{id}", async (string id, TaskRequest request, [FromServices] ICommandHandler<UpdateTask.Command, TodoTask> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new UpdateTask.Command(guid, request.Title, request.Description), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });

        grp.MapDelete("/{id}", async (string id, [FromServices] ICommandHandler<DeleteTask.Command, Success> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new DeleteTask.Command(guid), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });
    }
}
