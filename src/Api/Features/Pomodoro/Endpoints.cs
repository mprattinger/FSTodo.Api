using FlintSoft.CQRS.Handlers;
using FlintSoft.Endpoints;
using FSTodo.Api.Common.Domains;
using FSTodo.Api.Common.Exceptions;
using FSTodo.Api.Features.Pomodoro.Commands;
using FSTodo.Api.Features.Pomodoro.Queries;
using Microsoft.AspNetCore.Mvc;

namespace FSTodo.Api.Features.Pomodoro;

public class Endpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var grp = app.MapGroup("api/pomodoro")
            .RequireAuthorization();

        grp.MapGet("/{id}", async (string id, [FromServices] IQueryHandler<GetRunById.Query, PomodoroRun?> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new GetRunById.Query(guid), token);

            return result.Match(
                run => Results.Ok(run),
                err => err.ToProblemDetails()
            );
        });

        grp.MapPost("/start/{id}", async (string id, int? duration, [FromServices] ICommandHandler<Start.Command, PomodoroRun> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new Start.Command(guid, duration ?? 25), token);

            return result.Match(
                run => Results.Ok(run),
                err => err.ToProblemDetails()
            );
        });

        grp.MapPost("/abort/{id}", async (string id, [FromServices] ICommandHandler<Abort.Command, PomodoroRun> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new Abort.Command(guid), token);

            return result.Match(
                run => Results.Ok(run),
                err => err.ToProblemDetails()
            );
        });

        grp.MapPost("/complete/{id}", async (string id, [FromServices] ICommandHandler<Complete.Command, PomodoroRun> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new Complete.Command(guid), token);

            return result.Match(
                run => Results.Ok(run),
                err => err.ToProblemDetails()
            );
        });

        grp.MapPost("/done/{id}", async (string id, [FromServices] ICommandHandler<MarkDoneAfterRun.Command, PomodoroRun> handler, CancellationToken token) =>
        {
            var guid = Guid.Parse(id);

            var result = await handler.Handle(new MarkDoneAfterRun.Command(guid), token);

            return result.Match(
                run => Results.Ok(run),
                err => err.ToProblemDetails()
            );
        });
    }
}
