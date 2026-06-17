using ErrorOr;
using FlintSoft.CQRS.Handlers;
using FlintSoft.Endpoints;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Exceptions;
using FSTodo.Api.Features.Today.Commands;
using FSTodo.Api.Features.Today.Queries;
using Microsoft.AspNetCore.Mvc;

namespace FSTodo.Api.Features.Today;

public class Endpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var grp = app.MapGroup("api/today")
            .RequireAuthorization();

        grp.MapGet("", async ([FromServices] IQueryHandler<GetTodayTasks.Query, List<TodoTask>> handler, CancellationToken token) =>
        {
            var result = await handler.Handle(new GetTodayTasks.Query(), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });

        grp.MapPost("/assign/{id}", async (string id, [FromServices] ICommandHandler<AssignTaskToToday.Command, TodoTask> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new AssignTaskToToday.Command(guid), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });

        grp.MapPost("/remove/{id}", async (string id, [FromServices] ICommandHandler<RemoveAssignedTask.Command, Success> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new RemoveAssignedTask.Command(guid), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });

        grp.MapPost("/forward", async ([FromServices] ICommandHandler<CarryTasksForward.Command, Success> handler, CancellationToken token) =>
        {
            var result = await handler.Handle(new CarryTasksForward.Command(), token);

            return result.Match(
                data => Results.Ok(data),
                err => err.ToProblemDetails()
            );
        });
    }
}
