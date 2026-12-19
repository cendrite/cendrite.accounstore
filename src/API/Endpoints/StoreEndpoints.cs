using API.Common;
using API.Requests;
using Application.Features.Store.Commands.Save;
using Mediator;
using Microsoft.AspNetCore.Mvc;

namespace API.Endpoints;

internal sealed class StoreEndpoints : IEndpoint
{
    public void MapRoutes(IEndpointRouteBuilder routeBuilder)
    {
        var group = routeBuilder.MapGroup("api/store")
            .WithTags("Store")
            .RequireAuthorization()
            .ProducesProblem(StatusCodes.Status401Unauthorized);

        group.MapPost("/", async ([FromBody] SaveStoreRequest req, ISender sender, HttpContext ctx) =>
            {
                var result = await sender.Send(req.MapToCommand(ctx.User.GetUserId()));
                return result.Success ? Results.Ok(result.RequiredValue) : result.ToProblemDetails();
            })
            .Produces<SaveStoreDto>()
            .ProducesProblem(StatusCodes.Status400BadRequest)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }
}
